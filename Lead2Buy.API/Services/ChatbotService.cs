using Lead2Buy.API.Dtos.Chatbot;
using Lead2Buy.API.Hubs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using StackExchange.Redis;
using System.Text.Json;

namespace Lead2Buy.API.Services;

public class ChatbotService : IChatbotService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConnectionMultiplexer _redis;
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly string _ollamaUrl;

    public ChatbotService(
        IHttpClientFactory httpClientFactory,
        IConnectionMultiplexer redis,
        IHubContext<NotificationHub> hubContext,
        IConfiguration config)
    {
        _httpClientFactory = httpClientFactory;
        _redis = redis;
        _hubContext = hubContext;
        _ollamaUrl = config["OLLAMA_URL"] ?? "http://localhost:11434";
    }

    public async Task<OllamaMessageDto?> ConverseAsync(ChatRequestDto request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Prompt))
            return null;

        var ollamaRequest = new OllamaRequestDto
        {
            Model = "phi4-mini:q4_0",
            Stream = false,
            Messages = new List<OllamaMessageDto>
            {
                new OllamaMessageDto { Role = "user", Content = request.Prompt }
            }
        };

        var client = _httpClientFactory.CreateClient("OllamaClient");
        var response = await client.PostAsJsonAsync($"{_ollamaUrl}/api/chat", ollamaRequest);

        if (!response.IsSuccessStatusCode)
            return null;

        // ✅ Corrigido: retornamos OllamaMessageDto
        return await response.Content.ReadFromJsonAsync<OllamaMessageDto>();
    }

    public async Task<bool> ConverseWithAttachmentAsync(ChatRequestDto request, IFormFile file)
    {
        if (file == null || file.Length == 0) return false;
        if (request == null || string.IsNullOrWhiteSpace(request.Prompt)) return false;
        if (string.IsNullOrWhiteSpace(request.UserId)) return false;

        var uploadsFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
        if (!Directory.Exists(uploadsFolderPath))
            Directory.CreateDirectory(uploadsFolderPath);

        var filePath = Path.Combine(uploadsFolderPath, Guid.NewGuid().ToString() + Path.GetExtension(file.FileName));

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var job = new
        {
            FilePath = filePath,
            Prompt = request.Prompt,
            UserId = request.UserId
        };

        var db = _redis.GetDatabase();
        await db.ListRightPushAsync("ocr-queue", JsonSerializer.Serialize(job));

        await _hubContext.Clients.User(request.UserId)
            .SendAsync("JobStatusUpdate", "Seu arquivo foi recebido e está na fila para processamento.");

        return true;
    }
}
