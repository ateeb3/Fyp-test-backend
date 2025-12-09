using FYP.API.Models.Entities;
using static FYP.API.Models.Enums.Semester;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace FYP.API.Models.DTO
{
    public class CourseOfferingDto
    {
        [Required]
        public Semesters Semester { get; set; }
        [Required]       
        public Guid CourseId { get; set; }
        [Required]
        public Guid TeacherId { get; set; }
    }
}
