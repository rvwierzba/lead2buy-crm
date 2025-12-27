namespace Lead2Buy.API.DTOs.Actions.Completion
{
    public class ActionCompleteStep1Dto
    {
        public string ContactType { get; set; } = null!; // WhatsApp, Ligação, Presencial
        public string Result { get; set; } = null!;      // "Não atendeu", "Conversou", etc.
        public string? Notes { get; set; }
    }
}
