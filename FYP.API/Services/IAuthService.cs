using FYP.API.Models.DTO;
using FYP.API.Models.Entities;

namespace FYP.API.Services
{
    public interface IAuthService
    {
        Task<User> Register(UserDto request);
        Task<bool> RegisterCoordinator(UserDto request);
        Task<bool> RegisterTeacher(UserDto request);
        Task<bool> RegisterStudent(UserDto request);
        Task<string> Login(LoginUserDto request);
        Task<bool> ChangePassword(Guid userId, string currentPassword, string newPassword);
        
    }
}
