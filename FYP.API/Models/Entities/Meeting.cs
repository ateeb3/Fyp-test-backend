namespace FYP.API.Models.Entities
{
    public class Meeting
    {
        public Guid MeetingId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public Guid TeacherId { get; set; }
        public Teacher Teacher { get; set; }

        public string Class { get; set; }
        public string Section { get; set; }

        public string MeetingLink { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }

        // Navigation property for the students who are associated with this meeting
        public ICollection<StudentMeeting> StudentMeetings { get; set; }
    }
}

