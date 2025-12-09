using FYP.API.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static FYP.API.Models.Enums.Semester;

namespace FYP.API.Models.Entities
{
    public class Enrollment
    {
        [Key]
        public Guid EnrollmentId { get; set; }
        [Required]
        public Guid CourseOfferingId { get; set; }
        [ForeignKey(nameof(CourseOfferingId))]
        public CourseOffering CourseOffering { get; set; }
        [Required]
        public Semesters Semester { get; set; }
        [Required]
        public Guid StudentId { get; set; }
        [ForeignKey(nameof(StudentId))]
        public Student Student { get; set; }


    }
}
