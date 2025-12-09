namespace FYP.API.Models.DTOs
{
    public class CreateMeetingDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Class { get; set; }
        public string Section { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Topic { get; set; }
    }
}