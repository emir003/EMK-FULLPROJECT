using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CompetencySystem.Data;
using CompetencySystem.DTOs;
using CompetencySystem.Models;
using CompetencySystem.Services;
using Microsoft.EntityFrameworkCore;


namespace CompetencySystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public AdminController(ApplicationDbContext db) { _db = db; }


        [HttpPost("create-user")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest req)
        {
            if (await _db.Users.AnyAsync(u => u.Login == req.Login)) return BadRequest(new { message = "Логин уже занят" });
            var user = new User
            {
                FirstName = req.FirstName,
                LastName = req.LastName,
                BirthDate = req.BirthDate,
                Position = req.Position,
                Login = req.Login,
                PasswordHash = PasswordService.HashPassword(req.Password),
                Role = string.IsNullOrWhiteSpace(req.Role) ? "User" : req.Role
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            var dto = new DTOs.UserDto { Id = user.Id, FirstName = user.FirstName, LastName = user.LastName, BirthDate = user.BirthDate, Position = user.Position, Login = user.Login, Role = user.Role };
            return Ok(dto);
        }


        [HttpGet("users")]
        public async Task<IActionResult> GetUsers() => Ok(await _db.Users.Select(u => new DTOs.UserDto { Id = u.Id, FirstName = u.FirstName, LastName = u.LastName, BirthDate = u.BirthDate, Position = u.Position, Login = u.Login, Role = u.Role }).ToListAsync());


        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null) return NotFound();
            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("users/{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserRequest req)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null) return NotFound();

            user.FirstName = req.FirstName;
            user.LastName = req.LastName;
            user.BirthDate = req.BirthDate;
            user.Position = req.Position;
            user.Login = req.Login;
            if (!string.IsNullOrWhiteSpace(req.Password))
                user.PasswordHash = PasswordService.HashPassword(req.Password);
            user.Role = req.Role;

            await _db.SaveChangesAsync();

            return Ok(new DTOs.UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                BirthDate = user.BirthDate,
                Position = user.Position,
                Login = user.Login,
                Role = user.Role
            });
        }

    }
}