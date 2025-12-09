using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FYP.API.Models.Entities
{
    public class TaskEntity
    {
        [Key]
        public Guid TaskId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        public string Description { get; set; }

        public string? AttachmentUrl { get; set; }

        [Required]
        public int TotalMarks { get; set; } = 100;

        // 🔥 NEW: Toggle for strict/soft deadline
        public bool AllowLateSubmissions { get; set; } = false;

        [Required]
        public DateTime AssignedDate { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime DueDate { get; set; }

        [Required]
        public Guid CourseOfferingId { get; set; }
        [ForeignKey(nameof(CourseOfferingId))]
        public CourseOffering CourseOffering { get; set; }

        [Required]
        public Guid TeacherId { get; set; }
        [ForeignKey(nameof(TeacherId))]
        public Teacher Teacher { get; set; }

        public ICollection<TaskSubmission> Submissions { get; set; } = new List<TaskSubmission>();
    }
}