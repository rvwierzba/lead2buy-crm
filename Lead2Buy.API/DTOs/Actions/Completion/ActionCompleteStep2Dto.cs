using Lead2Buy.API.Enums;

namespace Lead2Buy.API.DTOs.Actions.Completion
{
    public class ActionCompleteStep2Dto
    {
        public bool WasScheduled { get; set; }           // Foi agendado?
        public DateTime? ScheduledFor { get; set; }      // Data do agendamento
        public LeadTemperature? Temperature { get; set; } // Frio, Morno, Quente
        public string? Notes { get; set; }
    }
}
