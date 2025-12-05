using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CompetencySystem.Data;
using CompetencySystem.Models;
using CompetencySystem.DTOs;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CompetencySystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AppointmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST: api/appointment
        [HttpPost]
        public async Task<ActionResult<AppointmentDto>> CreateAppointment(CreateAppointmentDto createAppointmentDto)
        {
            var appointment = new Appointment
            {
                PatientId = createAppointmentDto.PatientId,
                DoctorId = 1, // Временно - нужно получить ID текущего врача из токена
                Diagnosis = createAppointmentDto.Diagnosis,
                Prescription = createAppointmentDto.Prescription,
                Recommendations = createAppointmentDto.Recommendations,
                NextVisitDate = createAppointmentDto.NextVisitDate
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            // Получаем данные пациента для ответа
            var patient = await _context.Patients.FindAsync(appointment.PatientId);

            var appointmentDto = new AppointmentDto
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                PatientName = patient?.FullName,
                DoctorId = appointment.DoctorId,
                AppointmentDate = appointment.AppointmentDate,
                Diagnosis = appointment.Diagnosis,
                Prescription = appointment.Prescription,
                Recommendations = appointment.Recommendations,
                NextVisitDate = appointment.NextVisitDate,
                CreatedAt = appointment.CreatedAt
            };

            return CreatedAtAction(nameof(GetAppointment), new { id = appointment.Id }, appointmentDto);
        }

        // GET: api/appointment/patient/5
        [HttpGet("patient/{patientId}")]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetPatientAppointments(int patientId)
        {
            var appointments = await _context.Appointments
                .Where(a => a.PatientId == patientId)
                .OrderByDescending(a => a.AppointmentDate)
                .Select(a => new AppointmentDto
                {
                    Id = a.Id,
                    PatientId = a.PatientId,
                    PatientName = a.Patient.FullName,
                    DoctorId = a.DoctorId,
                    AppointmentDate = a.AppointmentDate,
                    Diagnosis = a.Diagnosis,
                    Prescription = a.Prescription,
                    Recommendations = a.Recommendations,
                    NextVisitDate = a.NextVisitDate,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();

            return Ok(appointments);
        }

        // GET: api/appointment/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AppointmentDto>> GetAppointment(int id)
        {
            var appointment = await _context.Appointments
                .Where(a => a.Id == id)
                .Select(a => new AppointmentDto
                {
                    Id = a.Id,
                    PatientId = a.PatientId,
                    PatientName = a.Patient.FullName,
                    DoctorId = a.DoctorId,
                    AppointmentDate = a.AppointmentDate,
                    Diagnosis = a.Diagnosis,
                    Prescription = a.Prescription,
                    Recommendations = a.Recommendations,
                    NextVisitDate = a.NextVisitDate,
                    CreatedAt = a.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (appointment == null)
            {
                return NotFound();
            }

            return appointment;
        }

        private bool AppointmentExists(int id)
        {
            return _context.Appointments.Any(e => e.Id == id);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAppointment(int id, UpdateAppointmentDto updateAppointmentDto)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
            {
                return NotFound();
            }

            // Обновляем поля
            if (!string.IsNullOrEmpty(updateAppointmentDto.Diagnosis))
                appointment.Diagnosis = updateAppointmentDto.Diagnosis;

            if (!string.IsNullOrEmpty(updateAppointmentDto.Prescription))
                appointment.Prescription = updateAppointmentDto.Prescription;

            if (updateAppointmentDto.Recommendations != null)
                appointment.Recommendations = updateAppointmentDto.Recommendations;

            if (updateAppointmentDto.NextVisitDate.HasValue)
                appointment.NextVisitDate = updateAppointmentDto.NextVisitDate.Value;

            appointment.UpdatedAt = DateTime.UtcNow;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AppointmentExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/appointment/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAppointment(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
            {
                return NotFound();
            }

            _context.Appointments.Remove(appointment);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}