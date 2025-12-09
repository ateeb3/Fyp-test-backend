using static FYP.API.Models.Enums.Credit;
using System.ComponentModel.DataAnnotations;

namespace FYP.API.Models.DTO
{
    public class CourseDto
    {
        [Required]
        public string CourseTitle { get; set; }
        [Required]
        public Credits CreditHours { get; set; }
        [Required]

        public Guid DepartmentId { get; set; }
    }
}
