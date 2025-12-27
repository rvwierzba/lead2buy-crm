using Lead2Buy.API.Enums;

namespace Lead2Buy.API.DTOs.Actions.Completion
{
    public class ActionCompleteStep3Dto
    {
        public ActionType NextActionType { get; set; }   // Confirmar, Reagendar, Follow-up, etc.
        public Guid? ResponsibleUserId { get; set; }
        public DateTime? NextActionDate { get; set; }
        public string? Notes { get; set; }
    }
}
