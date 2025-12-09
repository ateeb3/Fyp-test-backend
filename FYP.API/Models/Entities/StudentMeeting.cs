using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FYP.API.Models.Entities
{
    public class StudentMeeting
    {
        [Key]
        public Guid StudentMeetingId { get; set; }

        [Required]
        public Guid MeetingId { get; set; }

        // 🔥 FIX 2: Add Navigation Property
        [ForeignKey(nameof(MeetingId))]
        public Meeting Meeting { get; set; }

        [Required]
        public Guid StudentId { get; set; }
        [ForeignKey(nameof(StudentId))]
        public Student Student { get; set; }

        public string JoinStatus { get; set; } // e.g., "Joined", "Late"
        public DateTime JoinTime { get; set; } = DateTime.UtcNow;
    }
}