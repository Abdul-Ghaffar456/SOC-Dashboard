using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace WinFormsApp1
{
    public class AgContext : DbContext
    {
        // Constructor specifically for DI if needed, though OnConfiguring is also used for simplicity in WinForms
        public AgContext()
        {
        }

        public AgContext(DbContextOptions<AgContext> options)
            : base(options)
        {
        }

        public DbSet<Analyst> Analysts { get; set; }
        public DbSet<Incident> Incidents { get; set; }
        public DbSet<Asset> Assets { get; set; }
        public DbSet<EvidenceArtifact> EvidenceArtifacts { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Data Source=localhost;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Application Name=\"SQL Server Management Studio\";Command Timeout=0"
                );
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // --- Relationships ---

            // Many-to-Many: Incident <-> Asset
            modelBuilder.Entity<Incident>()
                .HasMany(i => i.Assets)
                .WithMany(a => a.Incidents)
                .UsingEntity(j => j.ToTable("IncidentAssets"));

            // One-to-Many: Incident -> EvidenceArtifact (Cascade Delete)
            modelBuilder.Entity<Incident>()
                .HasMany(i => i.EvidenceArtifacts)
                .WithOne(e => e.Incident)
                .HasForeignKey(e => e.IncidentId)
                .OnDelete(DeleteBehavior.Cascade);

            // One-to-Many: Analyst -> Incident
            modelBuilder.Entity<Incident>()
                .HasOne(i => i.Analyst)
                .WithMany(a => a.Incidents)
                .HasForeignKey(i => i.AnalystId)
                .OnDelete(DeleteBehavior.SetNull); // Keep incident even if analyst is deleted? Or Restrict. Let's start with SetNull or Restrict.


            // --- Constraints ---

            // Unique CallSign for Analyst
            modelBuilder.Entity<Analyst>()
                .HasIndex(a => a.CallSign)
                .IsUnique();


            // --- Seeding ---

            // Seed Analysts
            modelBuilder.Entity<Analyst>().HasData(
                new Analyst
                {
                    Id = 1,
                    FullName = "Sarah Connor",
                    CallSign = "IRON-LADY",
                    ClearanceLevel = "L3",
                    IsActive = true
                },
                new Analyst
                {
                    Id = 2,
                    FullName = "John Doe",
                    CallSign = "ROOKIE-1",
                    ClearanceLevel = "L1",
                    IsActive = true
                }
            );

            // Seed Assets
            modelBuilder.Entity<Asset>().HasData(
                new Asset
                {
                    Id = 1,
                    Hostname = "SRV-DC01",
                    IPAddress = "192.168.1.10",
                    OSVersion = "Windows Server 2022",
                    CriticalityScore = 10
                },
                new Asset
                {
                    Id = 2,
                    Hostname = "WEB-PROD-01",
                    IPAddress = "10.0.0.50",
                    OSVersion = "Ubuntu 22.04 LTS",
                    CriticalityScore = 8
                },
                new Asset
                {
                    Id = 3,
                    Hostname = "WORKSTATION-HR",
                    IPAddress = "192.168.1.105",
                    OSVersion = "Windows 11 Enterprise",
                    CriticalityScore = 3
                }
            );
        }
    }
}
