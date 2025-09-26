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
        public static async Task SeedAsync(DataContext context, IUserRepository userRepository)
        {
            // Ensure database is created and migrated
            await context.Database.MigrateAsync();
            
            var adminExists = await userRepository.UserExists("Hotel Admin");
            if (adminExists)
                return;

            var hmac = new HMACSHA512();
            var adminUser = new Users
            {
                FullName = "Hotel Admin",
                Email = "admin@hotelapi.com",
                PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes("Admin@123")),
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