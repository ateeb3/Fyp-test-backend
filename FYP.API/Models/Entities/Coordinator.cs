using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static FYP.API.Models.Enums.ProvinceEnum;
using static FYP.API.Models.Enums.QualificationEnum;

namespace FYP.API.Models.Entities
{
    public class Coordinator
    {
        [Key]
        public Guid CoordinatorId { get; set; }
        [Required]
        [StringLength(20, ErrorMessage = "Name should contain less than 20 characters!")]
        public string FirstName { get; set; }
        [Required]
        [StringLength(20, ErrorMessage = "Name should contain less than 20 characters!")]
        public string LastName { get; set; }
        [Required]
        [RegularExpression(@"^\d{5}-\d{7}-\d{1}$", ErrorMessage = "Invalid CNIC format. Use XXXXX-XXXXXXX-X")]
        public string Cnic { get; set; }
        [Required]
        [StringLength(20, ErrorMessage = "Name should contain less than 20 characters!")]
        public string FatherName { get; set; }
        [Required]
        [RegularExpression(@"^\d{5}-\d{7}-\d{1}$", ErrorMessage = "Invalid CNIC format. Use XXXXX-XXXXXXX-X")]
        public string FatherCnic { get; set; }
        [Required]
        public DateTime DateOfBirth { get; set; }
        [Required(ErrorMessage = "Please Select a valid qualification!")]
        [Range(1, int.MaxValue, ErrorMessage = "Please Select a valid qualification!")]
        public Qualifications? Qualification { get; set; }
        [Required(ErrorMessage = "Please Select a valid province!")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid province!")]
        public Provinces? Province { get; set; }
        [Required]
        public string City { get; set; }
        [Required]
        [RegularExpression(@"^\d{4}-\d{7}$", ErrorMessage = "Invalid Phone Number format. Use XXXX-XXXXXXX")]
        public string PersonalNumber { get; set; }
        [Required]
        [RegularExpression(@"^\d{4}-\d{7}", ErrorMessage = "Invalid Phone Number format. Use XXXX-XXXXXXX")]
        public string FatherNumber { get; set; }
        [Required]
        [RegularExpression(@"^\d{4}-\d{7}", ErrorMessage = "Invalid Phone Number format. Use XXXX-XXXXXXX")]
        public string EmergencyNumber { get; set; }
        [Required]
        public string UniversityName { get; set; }
        
        [Required(ErrorMessage = "Department is Required!")]
        public Guid DepartmentId { get; set; }
        [ForeignKey(nameof(DepartmentId))]
        public Department Department { get; set; }
        [Required(ErrorMessage = "UserName not Associated!")]
        public Guid UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public User User { get; set; }

    }
}
