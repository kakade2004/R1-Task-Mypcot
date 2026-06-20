using Braintree;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace R1_Task_Mypcot.Models
{
    public class AppDbContext : IdentityDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Students> Students { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var hasher = new PasswordHasher<ApplicationUser>();

            var admin1 = new ApplicationUser
            {
                Id = "1",
                UserName = "admin@2004",
                NormalizedUserName = "ADMIN@2004",
                Email = "admin@gmail.com",
                NormalizedEmail = "ADMIN@GMAIL.COM",
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString("D")
            };

            admin1.PasswordHash = hasher.HashPassword(admin1, "Admin@123");

            var admin2 = new ApplicationUser
            {
                Id = "2",
                UserName = "Adminuser@2004",
                NormalizedUserName = "USER@2004",
                Email = "user@gmail.com",
                NormalizedEmail = "USER@GMAIL.COM",
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString("D")
            };

            admin2.PasswordHash = hasher.HashPassword(admin2, "AdminUser@123");

            modelBuilder.Entity<ApplicationUser>().HasData(
                admin1,
                admin2
            );
        }
    }

      
 }