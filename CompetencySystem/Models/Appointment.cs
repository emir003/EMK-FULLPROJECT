using System;
using System.ComponentModel.DataAnnotations;

namespace CompetencySystem.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [Required]
        public int PatientId { get; set; }
        public Patient Patient { get; set; }

        [Required]
        public int DoctorId { get; set; } // ID врача (пользователя)

        [Required]
        public DateTime AppointmentDate { get; set; } = DateTime.UtcNow;

        [Required]
        [StringLength(500)]
        public string Diagnosis { get; set; }

        [Required]
        [StringLength(1000)]
        public string Prescription { get; set; }

        [StringLength(500)]
        public string Recommendations { get; set; }

        public DateTime? NextVisitDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}