using ComplaintSystem.Domain.Constants;
using ComplaintSystem.Domain.Entities;
using ComplaintSystem.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ComplaintSystem.Infrastructure.Data;

// Seeds a default Admin account on startup so the system is immediately testable after Update-Database.
public static class DbSeeder
{
    public static async Task SeedAdminAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasherService>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

        try
        {
            if (!await context.Database.CanConnectAsync())
            {
                logger.LogWarning("Database is not reachable yet. Run Update-Database in Package Manager Console.");
                return;
            }

            var adminExists = await context.Users.AnyAsync(u => u.Role == Roles.Admin);
            if (adminExists)
            {
                return;
            }

            var adminEmail = configuration["SeedAdmin:Email"] ?? "admin@civicdesk.local";
            var adminPassword = configuration["SeedAdmin:Password"];

            if (string.IsNullOrWhiteSpace(adminPassword))
            {
                logger.LogWarning("SeedAdmin:Password is not configured in appsettings.json. Skipping admin seed.");
                return;
            }

            var adminUser = new User
            {
                FullName = "System Administrator",
                Email = adminEmail.Trim().ToLowerInvariant(),
                Role = Roles.Admin,
                CreatedAt = DateTime.UtcNow
            };

            adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, adminPassword);

            context.Users.Add(adminUser);
            await context.SaveChangesAsync();

            logger.LogInformation("Seeded demo Admin account ({Email}).", adminUser.Email);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not run Admin seeder. Ensure EF Core migrations have been applied via Update-Database.");
        }
    }
}
