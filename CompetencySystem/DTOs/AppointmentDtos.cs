using System;

namespace CompetencySystem.DTOs
{
    public class CreateAppointmentDto
    {
        public int PatientId { get; set; }
        public string Diagnosis { get; set; }
        public string Prescription { get; set; }
        public string Recommendations { get; set; }
        public DateTime? NextVisitDate { get; set; }
    }

    public class AppointmentDto
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; }
        public int DoctorId { get; set; }
        public string DoctorName { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Diagnosis { get; set; }
        public string Prescription { get; set; }
        public string Recommendations { get; set; }
        public DateTime? NextVisitDate { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class UpdateAppointmentDto
    {
        public string Diagnosis { get; set; }
        public string Prescription { get; set; }
        public string Recommendations { get; set; }
        public DateTime? NextVisitDate { get; set; }
    }
}