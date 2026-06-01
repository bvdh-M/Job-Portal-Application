using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ElevateWorkForceSolutions.Models;

namespace ElevateWorkForceSolutions.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Job> Jobs { get; set; } = default!;
        public DbSet<JobApplication> JobApplications { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // SQLite doesn't support decimal, so convert to double
            builder.Entity<Job>()
                .Property(j => j.Salary)
                .HasConversion<double>();

            // Configure relationships
            builder.Entity<Job>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(j => j.PostedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<JobApplication>()
                .HasOne(ja => ja.Job)
                .WithMany(j => j.Applications)
                .HasForeignKey(ja => ja.JobId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<JobApplication>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(ja => ja.ApplicantUserId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}