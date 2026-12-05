using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using timeManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace timeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TasksController(AppDbContext context)
        {
            _context = context;
        }

        // 1. ПОЛУЧИТЬ ВСЕ ЗАДАЧИ (с фильтрацией по статусу, категории, приоритету)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetTasks([FromQuery] string? status, [FromQuery] int? categoryId, [FromQuery] string? priority)
        {
            var query = _context.Tasks.AsQueryable();

            if (!string.IsNullOrEmpty(status))
                query = query.Where(t => t.Status == status);

            if (categoryId.HasValue)
                query = query.Where(t => t.CategoryId == categoryId);

            if (!string.IsNullOrEmpty(priority))
                query = query.Where(t => t.Priority == priority);

            return await query.ToListAsync();
        }

        // 2. СОЗДАТЬ ЗАДАЧУ
        [HttpPost]
        public async Task<ActionResult<TaskItem>> CreateTask(TaskItem task)
        {
            // В реальном приложении UserId берется из токена авторизации, 
            // пока для теста ставим 1 (первого пользователя).
            task.UserId = 1;
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTask), new { id = task.TaskId }, task);
        }

        // 3. ПОЛУЧИТЬ ОДНУ ЗАДАЧУ
        [HttpGet("{id}")]
        public async Task<ActionResult<TaskItem>> GetTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return NotFound();
            return task;
        }

        // 4. РЕДАКТИРОВАТЬ ЗАДАЧУ
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, TaskItem task)
        {
            if (id != task.TaskId) return BadRequest();

            _context.Entry(task).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Tasks.Any(e => e.TaskId == id)) return NotFound();
                else throw;
            }
            return NoContent();
        }

        // 5. УДАЛИТЬ ЗАДАЧУ
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return NotFound();

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}