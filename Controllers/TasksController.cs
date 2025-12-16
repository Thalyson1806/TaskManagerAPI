using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskManagerAPI.DTOs;
using TaskManagerAPI.Services;
using TaskManagerAPI.Services.Interfaces;

namespace TaskManagerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // IMPORTANTE: Exige autenticação JWT em TODOS os endpoints
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        /// <summary>
        /// Buscar todas as tarefas do usuário logado
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = GetUserId();
            var tasks = await _taskService.GetAllAsync(userId);
            return Ok(tasks);
        }

        /// <summary>
        /// Buscar uma tarefa específica por ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = GetUserId();
            var task = await _taskService.GetByIdAsync(id, userId);

            if (task == null)
            {
                return NotFound(new { message = "Tarefa não encontrada" });
            }

            return Ok(task);
        }

        /// <summary>
        /// Criar nova tarefa
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTaskRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = GetUserId();
            var task = await _taskService.CreateAsync(request, userId);

            return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
        }

        /// <summary>
        /// Atualizar tarefa existente
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = GetUserId();
            var task = await _taskService.UpdateAsync(id, request, userId);

            if (task == null)
            {
                return NotFound(new { message = "Tarefa não encontrada" });
            }

            return Ok(task);
        }

        /// <summary>
        /// Deletar tarefa
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetUserId();
            var success = await _taskService.DeleteAsync(id, userId);

            if (!success)
            {
                return NotFound(new { message = "Tarefa não encontrada" });
            }

            return NoContent();
        }

        // Método auxiliar para pegar o ID do usuário do token JWT
        private int GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim!);
        }
    }
}
