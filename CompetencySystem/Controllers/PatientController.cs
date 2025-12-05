// Controllers/PatientController.cs
using CompetencySystem.Data;
using CompetencySystem.DTOs;
using CompetencySystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace CompetencySystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PatientController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/patient/profile
        [HttpGet("profile")]
        [Authorize]
        public async Task<ActionResult<PatientProfileDto>> GetPatientProfile()
        {
            try
            {
                // ВАЖНО! Берём ID пациента из JWT
                var idClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                var roleClaim = User.FindFirst(ClaimTypes.Role);

                if (idClaim == null || roleClaim == null)
                    return Unauthorized("Токен повреждён");

                if (roleClaim.Value != "Patient")
                    return Unauthorized("Вы не пациент!");

                int patientId = int.Parse(idClaim.Value);

                // Теперь ищем пациента по его ID
                var patient = await _context.Patients
                    .Where(p => p.Id == patientId)
                    .FirstOrDefaultAsync();

                if (patient == null)
                    return NotFound("Пациент не найден");

                var appointments = await _context.Appointments
                    .Where(a => a.PatientId == patient.Id)
                    .OrderByDescending(a => a.AppointmentDate)
                    .ToListAsync();

                var dto = new PatientProfileDto
                {
                    Id = patient.Id,
                    FullName = patient.FullName,
                    Phone = patient.Phone,
                    Email = patient.Email,
                    BirthDate = patient.BirthDate,
                    Address = patient.Address,
                    Login = patient.Login,
                    MedicalCardNumber = patient.MedicalCardNumber,
                    MedicalHistory = patient.MedicalHistory,
                    CreatedAt = patient.CreatedAt,
                    Appointments = appointments.Select(a => new PatientAppointmentDto
                    {
                        Id = a.Id,
                        AppointmentDate = a.AppointmentDate,
                        Diagnosis = a.Diagnosis,
                        Prescription = a.Prescription,
                        Recommendations = a.Recommendations,
                        NextVisitDate = a.NextVisitDate
                    }).ToList(),
                    TestResults = new List<PatientTestResultDto>()
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ошибка сервера: {ex.Message}");
            }
        }


        // Остальные методы остаются без изменений...
        // GET: api/patient
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PatientDto>>> GetPatients()
        {
            var patients = await _context.Patients
                .OrderBy(p => p.FullName)
                .Select(p => new PatientDto
                {
                    Id = p.Id,
                    FullName = p.FullName,
                    Phone = p.Phone,
                    Email = p.Email,
                    BirthDate = p.BirthDate,
                    Address = p.Address,
                    Login = p.Login,
                    MedicalCardNumber = p.MedicalCardNumber,
                    MedicalHistory = p.MedicalHistory,
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt
                })
                .ToListAsync();

            return Ok(patients);
        }

        // GET: api/patient/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PatientDto>> GetPatient(int id)
        {
            var patient = await _context.Patients
                .Where(p => p.Id == id)
                .Select(p => new PatientDto
                {
                    Id = p.Id,
                    FullName = p.FullName,
                    Phone = p.Phone,
                    Email = p.Email,
                    BirthDate = p.BirthDate,
                    Address = p.Address,
                    Login = p.Login,
                    MedicalCardNumber = p.MedicalCardNumber,
                    MedicalHistory = p.MedicalHistory,
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt
                })
                .FirstOrDefaultAsync();

            if (patient == null)
            {
                return NotFound();
            }

            return patient;
        }

        // POST: api/patient
        [HttpPost]
        public async Task<ActionResult<PatientDto>> CreatePatient(CreatePatientDto createPatientDto)
        {
            // Проверка уникальности логина
            if (await _context.Patients.AnyAsync(p => p.Login == createPatientDto.Login))
            {
                return BadRequest("Пациент с таким логином уже существует");
            }

            // Проверка уникальности телефона
            if (await _context.Patients.AnyAsync(p => p.Phone == createPatientDto.Phone))
            {
                return BadRequest("Пациент с таким телефоном уже существует");
            }

            var patient = new Patient
            {
                FullName = createPatientDto.FullName,
                Phone = createPatientDto.Phone,
                Email = createPatientDto.Email,
                BirthDate = createPatientDto.BirthDate,
                Address = createPatientDto.Address,
                Login = createPatientDto.Login,
                Password = createPatientDto.Password,
                MedicalCardNumber = createPatientDto.MedicalCardNumber,
                MedicalHistory = createPatientDto.MedicalHistory
            };

            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();

            var patientDto = new PatientDto
            {
                Id = patient.Id,
                FullName = patient.FullName,
                Phone = patient.Phone,
                Email = patient.Email,
                BirthDate = patient.BirthDate,
                Address = patient.Address,
                Login = patient.Login,
                MedicalCardNumber = patient.MedicalCardNumber,
                MedicalHistory = patient.MedicalHistory,
                CreatedAt = patient.CreatedAt,
                UpdatedAt = patient.UpdatedAt
            };

            return CreatedAtAction(nameof(GetPatient), new { id = patient.Id }, patientDto);
        }

        // PUT: api/patient/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePatient(int id, UpdatePatientDto updatePatientDto)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null)
            {
                return NotFound();
            }

            if (!string.IsNullOrEmpty(updatePatientDto.Login) && updatePatientDto.Login != patient.Login)
            {
                if (await _context.Patients.AnyAsync(p => p.Login == updatePatientDto.Login && p.Id != id))
                {
                    return BadRequest("Пациент с таким логином уже существует");
                }
            }

            if (!string.IsNullOrEmpty(updatePatientDto.Phone) && updatePatientDto.Phone != patient.Phone)
            {
                if (await _context.Patients.AnyAsync(p => p.Phone == updatePatientDto.Phone && p.Id != id))
                {
                    return BadRequest("Пациент с таким телефоном уже существует");
                }
            }

            // Обновляем поля
            if (!string.IsNullOrEmpty(updatePatientDto.FullName))
                patient.FullName = updatePatientDto.FullName;

            if (!string.IsNullOrEmpty(updatePatientDto.Phone))
                patient.Phone = updatePatientDto.Phone;

            if (updatePatientDto.Email != null)
                patient.Email = updatePatientDto.Email;

            if (updatePatientDto.BirthDate.HasValue)
                patient.BirthDate = updatePatientDto.BirthDate.Value;

            if (updatePatientDto.Address != null)
                patient.Address = updatePatientDto.Address;

            if (!string.IsNullOrEmpty(updatePatientDto.Login))
                patient.Login = updatePatientDto.Login;

            if (!string.IsNullOrEmpty(updatePatientDto.Password))
                patient.Password = updatePatientDto.Password;

            if (updatePatientDto.MedicalCardNumber != null)
                patient.MedicalCardNumber = updatePatientDto.MedicalCardNumber;

            if (updatePatientDto.MedicalHistory != null)
                patient.MedicalHistory = updatePatientDto.MedicalHistory;

            patient.UpdatedAt = System.DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/patient/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePatient(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return NotFound();

            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // GET: api/patient/search?name=Иванов
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<PatientDto>>> SearchPatients([FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return await GetPatients();

            var patients = await _context.Patients
                .Where(p => p.FullName.Contains(name))
                .OrderBy(p => p.FullName)
                .Select(p => new PatientDto
                {
                    Id = p.Id,
                    FullName = p.FullName,
                    Phone = p.Phone,
                    Email = p.Email,
                    BirthDate = p.BirthDate,
                    Address = p.Address,
                    Login = p.Login,
                    MedicalCardNumber = p.MedicalCardNumber,
                    MedicalHistory = p.MedicalHistory,
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt
                })
                .ToListAsync();

            return Ok(patients);
        }

        private bool PatientExists(int id)
        {
            return _context.Patients.Any(e => e.Id == id);
        }
    }
}