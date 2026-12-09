using Microsoft.AspNetCore.Identity;

namespace ShelfLife.Data;

// Runs once at startup (Development only):
//  1. creates the Admin and Customer roles if they don't exist
//  2. creates one admin and one sample customer account for testing
// Emails and passwords are read from User Secrets, so they are never committed to GitHub.
public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("IdentitySeeder");

        // 1. Roles
        foreach (var role in new[] { AppRoles.Admin, AppRoles.Customer })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(role));
                ThrowIfFailed(result, $"create role '{role}'");
                logger.LogInformation("Created role {Role}", role);
            }
        }

        // 2. Demo accounts
        await EnsureUserAsync(userManager, logger,
            config["Seed:AdminEmail"], config["Seed:AdminPassword"], "ShelfLife Admin", AppRoles.Admin);

        await EnsureUserAsync(userManager, logger,
            config["Seed:CustomerEmail"], config["Seed:CustomerPassword"], "Sample Customer", AppRoles.Customer);
    }

    private static async Task EnsureUserAsync(
        UserManager<ApplicationUser> userManager, ILogger logger,
        string? email, string? password, string fullName, string role)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Skipped the {Role} demo account: add Seed settings in User Secrets.", role);
            return;
        }

        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = fullName
            };
            var created = await userManager.CreateAsync(user, password);
            ThrowIfFailed(created, $"create demo user '{email}'");
            logger.LogInformation("Created demo {Role} account {Email}", role, email);
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            var added = await userManager.AddToRoleAsync(user, role);
            ThrowIfFailed(added, $"add '{email}' to role '{role}'");
        }
    }

    private static void ThrowIfFailed(IdentityResult result, string action)
    {
        if (!result.Succeeded)
        {
            var reasons = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Could not {action}: {reasons}");
        }
    }
}