using BookRentalSystem.DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

namespace BookRentalSystem.DataAccess.Data
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            // Get the UserManager service from the dependency injection container
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

            // Check if a super admin already exists
            var existingSuperAdmins = await userManager.GetUsersInRoleAsync(Role.SuperAdmin);
            if (existingSuperAdmins.Count > 0)
            {
                return;
            }

            // Get the configuration service to read super admin credentials from appsettings.json
            var configuration = services.GetRequiredService<IConfiguration>();
            var superAdminEmail = configuration["SuperAdmin:Email"];
            var superAdminPassword = configuration["SuperAdmin:Password"];

            // Validate that the super admin email and password are provided 
            if (string.IsNullOrWhiteSpace(superAdminEmail) || string.IsNullOrWhiteSpace(superAdminPassword))
            {
                throw new InvalidOperationException("Super admin email or password is missing.");
            }

            // Check if the super admin email already exists in the database
            if (await userManager.FindByEmailAsync(superAdminEmail) != null)
            {
                throw new InvalidOperationException("Super admin email is already in use.");
            }

            // Create a new super admin user and mark the email as confirmed
            var superAdminUser = new IdentityUser
            {
                UserName = superAdminEmail,
                Email = superAdminEmail,
                EmailConfirmed = true
            };

            // Create the super admin user with the specified password and assign the SuperAdmin role
            var result = await userManager.CreateAsync(superAdminUser, superAdminPassword);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException("Failed to create the super admin.");
            }

            var roleResult = await userManager.AddToRoleAsync(superAdminUser, Role.SuperAdmin);
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException("Failed to assign the SuperAdmin role.");
            }
        }
    }
}
