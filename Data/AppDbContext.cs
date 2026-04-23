
using System;
using Microsoft.EntityFrameworkCore;
using SmartQueue.Models;

namespace SmartQueue.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> option) : base(option)
        {

        }

        public DbSet<User> Users { get; set; }

        public DbSet<Patient> Patients { get; set; }

        public DbSet<Doctor> Doctors { get; set; }

        public DbSet<Queue> Queues { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(u => u.UserID);
            });

            modelBuilder.Entity<Patient>(entity =>
            {
                entity.ToTable("Patients");
                entity.HasKey(p => p.PatientID);
            });

            modelBuilder.Entity<Doctor>(entity =>
            {
                entity.ToTable("Doctors");
                entity.HasKey(d => d.DoctorID);
            });

            modelBuilder.Entity<Queue>(entity =>
            {
                entity.ToTable("Queues");
                entity.HasKey(q => q.QueueID);

                entity.HasOne(q => q.Patient)
                    .WithMany()
                    .HasForeignKey(q => q.PatientID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(q => q.Doctor)
                    .WithMany()
                    .HasForeignKey(q => q.DoctorID)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}