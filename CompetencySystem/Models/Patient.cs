// Models/Patient.cs
public class Patient
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public DateTime BirthDate { get; set; }
    public string Address { get; set; }
    public string Login { get; set; }
    public string Password { get; set; } // Должно быть Password, а не PasswordHash
    public string MedicalCardNumber { get; set; }
    public string MedicalHistory { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}