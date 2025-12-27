using Lead2Buy.API.Domain;
using Lead2Buy.API.DTOs.Goals;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Lead2Buy.API.Services.Interfaces
{
    public interface IGoalService
    {
        // EXISTENTES
        Task<Goal?> GetUserGoalAsync(Guid userId, string period);
        Task<Goal?> GetTeamGoalAsync(string period);
        Task<Goal> SaveGoalAsync(GoalDto dto);

        // NOVOS — CRUD COMPLETO
        Task<IEnumerable<Goal>> ListUserGoalsAsync(string? period);
        Task<IEnumerable<Goal>> ListTeamGoalsAsync(string? period);

        Task<Goal?> GetGoalByIdAsync(Guid id);

        Task<Goal?> UpdateGoalAsync(Guid id, GoalDto dto);

        Task<bool> DeleteGoalAsync(Guid id);
    }
}
