using System;
using System.Collections.Generic;
using System.Text;
using DataAccess.Model;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Context
{
    public class FitPulseDbContext: DbContext
    {
        public FitPulseDbContext(DbContextOptions<FitPulseDbContext> options) : base(options)
        {
        }

        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<ClassType> ClassTypes { get; set; }
        public DbSet<FitnessClass> FitnessClasses { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Member>()
                .HasIndex(m => m.MemberNumber)
                .IsUnique();

            modelBuilder.Entity<FitnessClass>()
                .HasOne(fc => fc.Instructor)
                .WithMany(i => i.FitnessClasses)
                .HasForeignKey(fc => fc.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FitnessClass>()
                .HasOne(fc => fc.ClassType)
                .WithMany(ct => ct.FitnessClasses)
                .HasForeignKey(fc => fc.ClassTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            //Hardkodet data til test
            modelBuilder.Entity<Instructor>().HasData(
                new Instructor { Id = 1, Name = "Gina Lynegaard", Email = "Gina@fitpulse.dk", Specialties = "Pilates, Yoga", IsActive = true },
                new Instructor { Id = 2, Name = "Nina Kier", Email = "Nina@fitpulse.dk", Specialties = "Yoga, Mobilitet", IsActive = true }
            );

            modelBuilder.Entity<ClassType>().HasData(
                new ClassType { Id = 1, Name = "Morgen Yoga", Description = "Rolig start på dagen med fokus på smidighed og vejrtrækning.", DefaultDurationMinutes = 60, DifficultyLevel = "Let" },
                new ClassType { Id = 2, Name = "CrossFit", Description = "Træning der får pulsen helt op.", DefaultDurationMinutes = 45, DifficultyLevel = "Hård" },
                new ClassType { Id = 3, Name = "Indoor Cycling", Description = "Energi-fyldt cykling til god musik.", DefaultDurationMinutes = 50, DifficultyLevel = "Middel" },
                new ClassType { Id = 4, Name = "Pilates", Description = "Styrker kroppen og forbedrer balancen.", DefaultDurationMinutes = 50, DifficultyLevel = "Middel" }

            );

            modelBuilder.Entity<Member>().HasData(
                new Member { Id = 1, Name = "Celina Jensen", Email = "celina@mail.dk", PhoneNumber = "11223344", MemberNumber = "1001", MembershipType = MembershipStatus.Aktiv },
                new Member { Id = 2, Name = "Anne Møller", Email = "anne@mail.dk", PhoneNumber = "22334455", MemberNumber = "1002", MembershipType = MembershipStatus.Aktiv },
                new Member { Id = 3, Name = "Tony Nielsen", Email = "tony@mail.dk", PhoneNumber = "33445566", MemberNumber = "1003", MembershipType = MembershipStatus.Bero }
            );

            modelBuilder.Entity<FitnessClass>().HasData(
                new FitnessClass
                {
                    Id = 1,
                    ClassTypeId = 1,
                    InstructorId = 2,
                    Room = "Sal 2 (Mind & Body)",
                    StartTime = new DateTime(2026, 12, 5, 9, 0, 0),
                    EndTime = new DateTime(2026, 12, 5, 10, 0, 0),
                    MaxCapacity = 15
                },
                new FitnessClass
                {
                    Id = 2,
                    ClassTypeId = 2,
                    InstructorId = 1,
                    Room = "Sal 1",
                    StartTime = new DateTime(2026, 12, 9, 17, 0, 0),
                    EndTime = new DateTime(2026, 12, 9, 17, 45, 0),
                    MaxCapacity = 20
                },
                new FitnessClass
                {
                    Id = 3,
                    ClassTypeId = 3,
                    InstructorId = 1,
                    Room = "Spinning-sal",
                    StartTime = new DateTime(2026, 12, 10, 16, 30, 0),
                    EndTime = new DateTime(2026, 12, 10, 17, 20, 0),
                    MaxCapacity = 2
                }
            );

            modelBuilder.Entity<Booking>().HasData(
                new Booking
                {
                    Id = 1,
                    MemberId = 1,
                    FitnessClassId = 1,
                    BookingTime = new DateTime(2026, 12, 1, 12, 0, 0),
                    IsCheckedIn = true
                },
                new Booking
                {
                    Id = 2,
                    MemberId = 1,
                    FitnessClassId = 2,
                    BookingTime = new DateTime(2026, 12, 6, 14, 30, 0),
                    IsCheckedIn = false
                }
            );
        }

    }
}
