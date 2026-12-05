using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using timeManagement.Models;
using System.Linq;
using System.Threading.Tasks;

namespace timeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        // 1. РЕГИСТРАЦИЯ
        [HttpPost("register")]
        public async Task<IActionResult> Register(User userDto)
        {
            if (await _context.Users.AnyAsync(u => u.Email == userDto.Email))
                return BadRequest("Пользователь с таким Email уже существует");

            // Хешируем пароль (превращаем в нечитаемый набор символов)
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(userDto.PasswordHash);

            var user = new User
            {
                Name = userDto.Name,
                Email = userDto.Email,
                PasswordHash = passwordHash
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Регистрация успешна", userId = user.UserId });
        }

        // 2. ВХОД (АВТОРИЗАЦИЯ)
        [HttpPost("login")]
        public async Task<IActionResult> Login(User loginDto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email);
            if (user == null) return Unauthorized("Неверный Email или пароль");

            // Проверяем, совпадает ли введенный пароль с тем, что в базе
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(loginDto.PasswordHash, user.PasswordHash);
            if (!isPasswordValid) return Unauthorized("Неверный Email или пароль");

            // В реальном проекте здесь выдается JWT-токен. 
            // Для курсовой мы просто возвращаем ID пользователя, чтобы фронтенд его запомнил.
            return Ok(new { message = "Вход выполнен", userId = user.UserId, name = user.Name });
        }
    }
}