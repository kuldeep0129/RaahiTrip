using Domain.Common.Constants;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Idnetity;
using Domain.Entity.Model.User;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Identity
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            using var scope = serviceProvider.CreateScope();
            var services = scope.ServiceProvider;
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var db = services.GetRequiredService<ApplicationDbContext>();
            var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("IdentitySeeder");

            foreach (var role in AppRoles.All)
            {
                if (await roleManager.RoleExistsAsync(role)) continue;

                var result = await roleManager.CreateAsync(new IdentityRole(role));
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Role creation failed: {role}. " + string.Join(", ", result.Errors.Select(x => x.Description)));
                }
                logger.LogInformation("Identity role created: {Role}", role);
            }

            bool.TryParse(configuration["BootstrapAdmin:Enabled"], out var bootstrapEnabled);
            if (!bootstrapEnabled)
            {
                logger.LogInformation("SuperAdmin bootstrap is disabled.");
                return;
            }

            var email = configuration["BootstrapAdmin:Email"]?.Trim();
            var password = configuration["BootstrapAdmin:Password"];
            var firstName = configuration["BootstrapAdmin:FirstName"] ?? "Super";
            var lastName = configuration["BootstrapAdmin:LastName"] ?? "Admin";

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                throw new InvalidOperationException("BootstrapAdmin email and password must be configured.");

            var admin = await userManager.FindByEmailAsync(email);
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    IsActive = true,
                    CreatedAtUtc = DateTime.UtcNow
                };

                var createResult = await userManager.CreateAsync(admin, password);
                if (!createResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        "SuperAdmin creation failed: " + string.Join(", ", createResult.Errors.Select(x => x.Description)));
                }
                logger.LogInformation("Bootstrap SuperAdmin account created.");
            }

            if (!await db.UserDetails.AnyAsync(x => x.UserId == admin.Id))
            {
                db.UserDetails.Add(new UserDetails
                {
                    UserId = admin.Id,
                    FirstName = firstName,
                    LastName = lastName,
                    DisplayName = $"{firstName} {lastName}",
                    RegistrationSource = RegistrationProvider.Email,
                    IsActive = true
                });
                await db.SaveChangesAsync();
            }

            if (!await userManager.IsInRoleAsync(admin, AppRoles.SuperAdmin))
            {
                var roleResult = await userManager.AddToRoleAsync(admin, AppRoles.SuperAdmin);
                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        "SuperAdmin role assignment failed: " + string.Join(", ", roleResult.Errors.Select(x => x.Description)));
                }
                logger.LogInformation("SuperAdmin role assigned.");
            }
        }
    }
}