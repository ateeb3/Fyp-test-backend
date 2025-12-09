using FYP.API.Data;
using FYP.API.Models.Entities;
using FYP.API.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FYP.API.Services
{
    public class AdminInitializer
    {
        private readonly FYPDbContext _context;

        public AdminInitializer(FYPDbContext context)
        {
            _context = context;
        }

        public async Task SeedAdminUser()
        {
            // 1. Check if the default admin user already exists
            bool adminExists = await _context.Users.AnyAsync(u => u.UserName == "admin");

            if (adminExists)
            {
                return; // Admin user already exists, do nothing.
            }

            // 2. Create and hash password
            var adminUserId = Guid.NewGuid();
            var adminEntityId = Guid.NewGuid();
            var hasher = new PasswordHasher<User>();
            var hashedPassword = hasher.HashPassword(null, "AdminPass123!");

            // 3. Create User Entity
            var adminUser = new User
            {
                UserId = adminUserId,
                UserName = "admin",
                Email = "default@fyp-lms.com",
                PasswordHash = hashedPassword,
                Role = RoleEnum.Roles.Admin,
                CreatedAt = DateTime.UtcNow // Using UtcNow is safe here as it runs ONCE in the application flow
            };

            // 4. Create Admin Profile Entity
            var adminProfile = new Admin
            {
                AdminId = adminEntityId,
                FirstName = "System",
                LastName = "Admin",
                Email = "default@fyp-lms.com",
                UserId = adminUserId,
                Cnic = "00000-0000000-0",
                DateOfBirth = new DateTime(1990, 1, 1),
                PhoneNumber = "00000000000",
                Address = "123 Main Street",
                City = "Capital City",
                Province = ProvinceEnum.Provinces.Punjab,
                IsProfileComplete = true
            };

            // 5. Add to context and save
            _context.Users.Add(adminUser);
            _context.Admins.Add(adminProfile);
            await _context.SaveChangesAsync();
        }
    }
}