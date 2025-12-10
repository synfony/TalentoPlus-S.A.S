using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TalentoAdmin.Web.Models;

namespace TalentoAdmin.Web.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Person> Persons { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure the inheritance hierarchy for Person
            modelBuilder.Entity<Person>()
                .ToTable("Persons")
                .HasDiscriminator<string>("PersonType")
                .HasValue<Employee>("Employee")
                .HasValue<Admin>("Admin");

            // Configure the one-to-one relationship between ApplicationUser and Admin
            // Admin has the foreign key (UserId) to ApplicationUser
            modelBuilder.Entity<Admin>()
                .HasOne(a => a.User)
                .WithOne() // No navigation property back from ApplicationUser to Admin
                .HasForeignKey<Admin>(a => a.UserId);
        }
    }
}
