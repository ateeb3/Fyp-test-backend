namespace FYP.API.Models.Entities
{
    public class StudentTask
    {
        public Guid StudentTaskId { get; set; }

        public Guid TaskId { get; set; }
        public Guid StudentId { get; set; }

        public string? SubmissionUrl { get; set; }   // Uploaded file or link
        public DateTime? SubmittedDate { get; set; }

        public int? Marks { get; set; }
        public string? Feedback { get; set; }

        public TaskEntity Task { get; set; }
        public Student Student { get; set; }
    }

}
