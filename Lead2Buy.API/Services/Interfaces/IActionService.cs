using Lead2Buy.API.DTOs.Actions;
using Lead2Buy.API.Enums;
using System;

namespace Lead2Buy.API.Services.Interfaces
{
    public interface IActionService
    {
        Task<ActionDetailDto> CreateAsync(ActionCreateDto dto);
        Task<ActionDetailDto> UpdateAsync(Guid id, ActionUpdateDto dto);
        Task DeleteAsync(Guid id);

        Task<ActionDetailDto?> GetByIdAsync(Guid id);

        Task<IReadOnlyList<ActionListItemDto>> GetByLeadAsync(Guid leadId);

        Task<IReadOnlyList<ActionListItemDto>> GetByDateAndResponsibleAsync(
            DateTime date,
            Guid? responsibleId = null,
            ActionStatus? status = null,
            ActionType? type = null);
    }
}
