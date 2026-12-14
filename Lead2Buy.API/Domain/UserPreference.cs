using System;

namespace Lead2Buy.API.Domain
{
    public class UserPreference
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public string Theme { get; set; } = "light";
        public bool EmailNotifications { get; set; } = true;
        public bool PushNotifications { get; set; } = true;
        public string Language { get; set; } = "pt-BR";
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
