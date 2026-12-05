using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using timeManagement.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace timeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TimeSessionsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TimeSessionsController(AppDbContext context)
        {
            _context = context;
        }

        // 1. ЗАПУСК ТАЙМЕРА (Начать сессию по задаче)
        [HttpPost("start/{taskId}")]
        public async Task<IActionResult> StartTimer(int taskId)
        {
            var task = await _context.Tasks.FindAsync(taskId);
            if (task == null) return NotFound("Задача не найдена");

            // Временно ставим UserId = 1 (как и в контроллере задач)
            var session = new TimeSession
            {
                TaskId = taskId,
                UserId = 1,
                StartedAt = DateTime.UtcNow,
                Duration = 0
            };

            _context.TimeSessions.Add(session);

            // Меняем статус задачи на "В процессе"
            task.Status = "in_progress";

            await _context.SaveChangesAsync();
            return Ok(new { message = "Таймер запущен", sessionId = session.SessionId });
        }

        // 2. ОСТАНОВКА ТАЙМЕРА
        [HttpPost("stop/{sessionId}")]
        public async Task<IActionResult> StopTimer(int sessionId)
        {
            var session = await _context.TimeSessions.FindAsync(sessionId);
            if (session == null) return NotFound("Сессия не найдена");
            if (session.EndedAt != null) return BadRequest("Сессия уже остановлена");

            session.EndedAt = DateTime.UtcNow;

            // Вычисляем длительность в секундах
            var duration = (session.EndedAt.Value - session.StartedAt).TotalSeconds;
            session.Duration = (int)duration;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Таймер остановлен", duration = session.Duration });
        }

        // 3. ПОЛУЧИТЬ ВСЕ СЕССИИ ПО ЗАДАЧЕ
        [HttpGet("task/{taskId}")]
        public async Task<IActionResult> GetSessionsByTask(int taskId)
        {
            var sessions = await _context.TimeSessions
                .Where(s => s.TaskId == taskId)
                .OrderByDescending(s => s.StartedAt)
                .ToListAsync();

            return Ok(sessions);
        }
    }
}