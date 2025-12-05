// DTOs/PatientDtos.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CompetencySystem.DTOs
{
    public class CreatePatientDto
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required]
        [StringLength(20)]
        public string Phone { get; set; }

        [EmailAddress]
        [StringLength(50)]
        public string Email { get; set; }

        [Required]
        public DateTime BirthDate { get; set; }

        [StringLength(200)]
        public string Address { get; set; }

        [Required]
        [StringLength(100)]
        public string Login { get; set; }

        [Required]
        [StringLength(100)]
        public string Password { get; set; }

        [StringLength(20)]
        public string MedicalCardNumber { get; set; }

        [StringLength(500)]
        public string MedicalHistory { get; set; }
    }

    public class UpdatePatientDto
    {
        [StringLength(100)]
        public string FullName { get; set; }

        [StringLength(20)]
        public string Phone { get; set; }

        [EmailAddress]
        [StringLength(50)]
        public string Email { get; set; }

        public DateTime? BirthDate { get; set; }

        [StringLength(200)]
        public string Address { get; set; }

        [StringLength(100)]
        public string Login { get; set; }

        [StringLength(100)]
        public string Password { get; set; }

        [StringLength(20)]
        public string MedicalCardNumber { get; set; }

        [StringLength(500)]
        public string MedicalHistory { get; set; }
    }

    public class PatientDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public DateTime BirthDate { get; set; }
        public string Address { get; set; }
        public string Login { get; set; }
        public string MedicalCardNumber { get; set; }
        public string MedicalHistory { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    // Новые DTOs для профиля пациента
    public class PatientProfileDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public DateTime BirthDate { get; set; }
        public string Address { get; set; }
        public string Login { get; set; }
        public string MedicalCardNumber { get; set; }
        public string MedicalHistory { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<PatientAppointmentDto> Appointments { get; set; } = new List<PatientAppointmentDto>();
        public List<PatientTestResultDto> TestResults { get; set; } = new List<PatientTestResultDto>();
    }

    public class PatientAppointmentDto
    {
        public int Id { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Diagnosis { get; set; }
        public string Prescription { get; set; }
        public string Recommendations { get; set; }
        public DateTime? NextVisitDate { get; set; }
    }

    public class PatientTestResultDto
    {
        public int Id { get; set; }
        public DateTime TestDate { get; set; }
        public string TestType { get; set; }
        public string Result { get; set; }
        public string NormalRange { get; set; }
        public string Notes { get; set; }
    }
}