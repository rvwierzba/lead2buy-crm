using System.Text.Json.Serialization;
using System;


namespace Lead2Buy.API.DTOs.Chatbot
{
    public class OllamaRequestDto
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } = "phi4-mini";

        [JsonPropertyName("messages")]
        public List<OllamaMessageDto> Messages { get; set; } = new();

        [JsonPropertyName("stream")]
        public bool Stream { get; set; } = false;
    }
}