using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Entities;

namespace PRN232.LMS.API.Data
{
    public class DatabaseSeeder
    {
        private readonly LmsContext _context;
        private readonly PasswordHasher<User> _passwordHasher = new();

        public DatabaseSeeder(LmsContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            if (await _context.Users.AnyAsync())
            {
                return;
            }

            var admin = new User
            {
                Username = "admin",
                Role = "Admin"
            };
            admin.PasswordHash = _passwordHasher.HashPassword(admin, "Admin@123");

            var user = new User
            {
                Username = "user1",
                Role = "User"
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, "User@123");

            await _context.Users.AddRangeAsync(admin, user);
            await _context.SaveChangesAsync();
        }
    }
}
