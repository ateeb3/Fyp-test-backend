using static FYP.API.Models.Enums.Semester;

namespace FYP.API.Models.DTO
{
    public class ViewStudentDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public Semesters Semester { get; set; }
    }
}
