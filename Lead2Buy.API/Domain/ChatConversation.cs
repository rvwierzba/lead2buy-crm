using System;
using System.Collections.Generic;

namespace Lead2Buy.API.Domain
{
    public class ChatConversation
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid? UserId { get; set; }
        public string Title { get; set; } = "Assistente IA Lead2Buy";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
    }

    public class ChatMessage
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ConversationId { get; set; }
        public ChatConversation Conversation { get; set; } = null!;
        public string Sender { get; set; } = "user"; // user | assistant
        public string Text { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
