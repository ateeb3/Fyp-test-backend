using FYP.API.Data;
using FYP.API.Models.DTO;
using FYP.API.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using static FYP.API.Models.Enums.RoleEnum;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace FYP.API.Services
{
    public class AuthService(FYPDbContext _db, IConfiguration configuration) : IAuthService
    {
        public async Task<User> Register(UserDto request)
        {
            if (await _db.Users.AnyAsync(u => u.UserName == request.UserName))
            {
                throw new Exception("UserName already Exists");
            }
            User user = new User();
            var hashedPassword = new PasswordHasher<User>()
                .HashPassword(user, request.Password);
            user.UserName = request.UserName;
            user.PasswordHash = hashedPassword;
            user.Role = Roles.Admin;
            user.Email = request.Email;
            user.IsActive = request.IsActive;
            user.CreatedAt = DateTime.UtcNow;

            _db.Users.Add(user);
            _db.SaveChanges();
            return user;
        }

        public async Task<string> Login(LoginUserDto request)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.UserName == request.UserName);

            // CHANGE 1: Throw exception if user not found (triggers 404 in controller)
            if (user == null)
            {
                throw new KeyNotFoundException("Username not found");
            }


            // CHANGE 2: Throw exception if password wrong (triggers 401 in controller)
            if (new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException("Incorrect password");
            }

            return CreateToken(user);
        }

        private string CreateToken(User user)
        {
            var claims = new List<Claim> {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(configuration.GetValue<string>("AppSettings:Token")!)
                );
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            var tokenDescriptor = new JwtSecurityToken(
                issuer: configuration.GetValue<string>("AppSettings:issuer"),
                audience: configuration.GetValue<string>("AppSettings:audience"),
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: creds
                );

            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }

        public async Task<bool> RegisterCoordinator(UserDto request)
        {
            if (await _db.Users.AnyAsync(u => u.UserName == request.UserName))
            {
                return false;
            }
            User user = new User();
            var hashedPassowrd = new PasswordHasher<User>()
                .HashPassword(user, request.Password);
            user.UserName = request.UserName;
            user.PasswordHash = hashedPassowrd;
            user.Role = Roles.Coordinator;
            user.Email = request.Email;
            user.IsActive = request.IsActive;
            user.CreatedAt = DateTime.UtcNow;
            _db.Users.Add(user);
            _db.SaveChanges();
            return true;
        }

        public async Task<bool> RegisterTeacher(UserDto request)
        {
            if (await _db.Users.AnyAsync(u => u.UserName == request.UserName))
            {
                return false;
            }
            User user = new User();
            var hashedPassowrd = new PasswordHasher<User>()
                .HashPassword(user, request.Password);
            user.UserName = request.UserName;
            user.PasswordHash = hashedPassowrd;
            user.Role = Roles.Teacher;
            user.Email = request.Email;
            user.IsActive = request.IsActive;
            user.CreatedAt = DateTime.UtcNow;
            _db.Users.Add(user);
            _db.SaveChanges();
            return true;
        }

        public async Task<bool> RegisterStudent(UserDto request)
        {
            if (await _db.Users.AnyAsync(u => u.UserName == request.UserName))
            {
                return false;
            }
            User user = new User();
            var hashedPassowrd = new PasswordHasher<User>()
                .HashPassword(user, request.Password);
            user.UserName = request.UserName;
            user.PasswordHash = hashedPassowrd;
            user.Role = Roles.Student;
            user.Email = request.Email;
            user.IsActive = request.IsActive;
            user.CreatedAt = DateTime.UtcNow;
            _db.Users.Add(user);
            _db.SaveChanges();
            return true;
        }

        public async Task<bool> ChangePassword(Guid userId, string currentPassword, string newPassword)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null)
            {
                return false;
            }

            var passwordHasher = new PasswordHasher<User>();
            var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, currentPassword);

            if (result != PasswordVerificationResult.Success)
            {
                return false;
            }

            user.PasswordHash = passwordHasher.HashPassword(user, newPassword);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}