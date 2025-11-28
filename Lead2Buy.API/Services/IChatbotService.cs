using Lead2Buy.API.Dtos.Chatbot;
using Microsoft.AspNetCore.Http;

namespace Lead2Buy.API.Services
{
    public interface IChatbotService
    {
        Task<OllamaMessageDto?> ConverseAsync(ChatRequestDto request);
        Task<bool> ConverseWithAttachmentAsync(ChatRequestDto request, IFormFile file);
    }
}
