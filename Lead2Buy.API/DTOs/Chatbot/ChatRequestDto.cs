using System.ComponentModel.DataAnnotations;
using System;


namespace Lead2Buy.API.DTOs.Chatbot
{
    public class ChatRequestDto
    {
        [Required]
        public string Prompt { get; set; } = string.Empty;
        public string? UserId { get; set; }
    }
}