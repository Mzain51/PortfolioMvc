using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PortfolioMvc.Models;

namespace PortfolioMvc.Data
{
    public class ApplicationDbContext : IdentityDbContext<User, IdentityRole<int>, int>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Summary> Summaries { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<Education> Educations { get; set; }
        public DbSet<Experience> Experiences { get; set; }
        public DbSet<Project> Projects { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ✅ Employee PK = UserId
            builder.Entity<Employee>()
                   .HasKey(e => e.UserId);

            // ✅ One-to-one: User ↔ Employee
            builder.Entity<Employee>()
                   .HasOne(e => e.User)
                   .WithOne()
                   .HasForeignKey<Employee>(e => e.UserId);

            // ✅ One-to-one Employee ↔ Summary
            builder.Entity<Employee>()
                   .HasOne(e => e.Summary)
                   .WithOne(s => s.Employee)
                   .HasForeignKey<Summary>(s => s.EmployeeId);

            // ✅ One-to-many Employee ↔ Skills
            builder.Entity<Employee>()
                   .HasMany(e => e.Skills)
                   .WithOne(s => s.Employee)
                   .HasForeignKey(s => s.EmployeeId);

            // ✅ One-to-many Employee ↔ Education
            builder.Entity<Employee>()
                   .HasMany(e => e.Educations)
                   .WithOne(ed => ed.Employee)
                   .HasForeignKey(ed => ed.EmployeeId);

            // ✅ One-to-many Employee ↔ Experience
            builder.Entity<Employee>()
                   .HasMany(e => e.Experiences)
                   .WithOne(ex => ex.Employee)
                   .HasForeignKey(ex => ex.EmployeeId);

            // ✅ One-to-many Employee ↔ Projects
            builder.Entity<Employee>()
                   .HasMany(e => e.Projects)
                   .WithOne(p => p.Employee)
                   .HasForeignKey(p => p.EmployeeId);
        }
    }
}
