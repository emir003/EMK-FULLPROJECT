using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CompetencySystem.Data;
using CompetencySystem.DTOs;
using Microsoft.EntityFrameworkCore;


namespace CompetencySystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public UserController(ApplicationDbContext db) { _db = db; }


        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var idStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(idStr, out var id)) return Unauthorized();
            var u = await _db.Users.FindAsync(id);
            if (u == null) return NotFound();
            return Ok(new DTOs.UserDto { Id = u.Id, FirstName = u.FirstName, LastName = u.LastName, BirthDate = u.BirthDate, Position = u.Position, Login = u.Login, Role = u.Role });
        }
    }
}