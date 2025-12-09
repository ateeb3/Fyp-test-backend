using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FYP.API.Models.Entities
{
    public class TaskSubmission
    {
        [Key]
        public Guid SubmissionId { get; set; }

        [Required]
        public Guid TaskId { get; set; }
        [ForeignKey(nameof(TaskId))]
        public TaskEntity Task { get; set; }

        [Required]
        public Guid StudentId { get; set; }
        [ForeignKey(nameof(StudentId))]
        public Student Student { get; set; }

        public string? SubmissionUrl { get; set; }
        public string? Comments { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

        // 🔥 NEW: Track if submission was late
        public bool IsLate { get; set; } = false;

        public double? Grade { get; set; }
        public string? Feedback { get; set; }
    }
}