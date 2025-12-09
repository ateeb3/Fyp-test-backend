using FYP.API.Data;
using FYP.API.Models.DTO;
using FYP.API.Models.Entities;
using FYP.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FYP.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService, FYPDbContext _db) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<ActionResult<User>> Register(UserDto request)
        {
            var user = await authService.Register(request);
            if (user is null)
                return BadRequest("UserName already exists");
            return Ok(user);
        }

        // CHANGE 3: Wrapped in Try/Catch to handle specific errors
        [HttpPost("Login")]
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginUserDto request)
        {
            try
            {
                var token = await authService.Login(request);

                // We fetch the user again to get the Role for the response DTO
                // (Optimized: Using FirstAsync since Login service already confirmed user exists)
                var user = await _db.Users.FirstAsync(u => u.UserName == request.UserName);

                return Ok(new AuthResponseDto { Token = token, Role = user.Role.ToString() });
            }
            catch (KeyNotFoundException ex)
            {
                // Returns 404 - Frontend says: "Username not found"
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                // Returns 401 - Frontend says: "Incorrect password"
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // Returns 500/400 - Frontend says: "Server error"
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("RegisterCoordinator")]
        public async Task<ActionResult<bool>> RegisterCoordinator(UserDto dto)
        {
            var user = await authService.RegisterCoordinator(dto);
            if (user is false)
                return BadRequest("Username is already registered");
            return Ok(user);
        }

        [Authorize(Roles = "Coordinator")]
        [HttpPost("RegisterTeacher")]
        public async Task<ActionResult<bool>> RegisterTeacher(UserDto dto)
        {
            var user = await authService.RegisterTeacher(dto);
            if (user is false)
                return BadRequest("Username is already registered");
            return Ok(user);
        }

        [Authorize(Roles = "Coordinator")]
        [HttpPost("RegisterStudent")]
        public async Task<ActionResult<bool>> RegisterStudent(UserDto dto)
        {
            var user = await authService.RegisterStudent(dto);
            if (user is false)
                return BadRequest("Username is already registered");
            return Ok(user);
        }

        [Authorize]
        [HttpPost("ChangePassword")]
        public async Task<ActionResult<bool>> ChangePassword(ChangePasswordDto dto)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                return Unauthorized("Invalid user");
            }

            var result = await authService.ChangePassword(userId, dto.CurrentPassword, dto.NewPassword);
            if (!result)
                return BadRequest("Current password is incorrect");

            return Ok("Password changed successfully");
        }
    }
}