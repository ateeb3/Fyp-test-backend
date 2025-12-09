using static FYP.API.Models.Enums.Semester;

namespace FYP.API.Models.DTO
{
    public class UpdateEnrollmentDto
    {
        public Guid CourseOfferingId { get; set; }
        public Semesters Semester { get; set; }

    }
}
