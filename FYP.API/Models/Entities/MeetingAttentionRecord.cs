using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FYP.API.Models.Entities
{
    public class MeetingAttentionRecord
    {
        [Key]
        public Guid RecordId { get; set; }

        public Guid StudentId { get; set; }
        [ForeignKey(nameof(StudentId))]
        public Student Student { get; set; }

        // You might want to link this to a specific Meeting/Session ID later
        public string? SessionId { get; set; }

        public double AttentionScore { get; set; } // The score (0.0 to 1.0 or percentage)
        public bool IsAttentive { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}