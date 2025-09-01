using Microsoft.EntityFrameworkCore;
using Inva.LawMax.Entities;

namespace Inva.LawMax.Data
{
    public class LawMaxDbContext : DbContext
    {
        public LawMaxDbContext(DbContextOptions<LawMaxDbContext> options) : base(options)
        {
        }

        public DbSet<Lawyer> Lawyers { get; set; }
        public DbSet<Case> Cases { get; set; }
        public DbSet<Hearing> Hearings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Lawyer entity
            modelBuilder.Entity<Lawyer>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
                entity.Property(e => e.PhoneNumber).HasMaxLength(20);
                entity.Property(e => e.LicenseNumber).HasMaxLength(50);
                entity.Property(e => e.Specialization).HasMaxLength(100);
                
                // Index for email uniqueness
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.LicenseNumber).IsUnique();
            });

            // Configure Case entity
            modelBuilder.Entity<Case>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CaseNumber).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.ClientName).HasMaxLength(200);
                entity.Property(e => e.ClientEmail).HasMaxLength(200);
                entity.Property(e => e.ClientPhone).HasMaxLength(20);
                
                // Relationships
                entity.HasOne(c => c.Lawyer)
                      .WithMany(l => l.Cases)
                      .HasForeignKey(c => c.LawyerId)
                      .OnDelete(DeleteBehavior.Restrict);
                
                // Index for case number uniqueness
                entity.HasIndex(e => e.CaseNumber).IsUnique();
            });

            // Configure Hearing entity
            modelBuilder.Entity<Hearing>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.Location).HasMaxLength(200);
                entity.Property(e => e.Judge).HasMaxLength(100);
                entity.Property(e => e.Notes).HasMaxLength(1000);
                
                // Relationships
                entity.HasOne(h => h.Case)
                      .WithMany(c => c.Hearings)
                      .HasForeignKey(h => h.CaseId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed lawyers
            modelBuilder.Entity<Lawyer>().HasData(
                new Lawyer
                {
                    Id = 1,
                    FirstName = "John",
                    LastName = "Smith",
                    Email = "john.smith@lawfirm.com",
                    PhoneNumber = "+1234567890",
                    LicenseNumber = "LAW001",
                    Specialization = "Criminal Law",
                    CreatedDate = DateTime.UtcNow
                },
                new Lawyer
                {
                    Id = 2,
                    FirstName = "Sarah",
                    LastName = "Johnson",
                    Email = "sarah.johnson@lawfirm.com",
                    PhoneNumber = "+1234567891",
                    LicenseNumber = "LAW002",
                    Specialization = "Corporate Law",
                    CreatedDate = DateTime.UtcNow
                }
            );

            // Seed cases
            modelBuilder.Entity<Case>().HasData(
                new Case
                {
                    Id = 1,
                    CaseNumber = "CASE-2024-001",
                    Title = "State vs. Defendant A",
                    Description = "Criminal case involving theft charges",
                    CaseType = CaseType.Criminal,
                    Status = CaseStatus.InProgress,
                    StartDate = DateTime.UtcNow.AddDays(-30),
                    ClientName = "State Prosecutor",
                    ClientEmail = "prosecutor@state.gov",
                    ClientPhone = "+1234567892",
                    LawyerId = 1
                },
                new Case
                {
                    Id = 2,
                    CaseNumber = "CASE-2024-002",
                    Title = "ABC Corp vs. XYZ Inc",
                    Description = "Corporate contract dispute",
                    CaseType = CaseType.Corporate,
                    Status = CaseStatus.Open,
                    StartDate = DateTime.UtcNow.AddDays(-15),
                    ClientName = "ABC Corporation",
                    ClientEmail = "legal@abccorp.com",
                    ClientPhone = "+1234567893",
                    LawyerId = 2
                }
            );

            // Seed hearings
            modelBuilder.Entity<Hearing>().HasData(
                new Hearing
                {
                    Id = 1,
                    Title = "Initial Hearing - State vs. Defendant A",
                    Description = "First court appearance for the case",
                    HearingType = HearingType.Initial,
                    Status = HearingStatus.Completed,
                    ScheduledDate = DateTime.UtcNow.AddDays(-20),
                    ActualStartTime = DateTime.UtcNow.AddDays(-20).AddHours(9),
                    ActualEndTime = DateTime.UtcNow.AddDays(-20).AddHours(10),
                    Location = "Courtroom 1, Downtown Court",
                    Judge = "Judge Williams",
                    Notes = "Defendant pleaded not guilty",
                    CaseId = 1
                },
                new Hearing
                {
                    Id = 2,
                    Title = "Pretrial Conference - ABC Corp vs. XYZ Inc",
                    Description = "Pretrial conference to discuss settlement options",
                    HearingType = HearingType.Pretrial,
                    Status = HearingStatus.Scheduled,
                    ScheduledDate = DateTime.UtcNow.AddDays(7),
                    Location = "Conference Room 3, Civil Court",
                    Judge = "Judge Anderson",
                    Notes = "Settlement discussions expected",
                    CaseId = 2
                }
            );
        }
    }
}