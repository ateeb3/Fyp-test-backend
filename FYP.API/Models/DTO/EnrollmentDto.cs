using FYP.API.Models.Entities;
using static FYP.API.Models.Enums.Semester;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace FYP.API.Models.DTO
{
    public class EnrollmentDto
    {
        [Required]
        public Guid CourseOfferingId { get; set; }
        [Required]
        public Semesters Semester { get; set; }
        
        public Guid? StudentId { get; set; }
    }
}
