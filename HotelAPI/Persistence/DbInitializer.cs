using System.Data;
using System.Security.Cryptography;
using System.Text;
using HotelAPI.DBC;
using HotelAPI.Enum;
using HotelAPI.IRepository.User;
using Microsoft.EntityFrameworkCore;

namespace Persistence
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(DataContext context, IUserRepository userRepository, string? adminPassword)
        {
            // Ensure database is created and migrated
            await context.Database.MigrateAsync();

            // Include soft-deleted rows so a deleted seed admin is not silently re-created as a duplicate.
            var adminExists = await context.Users.IgnoreQueryFilters().AnyAsync(u => u.FullName == "Hotel Admin");
            if (adminExists)
                return;

            if (string.IsNullOrWhiteSpace(adminPassword))
                throw new InvalidOperationException("No admin user exists and SeedAdmin:Password is not configured. Run: dotnet user-secrets set SeedAdmin:Password <password>");

            var hmac = new HMACSHA512();
            var adminUser = new Users
            {
                FullName = "Hotel Admin",
                Email = "admin@hotelapi.com",
                PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(adminPassword)),
                PasswordSalt = hmac.Key,
                Role = UserRole.Admin,
                PhoneNumber = "0000000000",
                CreatedAt = DateTime.UtcNow
            };

            await userRepository.AddAsync(adminUser);
            await context.SaveChangesAsync();
        }
    }
}