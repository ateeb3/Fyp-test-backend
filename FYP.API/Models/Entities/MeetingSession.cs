using System.ComponentModel.DataAnnotations;

namespace FYP.API.Models.Entities
{
    public class MeetingSession
    {
        [Key]
        public string SessionId { get; set; } // We use the random string as Key
        public bool IsActive { get; set; } = true;
        public DateTime StartTime { get; set; } = DateTime.UtcNow;
        public DateTime? EndTime { get; set; }

        public Guid TeacherId { get; set; } // Optional: To verify who can end it
    }
}