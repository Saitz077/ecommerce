using Entities.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace EcomApp.Infrastructure.Extensions
{
    public static class AplicationExtension
    {
        public static void ConfigureLocalization(this WebApplication app)
        {
            app.UseRequestLocalization(options =>
            {
                options.AddSupportedCultures("tr-TR")
                .AddSupportedUICultures("tr-TR")
                .SetDefaultCulture("tr-TR");
            });
        }

        public static async Task ConfigureDefaultAdminUser(this IApplicationBuilder app)
        {
            const string adminUser = "Admin";
            const string adminPassword = "Admin.0777";

            // User Manager
            UserManager<User> userManager = app
                .ApplicationServices
                .CreateScope()
                .ServiceProvider
                .GetRequiredService<UserManager<User>>();

            // Role Manager
            RoleManager<IdentityRole<int>> roleManager = app
                .ApplicationServices
                .CreateScope()
                .ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole<int>>>();

            // Admin rolünü kontrol et ve oluþtur
            if (!await roleManager.RoleExistsAsync(adminUser))
            {
                var role = new IdentityRole<int> { Name = adminUser };
                var roleResult = await roleManager.CreateAsync(role);
                if (!roleResult.Succeeded)
                {
                    throw new Exception("Admin role could not be created.");
                }
            }

            // Admin kullanýcýyý kontrol et ve oluþtur
            User user = await userManager.FindByNameAsync(adminUser);
            if (user == null)
            {
                user = new User
                {
                    Name = "Admin User",
                    UserName = "Admin", // Kullanýcý adý yalnýzca harflerden oluþuyor
                    NormalizedUserName = "ADMIN",
                    Email = "admin12@gmail.com",
                    NormalizedEmail = "ADMIN12@GMAIL.COM",
                    PhoneNumber = "5045020033",
                    EmailConfirmed = true,
                    Address = "Default Address"
                };

                var result = await userManager.CreateAsync(user, adminPassword);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new Exception($"Admin user could not be created. Errors: {errors}");
                }

                // Admin rolünü kullanýcýya ata
                var roleResult = await userManager.AddToRoleAsync(user, adminUser);
                if (!roleResult.Succeeded)
                {
                    throw new Exception("System have problems with role definition for admin.");
                }
            }
        }
    }
}
