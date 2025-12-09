using static FYP.API.Models.Enums.RoleEnum;
using System.ComponentModel.DataAnnotations;

namespace FYP.API.Models.DTO
{
    public class UserDto
    {
        [Required]
        [StringLength(50, ErrorMessage = "Username should not exceed 20 characters.")]
        public string UserName { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public bool IsActive { get; set; } = true; // For soft delete or account disabling
    }
}
