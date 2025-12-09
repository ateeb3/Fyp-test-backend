using Microsoft.AspNetCore.Http;

namespace FYP.API.Models.DTO
{
    public class TaskDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public Guid CourseOfferingId { get; set; }
        public int TotalMarks { get; set; }
        public bool AllowLateSubmissions { get; set; } // 🔥 New Field
        public IFormFile? File { get; set; }
    }
}