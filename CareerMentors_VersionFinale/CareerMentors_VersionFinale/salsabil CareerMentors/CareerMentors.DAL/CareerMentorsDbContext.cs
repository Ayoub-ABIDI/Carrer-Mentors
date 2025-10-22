using System;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using CareerMentors.BL.Entities;
using Microsoft.EntityFrameworkCore;

namespace CareerMentors.DAL
{
    public class CareerMentorsDbContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<Job> Jobs { get; set; }
        public DbSet<JobApplication> JobApplications { get; set; } // Add JobApplications DbSet

        public CareerMentorsDbContext(DbContextOptions<CareerMentorsDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure Identity tables (if required, uncomment and modify)
            /*
            builder.HasDefaultSchema("Identity");
            builder.Entity<IdentityUser>(entity =>
            {
                entity.ToTable(name: "User");
            });
            builder.Entity<IdentityRole>(entity =>
            {
                entity.ToTable(name: "Role");
            });
            builder.Entity<IdentityUserRole<string>>(entity =>
            {
                entity.ToTable("UserRoles");
            });
            builder.Entity<IdentityUserClaim<string>>(entity =>
            {
                entity.ToTable("UserClaims");
            });
            builder.Entity<IdentityUserLogin<string>>(entity =>
            {
                entity.ToTable("UserLogins");
            });
            builder.Entity<IdentityRoleClaim<string>>(entity =>
            {
                entity.ToTable("RoleClaims");
            });
            builder.Entity<IdentityUserToken<string>>(entity =>
            {
                entity.ToTable("UserTokens");
            });
            */

            // Configure relationships for Job and JobApplication entities
            builder.Entity<JobApplication>()
                .HasOne(ja => ja.Job)
                .WithMany()
                .HasForeignKey(ja => ja.JobId)
                .OnDelete(DeleteBehavior.Cascade);

            // Additional configurations can go here
        }
    }
}
