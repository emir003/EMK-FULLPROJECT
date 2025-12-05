using CompetencySystem.Data;
using CompetencySystem.DTOs;
using CompetencySystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;



namespace CompetencySystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MessageController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public MessageController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ---------------------------------------------------------
        // 📌 1. Получить список ВРАЧЕЙ
        // ---------------------------------------------------------
        [HttpGet("doctors")]
        public async Task<IActionResult> GetDoctors()
        {
            var doctors = await _db.Users
                .Where(u => u.Role == "User") // врач
                .Select(u => new {
                    u.Id,
                    FullName = u.FirstName + " " + u.LastName,
                    u.Position
                })
                .ToListAsync();

            return Ok(doctors);
        }

        // =========================================================
        // 🔐 Вспомогательный метод — взять ID и роль из JWT
        // =========================================================
        private (int userId, string role) GetUserFromToken()
        {
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            var roleClaim = User.FindFirst(ClaimTypes.Role);

            if (idClaim == null || roleClaim == null)
                throw new Exception("JWT token missing required claims.");

            return (int.Parse(idClaim.Value), roleClaim.Value);
        }


        // ---------------------------------------------------------
        // 📩 2. Отправка сообщения пациентом ИЛИ врачом
        // ---------------------------------------------------------
        [HttpPost("send")]
        [Authorize]
        public async Task<IActionResult> SendMessage([FromBody] SendMessageDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.MessageText))
                return BadRequest("Message text is empty");

            if (dto.ReceiverType != "doctor" && dto.ReceiverType != "patient")
                return BadRequest("ReceiverType must be 'doctor' or 'patient'");

            var (userId, role) = GetUserFromToken();

            bool isDoctor = role == "User";
            bool isPatient = role == "Patient";

            string senderType = isDoctor ? "doctor" : "patient";

            var message = new Message
            {
                SenderId = userId,
                SenderType = senderType,
                ReceiverId = dto.ReceiverId,
                ReceiverType = dto.ReceiverType.ToLower(),
                MessageText = dto.MessageText,
                CreatedAt = DateTime.Now
            };

            _db.Messages.Add(message);
            await _db.SaveChangesAsync();

            return Ok(new { success = true });
        }



        // ---------------------------------------------------------
        // 📨 3. История чата пациент ↔ врач
        // ---------------------------------------------------------
        [HttpGet("history")]
        [Authorize]
        public async Task<IActionResult> GetHistory(int patientId, int doctorId)
        {
            var list = await _db.Messages
                .Where(m =>
                    // пациент → врач
                    (m.SenderId == patientId && m.SenderType == "patient" &&
                     m.ReceiverId == doctorId && m.ReceiverType == "doctor")

                    ||

                    // врач → пациент
                    (m.SenderId == doctorId && m.SenderType == "doctor" &&
                     m.ReceiverId == patientId && m.ReceiverType == "patient")
                )
                .OrderBy(m => m.CreatedAt)
                .ToListAsync();

            return Ok(list);
        }

        // ---------------------------------------------------------
        // 📌 4. Список пациентов, которые писали врачУ (для UI врача)
        // ---------------------------------------------------------
        [HttpGet("my-patients")]
        [Authorize]
        public async Task<IActionResult> GetMyPatients()
        {
            var (doctorId, role) = GetUserFromToken();

            if (role != "User")
                return Unauthorized("Вы не являетесь врачом!");

            // Находим всех пациентов, которые писали врачу
            var patientIds = await _db.Messages
                .Where(m => m.ReceiverId == doctorId && m.ReceiverType == "doctor")
                .Select(m => m.SenderId)
                .Distinct()
                .ToListAsync();

            var patients = await _db.Patients
                .Where(p => patientIds.Contains(p.Id))
                .Select(p => new {
                    p.Id,
                    p.FullName,
                    p.MedicalCardNumber
                })
                .ToListAsync();

            return Ok(patients);
        }
    }
}
