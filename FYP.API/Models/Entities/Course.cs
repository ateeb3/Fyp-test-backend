using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static FYP.API.Models.Enums.Credit;

namespace FYP.API.Models.Entities
{
    public class Course
    {
        [Key]
        public Guid CourseId { get; set; }
        [Required]
        public string CourseTitle { get; set; }
        [Required]
        public Credits CreditHours { get; set; }
        [Required]
        
        public Guid DepartmentId { get; set; }
        [ForeignKey(nameof(DepartmentId))]
        public Department Department { get; set; }
        public ICollection<CourseOffering> CourseOfferings = new List<CourseOffering>();



    }
}
