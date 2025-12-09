using System;
using System.ComponentModel.DataAnnotations;
using static FYP.API.Models.Enums.RoleEnum;

namespace FYP.API.Models.Entities
{
    public class User
    {
        [Key]
        public Guid UserId { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Username should not exceed 20 characters.")]
        public string UserName { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public Roles Role { get; set; } // Admin, Teacher, Student, etc.

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true; // For soft delete or account disabling
    }
}
