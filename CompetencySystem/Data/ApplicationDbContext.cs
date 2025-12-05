using Microsoft.EntityFrameworkCore;
using CompetencySystem.Models;


namespace CompetencySystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSet для таблицы пользователей (если есть)
        public DbSet<User> Users { get; set; }

        // DbSet для таблицы пациентов
        public DbSet<Patient> Patients { get; set; }
        // DbSet для таблицы Записей
        public DbSet<Appointment> Appointments { get; set; }

        // DbSet для таблицы Сообщения 
        public DbSet<Message> Messages { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Конфигурация для таблицы Patients
            modelBuilder.Entity<Patient>(entity =>
            {
                // Первичный ключ
                entity.HasKey(p => p.Id);

                // Настройка столбцов
                entity.Property(p => p.FullName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(p => p.Phone)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(p => p.Email)
                    .HasMaxLength(50);

                entity.Property(p => p.BirthDate)
                    .IsRequired();

                entity.Property(p => p.Address)
                    .HasMaxLength(200);

                entity.Property(p => p.Login)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(p => p.Password)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(p => p.MedicalCardNumber)
                    .HasMaxLength(20);

                entity.Property(p => p.MedicalHistory)
                    .HasMaxLength(500);

                // Значения по умолчанию
                entity.Property(p => p.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(p => p.UpdatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                // Уникальные индексы
                entity.HasIndex(p => p.Login)
                    .IsUnique();

                entity.HasIndex(p => p.Phone)
                    .IsUnique();

                entity.HasIndex(p => p.MedicalCardNumber)
                    .IsUnique()
                    .HasFilter("[MedicalCardNumber] IS NOT NULL");
            });

            // В метод OnModelCreating добавьте:
            modelBuilder.Entity<Appointment>(entity =>
            {
                entity.HasKey(a => a.Id);

                entity.Property(a => a.Diagnosis)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(a => a.Prescription)
                    .IsRequired()
                    .HasMaxLength(1000);

                entity.Property(a => a.Recommendations)
                    .HasMaxLength(500);

                entity.Property(a => a.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(a => a.UpdatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                // Связь с пациентом
                entity.HasOne(a => a.Patient)
                    .WithMany()
                    .HasForeignKey(a => a.PatientId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}