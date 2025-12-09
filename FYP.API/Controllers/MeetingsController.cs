using FYP.API.Data;
using FYP.API.Models.Entities;
using FYP.API.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FYP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MeetingsController : ControllerBase
    {
        private readonly FYPDbContext _db;

        public MeetingsController(FYPDbContext db)
        {
            _db = db;
        }

        [Authorize(Roles = "Teacher")]
        [HttpPost("create")]
        public async Task<IActionResult> CreateMeeting([FromBody] CreateMeetingDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var teacher = await _db.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);

            if (teacher == null) return BadRequest("Teacher profile not found.");

            var meeting = new Meeting
            {
                MeetingId = Guid.NewGuid(),
                Title = request.Title,
                Description = !string.IsNullOrEmpty(request.Topic) ? request.Topic : request.Description,
                TeacherId = teacher.TeacherId,
                Class = request.Class,
                Section = request.Section,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                MeetingLink = $"meeting-{Guid.NewGuid().ToString().Substring(0, 8)}"
            };

            await _db.Meetings.AddAsync(meeting);
            await _db.SaveChangesAsync();

            return Ok(new { meeting.MeetingId, meeting.MeetingLink });
        }

        [Authorize(Roles = "Teacher")]
        [HttpPost("end/{meetingLink}")]
        public async Task<IActionResult> EndMeeting(string meetingLink)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var meeting = await _db.Meetings.FirstOrDefaultAsync(m => m.MeetingLink == meetingLink);
            if (meeting == null) return NotFound("Meeting not found");

            var teacher = await _db.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);

            if (teacher == null || meeting.TeacherId != teacher.TeacherId)
            {
                return Unauthorized("You are not the host of this meeting.");
            }

            // 🔥 Logic: Set EndTime to NOW. This marks it as inactive.
            meeting.EndTime = DateTime.UtcNow;

            _db.Meetings.Update(meeting);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Meeting ended successfully" });
        }

        [Authorize(Roles = "Student")]
        [HttpPost("join/{meetingLink}")]
        public async Task<IActionResult> JoinMeeting(string meetingLink)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var student = await _db.Students.FirstOrDefaultAsync(s => s.UserId == userId);

            var meeting = await _db.Meetings.FirstOrDefaultAsync(m => m.MeetingLink == meetingLink);
            if (meeting == null) return NotFound("Meeting not found.");

            if (meeting.EndTime <= DateTime.UtcNow)
            {
                return BadRequest("This class has ended.");
            }

            var existing = await _db.StudentMeetings.FirstOrDefaultAsync(sm => sm.MeetingId == meeting.MeetingId && sm.StudentId == student.StudentId);
            if (existing == null)
            {
                _db.StudentMeetings.Add(new StudentMeeting
                {
                    StudentMeetingId = Guid.NewGuid(),
                    MeetingId = meeting.MeetingId,
                    StudentId = student.StudentId,
                    JoinStatus = "Joined",
                    JoinTime = DateTime.UtcNow
                });
            }
            else
            {
                existing.JoinStatus = "Joined";
                existing.JoinTime = DateTime.UtcNow;
            }

            await _db.SaveChangesAsync();
            return Ok();
        }

        [Authorize(Roles = "Student")]
        [HttpGet("active-meetings")]
        public async Task<IActionResult> GetActiveMeetings()
        {
            var now = DateTime.UtcNow;
            var meetings = await _db.Meetings
                .Where(m => m.EndTime > now)
                .Select(m => new
                {
                    CourseTitle = m.Class,
                    Link = m.MeetingLink,
                    StartTime = m.StartTime,
                    IsLive = m.StartTime <= now
                })
                .ToListAsync();

            return Ok(meetings);
        }

        [Authorize(Roles = "Teacher")]
        [HttpGet("upcoming")]
        public async Task<IActionResult> GetUpcomingMeetings()
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var teacher = await _db.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);
            if (teacher == null) return BadRequest("Teacher profile not found");

            var meetings = await _db.Meetings
                .Where(m => m.TeacherId == teacher.TeacherId && m.EndTime > DateTime.UtcNow)
                .Select(m => new {
                    m.MeetingLink,
                    CourseTitle = m.Class,
                    m.StartTime,
                    IsLive = m.StartTime <= DateTime.UtcNow
                })
                .ToListAsync();

            return Ok(meetings);
        }

        [Authorize(Roles = "Teacher")]
        [HttpDelete("cancel/{meetingLink}")]
        public async Task<IActionResult> CancelMeeting(string meetingLink)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var teacher = await _db.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);

            var meeting = await _db.Meetings.FirstOrDefaultAsync(m => m.MeetingLink == meetingLink);
            if (meeting == null) return NotFound("Meeting not found");

            if (teacher == null || meeting.TeacherId != teacher.TeacherId)
            {
                return Unauthorized("You cannot cancel this meeting.");
            }

            _db.Meetings.Remove(meeting);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Meeting cancelled successfully" });
        }

        [Authorize]
        [HttpGet("info/{meetingLink}")]
        public async Task<IActionResult> GetMeetingInfo(string meetingLink)
        {
            var meeting = await _db.Meetings
                .Include(m => m.Teacher)
                .FirstOrDefaultAsync(m => m.MeetingLink == meetingLink);

            if (meeting == null) return NotFound("Meeting not found");

            return Ok(new
            {
                Topic = meeting.Description,
                Course = meeting.Class,
                InstructorName = $"{meeting.Teacher.FirstName} {meeting.Teacher.LastName}",
                StartTime = meeting.StartTime
            });
        }

        // 🔥 NEW ENDPOINT: Poll Status
        // This is called by the student every 5 seconds
        [HttpGet("status/{meetingLink}")]
        public async Task<IActionResult> CheckStatus(string meetingLink)
        {
            var meeting = await _db.Meetings.FirstOrDefaultAsync(m => m.MeetingLink == meetingLink);

            // If not found, or EndTime is in the past -> Inactive
            if (meeting == null) return Ok(new { isActive = false });

            bool isActive = meeting.EndTime > DateTime.UtcNow;

            return Ok(new { isActive });
        }

        // 🔥 NEW: Teacher History (All meetings created by this teacher)
        // ---------------------------------------------------------
        [Authorize(Roles = "Teacher")]
        [HttpGet("history")]
        public async Task<IActionResult> GetMeetingHistory()
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var teacher = await _db.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);
            if (teacher == null) return Unauthorized();

            var meetings = await _db.Meetings
                .Where(m => m.TeacherId == teacher.TeacherId)
                .OrderByDescending(m => m.StartTime)
                .Select(m => new
                {
                    m.MeetingLink,
                    Title = m.Title,
                    Course = m.Class,
                    Date = m.StartTime,
                    Duration = m.EndTime.HasValue
                        ? (int)(m.EndTime.Value - m.StartTime).TotalMinutes
                        : 0,
                    IsActive = m.EndTime > DateTime.UtcNow
                })
                .ToListAsync();

            return Ok(meetings);
        }

        // ---------------------------------------------------------
        // 🔥 NEW: Student History (All meetings attended by this student)
        // ---------------------------------------------------------
        [Authorize(Roles = "Student")]
        [HttpGet("my-history")]
        public async Task<IActionResult> GetMyMeetingHistory()
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var student = await _db.Students.FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null) return Unauthorized();

            // Find meetings where the student has an entry in StudentMeetings
            var meetings = await _db.StudentMeetings
                .Include(sm => sm.Meeting)
                .Where(sm => sm.StudentId == student.StudentId)
                .OrderByDescending(sm => sm.JoinTime)
                .Select(sm => new
                {
                    MeetingLink = sm.Meeting.MeetingLink,
                    Title = sm.Meeting.Title,
                    Course = sm.Meeting.Class,
                    Date = sm.Meeting.StartTime,
                    Instructor = sm.Meeting.Description // or fetch teacher name via join if needed
                })
                .ToListAsync();

            return Ok(meetings);
        }
    }
}