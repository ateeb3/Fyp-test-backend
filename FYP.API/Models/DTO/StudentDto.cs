using FYP.API.Models.Entities;
using static FYP.API.Models.Enums.ProvinceEnum;
using static FYP.API.Models.Enums.QualificationEnum;
using static FYP.API.Models.Enums.Semester;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace FYP.API.Models.DTO
{
    public class StudentDto
    {
        [Required]
        [StringLength(50, ErrorMessage = "First name should not exceed 50 characters.")]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Last name should not exceed 50 characters.")]
        public string LastName { get; set; }

        [Required]
        [RegularExpression(@"^\d{5}-\d{7}-\d{1}$", ErrorMessage = "Invalid CNIC format. Use XXXXX-XXXXXXX-X")]
        public string Cnic { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public string EnrollmentNumber { get; set; }

        [Required]
        public Semesters CurrentSemester { get; set; }
        [Required]
        public string Section { get; set; }

        [Required]
        public int Batch { get; set; } 

        [Required(ErrorMessage = "Please select a valid qualification.")]
        public Qualifications Qualification { get; set; }

        [Required]
        public DateTime EnrollmentDate { get; set; }

        [Required]
        public string PersonalNumber { get; set; }

        [Required]
        public string GuardianNumber { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(200, ErrorMessage = "Address should not exceed 200 characters.")]
        public string Address { get; set; }

        [Required]
        public string City { get; set; }

        [Required(ErrorMessage = "Please select a valid province.")]
        public Provinces Province { get; set; }

        [Required]
        public Guid DepartmentId { get; set; }

        [Required]
        public Guid UserId { get; set; }

    }
}
