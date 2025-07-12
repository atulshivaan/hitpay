using HIT.DAL.Models;
using HIT.DAL.Models.Employee;
using HIT.DAL.Models.ShiftModles;
using HIT.DAL.Models.ShiftRelations;
using Microsoft.EntityFrameworkCore;

namespace HIT.DAL.db
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // 🔐 Auth
        public DbSet<User> Users { get; set; }
        public DbSet<OTPLog> OTPLogs { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }
        public DbSet<UserTrial> UserTrials { get; set; }

        public DbSet<Permission> Permissions { get; set; }

        // 👨‍💼 Employees
        public DbSet<Employee> Employees { get; set; }
        public DbSet<EmployeeLogin> EmployeeLogins { get; set; }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Designation> Designations { get; set; }
        public DbSet<WorkLocation> WorkLocations { get; set; }

        // 💸 Payroll
        public DbSet<PaySchedule> PaySchedules { get; set; }
        public DbSet<Shift> Shifts { get; set; }
        public DbSet<DepartmentShift> DepartmentShifts { get; set; } // 👈 NEW

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // User Config
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.UserId);
                entity.Property(u => u.EmailOrPhone).IsRequired().HasMaxLength(100);
                entity.Property(u => u.PasswordHash).IsRequired();
                entity.Property(u => u.Role).IsRequired();
                entity.Property(u => u.IsVerified).HasDefaultValue(false);
                entity.Property(u => u.CreatedAt).IsRequired();
            });

            modelBuilder.Entity<UserTrial>(entity =>
            {
                entity.HasKey(ut => ut.TrialId);
                entity.Property(ut => ut.UserId).IsRequired();
                entity.Property(ut => ut.TrialStart).IsRequired();
                entity.Property(ut => ut.TrialEnd).IsRequired();
            });

            // Employee Config
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.EmployeeCode).IsRequired().HasMaxLength(50);
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.WorkEmail).IsRequired().HasMaxLength(100);
                entity.Property(e => e.MobileNumber).HasMaxLength(20);
                entity.Property(e => e.Gender).HasMaxLength(10);
            });

            modelBuilder.Entity<Department>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<Designation>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<WorkLocation>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<PaySchedule>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<EmployeeLogin>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.CreatedAt).IsRequired();
            });

            modelBuilder.Entity<Shift>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ShiftName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ShiftStart).IsRequired();
                entity.Property(e => e.ShiftEnd).IsRequired();
                entity.Property(e => e.IsShiftMarginEnabled);
                entity.Property(e => e.MarginBeforeShift);
                entity.Property(e => e.MarginAfterShift);
                entity.Property(e => e.IsCoreHoursEnabled);
                entity.Property(e => e.CoreStart);
                entity.Property(e => e.CoreEnd);
                entity.Property(e => e.IsWeekendBasedOnLocation);
                entity.Property(e => e.HasShiftAllowance);
                entity.Property(e => e.ShiftAllowanceAmount).HasPrecision(18, 2); ;
            });

            // 🔗 Join Table Config
            modelBuilder.Entity<DepartmentShift>(entity =>
            {
                entity.HasKey(ds => new { ds.ShiftId, ds.DepartmentId });

                entity.HasOne(ds => ds.Shift)
                    .WithMany(s => s.DepartmentShifts)
                    .HasForeignKey(ds => ds.ShiftId);

                entity.HasOne(ds => ds.Department)
                    .WithMany() // If you want Department.Shifts, add the nav prop.
                    .HasForeignKey(ds => ds.DepartmentId);
            });
        }
    }
}
