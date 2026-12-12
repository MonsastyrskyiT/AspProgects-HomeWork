using Microsoft.AspNetCore.Identity;
using UserCQRSTemplate.Entity;

namespace UserCQRSTemplate.Services
{
    public static class AdminUserInitializer
    {
        public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration)
        {
            var email = configuration["InitialAdmin:Email"]?.Trim();
            var password = configuration["InitialAdmin:Password"];

            if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(password))
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException("Both InitialAdmin:Email and InitialAdmin:Password must be configured.");
            }

            await using var scope = services.CreateAsyncScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
            var existingUser = await userManager.FindByEmailAsync(email);

            if (existingUser is not null)
            {
                if (existingUser.Role != UserRoles.Admin)
                {
                    throw new InvalidOperationException("The configured initial administrator already exists with another role.");
                }

                return;
            }

            var admin = new User
            {
                Id = Guid.NewGuid(),
                UserName = email,
                Email = email,
                FirstName = "Administrator",
                Role = UserRoles.Admin,
                CreatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(admin, password);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    "Could not create the initial administrator: " +
                    string.Join("; ", result.Errors.Select(error => error.Description)));
            }
        }
    }
}
