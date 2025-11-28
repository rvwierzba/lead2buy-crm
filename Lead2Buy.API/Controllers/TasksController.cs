using System.Security.Claims;
using Lead2Buy.API.Services;
using Lead2Buy.API.Dtos.Task;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Todas as operações de tarefas exigem autenticação
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _service;

        public TasksController(ITaskService service)
        {
            _service = service;
        }

        // GET: api/tasks (retorna todas as tarefas DO USUÁRIO LOGADO)
        [HttpGet]
        public async Task<ActionResult<List<TaskDto>>> GetTasks()
        {
            var userId = GetUserId();
            var tasks = await _service.GetTasksAsync(userId);
            return Ok(tasks);
        }

        // GET: api/tasks/{id} (retorna uma tarefa específica DO USUÁRIO LOGADO)
        [HttpGet("{id}")]
        public async Task<ActionResult<TaskDto>> GetTaskById(Guid id)
        {
            var userId = GetUserId();
            var task = await _service.GetTaskByIdAsync(userId, id);
            return task == null
                ? NotFound("Tarefa não encontrada ou não pertence a este usuário.")
                : Ok(task);
        }

        // POST: api/tasks (cria uma nova tarefa PARA O USUÁRIO LOGADO)
        [HttpPost]
        public async Task<ActionResult<TaskDto>> CreateTask(CreateTaskDto request)
        {
            var userId = GetUserId();
            var created = await _service.CreateTaskAsync(userId, request);
            return CreatedAtAction(nameof(GetTaskById), new { id = created.Id }, created);
        }

        // PUT: api/tasks/{id} (atualiza uma tarefa DO USUÁRIO LOGADO)
        [HttpPut("{id}")]
        public async Task<ActionResult<TaskDto>> UpdateTask(Guid id, UpdateTaskDto request)
        {
            var userId = GetUserId();
            var updated = await _service.UpdateTaskAsync(userId, id, request);
            return updated == null
                ? NotFound("Tarefa não encontrada ou não pertence a este usuário.")
                : Ok(updated);
        }

        // DELETE: api/tasks/{id} (deleta uma tarefa DO USUÁRIO LOGADO)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(Guid id)
        {
            var userId = GetUserId();
            var deleted = await _service.DeleteTaskAsync(userId, id);
            return deleted ? NoContent() : NotFound("Tarefa não encontrada ou não pertence a este usuário.");
        }

        // Método auxiliar para pegar o ID do usuário a partir do token JWT
        private Guid GetUserId()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString))
                throw new Exception("ID do usuário não encontrado no token.");

            return Guid.Parse(userIdString);
        }
    }
}
