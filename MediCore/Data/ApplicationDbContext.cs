using MediCore.Data.Model.Entities;
using MediCore.Data.Model.Requests;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

public class ApplicationDbContext : IdentityDbContext<AppUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Manager> Managers { get; set; }
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Receptionist> Receptionists { get; set; }
    public DbSet<It> ITStaff { get; set; }
    public DbSet<Patient> Patients { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<LabRoom> LabRooms { get; set; }
    public DbSet<XrayRoom> XrayRooms { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<XrayRequest> XrayRequests { get; set; }
    public DbSet<LabTestRequest> LabTestRequests { get; set; }
    public DbSet<Prescription> Prescriptions { get; set; }
    public DbSet<Test> Tests { get; set; }
    public DbSet<MedicalRecord> MedicalRecords { get; set; }
    public DbSet<Result> Results { get; set; }
    public DbSet<Diagnosis> Diagnoses { get; set; }
    public DbSet<Message> Messages { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Room - IT (1:1)
        modelBuilder.Entity<Room>()
            .HasOne(r => r.It)
            .WithOne(i => i.Room)
            .HasForeignKey<It>(i => i.RoomId)
            .OnDelete(DeleteBehavior.SetNull);

        // LabRoom - IT (1:1)
        modelBuilder.Entity<It>()
            .HasOne(i => i.LabRoom)
            .WithOne(l => l.It)
            .HasForeignKey<It>(i => i.LabRoomId)
            .OnDelete(DeleteBehavior.Restrict);

        // XrayRoom - IT (1:1)
        modelBuilder.Entity<It>()
            .HasOne(i => i.XrayRoom)
            .WithOne(x => x.It)
            .HasForeignKey<It>(i => i.XrayRoomId)
            .OnDelete(DeleteBehavior.Restrict);

        // LabRoom - Patient (1:*)
        modelBuilder.Entity<LabRoom>()
            .HasOne(l => l.Patient)
            .WithMany(p => p.LabRooms)
            .HasForeignKey(l => l.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        // XrayRoom - Patient (1:*)
        modelBuilder.Entity<XrayRoom>()
            .HasOne(x => x.Patient)
            .WithMany(p => p.XrayRooms)
            .HasForeignKey(x => x.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        // LabRoom - Doctor (1:*)
        modelBuilder.Entity<LabRoom>()
            .HasOne(l => l.Doctor)
            .WithMany(d => d.LabRooms)
            .HasForeignKey(l => l.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        // XrayRoom - Doctor (1:*)
        modelBuilder.Entity<XrayRoom>()
            .HasOne(x => x.Doctor)
            .WithMany(d => d.XrayRooms)
            .HasForeignKey(x => x.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        // New: Appointment - Patient (1:*)
        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Patient)
            .WithMany(p => p.Appointments)
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        // New: XrayRequest - Patient (1:*)
        modelBuilder.Entity<XrayRequest>()
            .HasOne(xr => xr.Patient)
            .WithMany(p => p.XrayRequests)
            .HasForeignKey(xr => xr.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        // New: LabTestRequest - Patient (1:*)
        modelBuilder.Entity<LabTestRequest>()
            .HasOne(lr => lr.Patient)
            .WithMany(p => p.LabTestRequests)
            .HasForeignKey(lr => lr.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        // New: MedicalRecord - Patient (1:*)
        modelBuilder.Entity<MedicalRecord>()
            .HasOne(mr => mr.Patient)
            .WithMany(p => p.MedicalRecords)
            .HasForeignKey(mr => mr.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
    .HasOne(a => a.Receptionist)
    .WithMany(r => r.Appointments)
    .HasForeignKey(a => a.ReceptionistId)
    .OnDelete(DeleteBehavior.Restrict);  // أو NoAction

        modelBuilder.Entity<Diagnosis>()
    .HasOne(d => d.Patient)
    .WithMany(p => p.Diagnoses)
    .HasForeignKey(d => d.PatientId)
    .OnDelete(DeleteBehavior.Restrict);  // أو DeleteBehavior.NoAction

        modelBuilder.Entity<Prescription>()
    .HasOne(p => p.Patient)
    .WithMany(pat => pat.Prescriptions)
    .HasForeignKey(p => p.PatientId)
    .OnDelete(DeleteBehavior.Restrict); // أو DeleteBehavior.NoAction

        modelBuilder.Entity<Test>()
    .HasOne(t => t.Patient)
    .WithMany(p => p.Tests)
    .HasForeignKey(t => t.PatientId)
    .OnDelete(DeleteBehavior.Restrict); // أو NoAction



        // Salary & Cost Formats
        modelBuilder.Entity<It>()
            .Property(i => i.Salary)
            .HasColumnType("decimal(18, 2)");

        modelBuilder.Entity<Doctor>()
            .Property(d => d.Salary)
            .HasColumnType("decimal(18, 2)");

        modelBuilder.Entity<Manager>()
            .Property(m => m.Salary)
            .HasColumnType("decimal(18, 2)");

        modelBuilder.Entity<Room>()
            .Property(r => r.Cost)
            .HasColumnType("decimal(18, 2)");
    }
}

