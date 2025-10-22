using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Domain.Entities.Users;
using Domain.Enum;
using System.Security.Cryptography;
using System.Text;
using Application.Common.Interfaces;

namespace Infrastructure.Data;

public static class ApplicationDbContextSeed
{
    public static async Task SeedAsync(ApplicationDbContext context, ILogger<ApplicationDbContext> logger, IPasswordHasher passwordHasher)
    {
        try
        {
            // Ensure database is created
            await context.Database.MigrateAsync();
            await SeedUsersAsync(context, logger, passwordHasher);
            
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    private static async Task SeedUsersAsync(ApplicationDbContext context, ILogger<ApplicationDbContext> logger, IPasswordHasher passwordHasher)
    {
        // Check if users already exist
        if (await context.Users.AnyAsync())
        {
            return;
        }

        var users = new List<User>
        {
            new User
            {
                FirstName = "ادمین",
                LastName = "ادمینی",
                Email = "admin@outlook",
                Phone = "0911111111",
                IdCode="1111111111",
                PasswordHash = passwordHasher.HashPassword("Qazwqazwamir01"),
                SectionOrganization = "مرکز فناوری اطلاعات",
                Role = UserRole.Admin,
                CreatedDate = DateTime.UtcNow,
                CreatedBy = "System",
                IsActive=true
            },

        };

        await context.Users.AddRangeAsync(users);
        await context.SaveChangesAsync();
        
        logger.LogInformation($"Seeded {users.Count} default users");
    }

   
}