namespace FYP.API.Models.DTO
{
    public class TaskSubmissionDto
    {
        public Guid TaskId { get; set; }
        public string? Comments { get; set; }

        // 🔥 This receives the student's file
        public IFormFile? File { get; set; }
    }
}