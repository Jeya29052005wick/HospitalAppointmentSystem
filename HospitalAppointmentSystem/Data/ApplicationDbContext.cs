
using HospitalAppointmentSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalAppointmentSystem.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Shared entities - Member 1
    public DbSet<User> Users => Set<User>();
    public DbSet<Patient> Patients => Set<Patient>();

    // Doctor and Department entities - Member 2
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<DoctorDepartment> DoctorDepartments => Set<DoctorDepartment>();
    public DbSet<DoctorSchedule> DoctorSchedules => Set<DoctorSchedule>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.UserId);

            entity.Property(u => u.FullName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(150);

            entity.HasIndex(u => u.Email)
                .IsUnique();

            entity.Property(u => u.PasswordHash)
                .IsRequired();

            entity.Property(u => u.Role)
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.Property(u => u.IsActive)
                .HasDefaultValue(true);

            entity.Property(u => u.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");
        });

        // Patient configuration
        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasKey(p => p.PatientId);

            entity.Property(p => p.PhoneNumber)
                .IsRequired()
                .HasMaxLength(15);

            entity.Property(p => p.Address)
                .IsRequired()
                .HasMaxLength(300);

            entity.Property(p => p.Gender)
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.HasOne(p => p.User)
                .WithOne(u => u.Patient)
                .HasForeignKey<Patient>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(p => p.UserId)
                .IsUnique();
        });

        // Doctor configuration
        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.HasKey(d => d.DoctorId);

            entity.Property(d => d.LicenseNumber)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(d => d.LicenseNumber)
                .IsUnique();

            entity.Property(d => d.Specialization)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(d => d.ConsultationFee)
                .HasPrecision(10, 2);

            entity.HasOne<User>()
                .WithOne(u => u.Doctor)
                .HasForeignKey<Doctor>(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(d => d.UserId)
                .IsUnique();
        });

        // Department configuration
        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(d => d.DepartmentId);

            entity.Property(d => d.DepartmentName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(d => d.Description)
                .HasMaxLength(300);
        });

        // Doctor-Department relationship
        modelBuilder.Entity<DoctorDepartment>(entity =>
        {
            entity.HasKey(dd => dd.DoctorDepartmentId);

            entity.HasOne(dd => dd.Doctor)
                .WithMany(d => d.DoctorDepartments)
                .HasForeignKey(dd => dd.DoctorId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(dd => dd.Department)
                .WithMany(d => d.DoctorDepartments)
                .HasForeignKey(dd => dd.DepartmentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(dd => new { dd.DoctorId, dd.DepartmentId })
                .IsUnique();
        });

        // Doctor Schedule configuration
        modelBuilder.Entity<DoctorSchedule>(entity =>
        {
            entity.HasKey(ds => ds.DoctorScheduleId);

            entity.Property(ds => ds.DayOfWeek)
                .IsRequired()
                .HasMaxLength(15);

            entity.HasOne(ds => ds.Doctor)
                .WithMany(d => d.DoctorSchedules)
                .HasForeignKey(ds => ds.DoctorId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
