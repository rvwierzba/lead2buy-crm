using System.Security.Claims;
using System.Text.Json;
using Lead2Buy.API.Data;
using Lead2Buy.API.Domain;
using Lead2Buy.API.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/chatbot")]
    [Authorize(Policy = "UserOrAdmin")]
    public class ChatbotController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IHttpClientFactory _httpClientFactory;

        public ChatbotController(AppDbContext db, IHttpClientFactory httpClientFactory)
        {
            _db = db;
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet("conversations")]
        public async Task<IActionResult> GetConversations()
        {
            var conversations = await _db.ChatConversations
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new
                {
                    c.Id,
                    c.Title,
                    c.CreatedAt
                })
                .ToListAsync();

            return Ok(conversations);
        }

        [HttpGet("messages/{conversationId:guid}")]
        public async Task<IActionResult> GetMessages(Guid conversationId)
        {
            var messages = await _db.ChatMessages
                .Where(m => m.ConversationId == conversationId)
                .OrderBy(m => m.CreatedAt)
                .Select(m => new
                {
                    m.Id,
                    m.ConversationId,
                    m.Sender,
                    m.Text,
                    m.CreatedAt
                })
                .ToListAsync();

            return Ok(messages);
        }

        [HttpPost("send")]
        public async Task<IActionResult> Send([FromBody] ChatSendRequest dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Text))
                return BadRequest(new { message = "Mensagem não pode ser vazia." });

            var conversationId = dto.ConversationId;
            if (conversationId == null || conversationId == Guid.Empty)
            {
                Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId);
                var conv = new ChatConversation
                {
                    UserId = userId == Guid.Empty ? null : userId,
                    Title = dto.Text.Length > 40 ? dto.Text[..40] + "..." : dto.Text
                };
                _db.ChatConversations.Add(conv);
                await _db.SaveChangesAsync();
                conversationId = conv.Id;
            }

            var userMsg = new ChatMessage
            {
                ConversationId = conversationId.Value,
                Sender = "user",
                Text = dto.Text.Trim(),
                CreatedAt = DateTime.UtcNow
            };
            _db.ChatMessages.Add(userMsg);

            var replyText = await GenerateSmartReplyAsync(dto.Text);
            var botMsg = new ChatMessage
            {
                ConversationId = conversationId.Value,
                Sender = "assistant",
                Text = replyText,
                CreatedAt = DateTime.UtcNow.AddMilliseconds(10)
            };
            _db.ChatMessages.Add(botMsg);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                conversationId = conversationId.Value,
                userMessage = new { userMsg.Id, userMsg.ConversationId, userMsg.Sender, userMsg.Text, userMsg.CreatedAt },
                assistantMessage = new { botMsg.Id, botMsg.ConversationId, botMsg.Sender, botMsg.Text, botMsg.CreatedAt },
                reply = replyText
            });
        }

        [HttpPost("converse")]
        public async Task<IActionResult> Converse([FromBody] ChatbotPromptRequest dto)
        {
            var reply = await GenerateSmartReplyAsync(dto.Prompt ?? "");
            return Ok(new { response = reply, reply });
        }

        [HttpPost("converse-with-attachment")]
        public async Task<IActionResult> ConverseWithAttachment([FromForm] string prompt, IFormFile? file)
        {
            var extra = file != null ? $" (Anexo recebido: {file.FileName}, {file.Length} bytes)" : "";
            var reply = await GenerateSmartReplyAsync((prompt ?? "") + extra);
            return Ok(new { response = reply, reply });
        }

        private async Task<string> GenerateSmartReplyAsync(string prompt)
        {
            var totalLeads = await _db.Leads.CountAsync();
            var opportunities = await _db.Leads.CountAsync(l => l.Status == LeadStatus.Oportunidade);
            var converted = await _db.Leads.CountAsync(l => l.Status == LeadStatus.Venda);
            var overdueActions = await _db.Actions.CountAsync(a => a.Status == ActionStatus.Pending && a.ScheduledFor < DateTime.UtcNow.Date);
            var revenue = await _db.ConvertedClients.SumAsync(c => (decimal?)c.PaidValue) ?? 0m;

            // Tenta Ollama se estiver disponível no ambiente
            try
            {
                var client = _httpClientFactory.CreateClient("OllamaClient");
                client.Timeout = TimeSpan.FromSeconds(3);
                var payload = new
                {
                    model = "llama3",
                    prompt = $"Você é o assistente comercial do Lead2Buy CRM. Contexto atual: {totalLeads} leads, {opportunities} oportunidades, {converted} vendas, R$ {revenue:N2} de receita, {overdueActions} ações atrasadas. Responda em português de forma objetiva à pergunta: {prompt}",
                    stream = false
                };
                var response = await client.PostAsJsonAsync("/api/generate", payload);
                if (response.IsSuccessStatusCode)
                {
                    using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                    if (doc.RootElement.TryGetProperty("response", out var textProp))
                    {
                        var text = textProp.GetString();
                        if (!string.IsNullOrWhiteSpace(text))
                            return text;
                    }
                }
            }
            catch
            {
                // Fallback determinístico inteligente quando Ollama não está rodando
            }

            var p = prompt.ToLowerInvariant();
            if (p.Contains("atrasad") || p.Contains("follow"))
            {
                return $"Você tem atualmente {overdueActions} ação(ões) atrasada(s) no funil. Recomendo priorizar os leads em estágio de Follow-Up e Oportunidade na tela de Agenda para evitar perda de timing.";
            }

            if (p.Contains("venda") || p.Contains("receita") || p.Contains("meta") || p.Contains("funil"))
            {
                var rate = totalLeads > 0 ? Math.Round((double)converted / totalLeads * 100, 1) : 0;
                return $"Resumo atual do funil: {totalLeads} leads cadastrados, {opportunities} oportunidades abertas, {converted} vendas fechadas (taxa global de {rate}%) e R$ {revenue:N2} em receita convertida.";
            }

            return $"Assistente Lead2Buy: Atualmente você possui {totalLeads} leads ({opportunities} oportunidades abertas e {converted} convertidos, totalizando R$ {revenue:N2}). Existem {overdueActions} ações atrasadas que merecem atenção hoje. Posso ajudar a analisar alguma etapa específica?";
        }
    }

    public class ChatSendRequest
    {
        public Guid? ConversationId { get; set; }
        public string Text { get; set; } = string.Empty;
    }

    public class ChatbotPromptRequest
    {
        public string? Prompt { get; set; }
    }
}
