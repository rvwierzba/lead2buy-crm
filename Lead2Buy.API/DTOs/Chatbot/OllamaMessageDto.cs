using System.Text.Json.Serialization;
using System;


namespace Lead2Buy.API.DTOs.Chatbot
{
    public class OllamaMessageDto
    {
        [JsonPropertyName("role")]
        public string Role { get; set; } = "user";

        [JsonPropertyName("content")]
        public string Content { get; set; } = string.Empty;
    }
}