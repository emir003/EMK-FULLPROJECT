using Microsoft.AspNetCore.Mvc;
using CompetencySystem.Data;
using CompetencySystem.DTOs;
using CompetencySystem.Services;
using Microsoft.EntityFrameworkCore;

namespace CompetencySystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly JwtService _jwt;

        public AuthController(ApplicationDbContext db, JwtService jwt)
        {
            _db = db;
            _jwt = jwt;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.Login) || string.IsNullOrWhiteSpace(req.Password))
            {
                return BadRequest(new { message = "Логин и пароль обязательны" });
            }

            // Сначала проверяем сотрудников
            var user = await _db.Users.SingleOrDefaultAsync(u => u.Login == req.Login);
            if (user != null && PasswordService.VerifyHashedPassword(user.PasswordHash, req.Password))
            {
                var token = _jwt.GenerateToken(user.Id.ToString(), user.Login, user.Role);
                return Ok(new LoginResponse
                {
                    Token = token,
                    Role = user.Role
                });
            }

            // Если не нашли сотрудника, проверяем пациентов
            var patient = await _db.Patients.SingleOrDefaultAsync(p => p.Login == req.Login);
            if (patient != null && patient.Password == req.Password) // Пароль пациентов без хеширования
            {
                var token = _jwt.GenerateToken(patient.Id.ToString(), patient.Login, "Patient");
                return Ok(new LoginResponse
                {
                    Token = token,
                    Role = "Patient"
                });
            }

            return Unauthorized(new { message = "Неверный логин или пароль" });
        }

        [HttpGet("check")]
        public IActionResult Check()
        {
            return Ok(new { message = "API работает ✅" });
        }
    }
}