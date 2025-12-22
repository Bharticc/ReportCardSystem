using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ReportCardSystem.Models;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace ReportCardSystem.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new AppDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<AppDbContext>>()))
            {
                // Only seed if the Users table is empty
                if (!context.Users.Any())
                {
                    // Hash the admin password before saving
                    var adminPasswordHash = HashPassword("admin123");

                    // Add only the Admin user with hashed password
                    context.Users.Add(
                        new User
                        {
                            Username = "admin",
                            PasswordHash = adminPasswordHash,
                            Role = "Admin"
                        });

                    // Save to the database
                    context.SaveChanges();
                }
            }
        }

        // Helper method to hash the password using SHA-256
        private static byte[] HashPassword(string password)
        {
            using (var sha = SHA256.Create())
            {
                return sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            }
        }
    }
}
