using FYP.API.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static FYP.API.Models.Enums.Semester;

namespace FYP.API.Models.Entities
{
    public class CourseOffering
    {
        [Key]
        public Guid CourseOfferingId { get; set; }
        [Required]
        public Semesters Semester { get; set; }
        [Required]
        [ForeignKey(nameof(CourseId))]
        public Guid CourseId { get; set; }
        public Course Course { get; set; }
        [Required]
        
        public Guid TeacherId { get; set; }
        [ForeignKey(nameof(TeacherId))]
        public Teacher Teacher { get; set; }

    }
}
