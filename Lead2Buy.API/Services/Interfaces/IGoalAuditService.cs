using Lead2Buy.API.DTOs.Goals;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Lead2Buy.API.Services.Interfaces
{
    public interface IGoalAuditService
    {
        Task LogAsync(GoalAuditDto dto);

        Task<IEnumerable<GoalAuditDto>> ListAsync(
            string period,
            Guid? userId,
            string type,
            string action
        );
    }
}
