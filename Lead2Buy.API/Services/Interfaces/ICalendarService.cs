using System;
using Lead2Buy.API.DTOs.Calendar;

namespace Lead2Buy.API.Services.Interfaces
{
    public interface ICalendarService
    {
        Task<DailyCalendarDto> GetDailyCalendarAsync(DateTime date, Guid? responsibleId = null);

        Task<IReadOnlyList<OverdueItemDto>> GetOverdueActionsAsync(
            Guid? responsibleId = null,
            DateTime? until = null);
    }
}
