using static FYP.API.Models.Enums.Semester;

namespace FYP.API.Models.DTO
{
    public class PromoteStudentsDto
    {
        public Semesters CurrentSemester { get; set; }
        public Semesters PromotionSemester { get; set; }
    }
}
