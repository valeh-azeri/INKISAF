using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OzunuInkisaf.Application.Common.Interfaces;
using OzunuInkisaf.Domain.Entities;
using OzunuInkisaf.Domain.Enums;

namespace OzunuInkisaf.Infrastructure.Persistence.Seed;

/// <summary>
/// Runs at startup (see Program.cs). Applies any pending EF Core migrations
/// and, if the database has no admin yet, creates the first one.
///
/// The password comes from the "Seed:AdminPassword" setting (user secrets
/// locally, the Seed__AdminPassword environment variable on a server) and is
/// never stored in the code. Without a valid value no admin is created.
/// Existing admin accounts are never changed.
/// </summary>
public static class DbInitializer
{
    public const string AdminPasswordKey = "Seed:AdminPassword";
    public const string SeedAdminUsername = "admin";
    public const int MinAdminPasswordLength = 8;

    public static async Task InitializeAsync(
        ApplicationDbContext db,
        IPasswordHasher passwordHasher,
        ILogger logger,
        string? adminPassword)
    {
        await db.Database.MigrateAsync();

        var adminExists = await db.Users.AnyAsync(u => u.Role == UserRole.Admin);
        if (adminExists)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(adminPassword) || adminPassword.Length < MinAdminPasswordLength)
        {
            logger.LogError(
                "No admin account exists and none was created: set '{Key}' to a password of at least {MinLength} characters and restart.",
                AdminPasswordKey, MinAdminPasswordLength);
            return;
        }

        var (hash, salt) = passwordHasher.HashPassword(adminPassword);

        db.Users.Add(new User
        {
            FullName = "Administrator",
            Username = SeedAdminUsername,
            PasswordHash = hash,
            PasswordSalt = salt,
            Role = UserRole.Admin,
            IsActive = true,
            MustChangePassword = false,
        });

        await db.SaveChangesAsync();

        logger.LogInformation(
            "Created the first admin account '{Username}' with the password from '{Key}'.",
            SeedAdminUsername, AdminPasswordKey);
    }
}
