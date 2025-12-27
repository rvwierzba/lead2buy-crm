using Lead2Buy.API.DTOs.Goals;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/goals")]
    public class GoalsController : ControllerBase
    {
        private readonly IGoalService _goalService;

        public GoalsController(IGoalService goalService)
        {
            _goalService = goalService;
        }

        // ============================================================
        // GET — META INDIVIDUAL POR USUÁRIO + PERÍODO
        // ============================================================
        [HttpGet("user/{userId:guid}")]
        public async Task<IActionResult> GetUserGoal(Guid userId, [FromQuery] string period)
        {
            var goal = await _goalService.GetUserGoalAsync(userId, period);
            return Ok(goal);
        }

        // ============================================================
        // GET — META DO TIME POR PERÍODO
        // ============================================================
        [HttpGet("team")]
        public async Task<IActionResult> GetTeamGoal([FromQuery] string period)
        {
            var goal = await _goalService.GetTeamGoalAsync(period);
            return Ok(goal);
        }

        // ============================================================
        // GET — LISTAR TODAS AS METAS INDIVIDUAIS (opcionalmente por período)
        // ============================================================
        [Authorize(Roles = "Admin")]
        [HttpGet("user/list")]
        public async Task<IActionResult> ListUserGoals([FromQuery] string? period)
        {
            var goals = await _goalService.ListUserGoalsAsync(period);
            return Ok(goals);
        }

        // ============================================================
        // GET — LISTAR TODAS AS METAS DO TIME (opcionalmente por período)
        // ============================================================
        [Authorize(Roles = "Admin")]
        [HttpGet("team/list")]
        public async Task<IActionResult> ListTeamGoals([FromQuery] string? period)
        {
            var goals = await _goalService.ListTeamGoalsAsync(period);
            return Ok(goals);
        }

        // ============================================================
        // GET — BUSCAR META POR ID
        // ============================================================
        [Authorize(Roles = "Admin")]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetGoalById(Guid id)
        {
            var goal = await _goalService.GetGoalByIdAsync(id);
            if (goal == null)
                return NotFound();

            return Ok(goal);
        }

        // ============================================================
        // POST — CRIAR OU ATUALIZAR META (já existia)
        // ============================================================
        [Authorize(Roles = "Admin")]
        [HttpPost("save")]
        public async Task<IActionResult> SaveGoal([FromBody] GoalDto dto)
        {
            var goal = await _goalService.SaveGoalAsync(dto);
            return Ok(goal);
        }

        // ============================================================
        // PUT — ATUALIZAR META POR ID
        // ============================================================
        [Authorize(Roles = "Admin")]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateGoal(Guid id, [FromBody] GoalDto dto)
        {
            var updated = await _goalService.UpdateGoalAsync(id, dto);
            if (updated == null)
                return NotFound();

            return Ok(updated);
        }

        // ============================================================
        // DELETE — EXCLUIR META POR ID
        // ============================================================
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteGoal(Guid id)
        {
            var deleted = await _goalService.DeleteGoalAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
