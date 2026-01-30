using Microsoft.EntityFrameworkCore;
using EmployeePayroll.Models;
using static EmployeePayroll.Helpers.CapitalizeFirstLetter;

namespace EmployeePayroll.Data
{
    public class EmployeeDbContext : DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Employee>()
                .HasQueryFilter(e => e.LogDel == 0); //  Soft delete filter

            modelBuilder.Entity<Employee>()
            .Property(e => e.WorkingDays)
            .HasConversion(
                v => v.ToUpper(),   // Save to DB as UPPERCASE
                v => v              // Read from DB as-is
            );

            modelBuilder.Entity<Employee>()
             .Property(e => e.LastName)
            .HasConversion(
                v => string.Join(" ", v.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                    .Select(w => char.ToUpper(w[0]) + w.Substring(1).ToLower())),
                v => v
            );

            modelBuilder.Entity<Employee>()
            .Property(e => e.FirstName)
            .HasConversion(
                v => string.Join(" ", v.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                    .Select(w => char.ToUpper(w[0]) + w.Substring(1).ToLower())),
                v => v
            );

            modelBuilder.Entity<Employee>()
            .Property(e => e.MiddleName)
            .HasConversion(
                v => Capitalize(v),   // Save formatted
                v => v                           // Read as-is
            );
        }
    }
}