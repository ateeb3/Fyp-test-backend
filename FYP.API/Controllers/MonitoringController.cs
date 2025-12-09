using FYP.API.Data;
using FYP.API.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FYP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MonitoringController : ControllerBase
    {
        private readonly FYPDbContext _db;

        public MonitoringController(FYPDbContext db)
        {
            _db = db;
        }

        // DTO to receive data from React
        public class AttentionDto
        {
            public double Score { get; set; }
            public bool IsAttentive { get; set; }
            public string? SessionId { get; set; }
        }

        // ---------------------------------------------------------
        // STUDENT: Record Attention Data
        // ---------------------------------------------------------
        [Authorize(Roles = "Student")]
        [HttpPost("record-attention")]
        public async Task<IActionResult> RecordAttention([FromBody] AttentionDto dto)
        {
            // 1. Identify the Student from the Token
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdStr == null) return Unauthorized();
            var userId = Guid.Parse(userIdStr);

            var student = await _db.Students.FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null) return Unauthorized("Student profile not found.");

            // 2. Create the Database Record
            var record = new MeetingAttentionRecord
            {
                RecordId = Guid.NewGuid(),
                StudentId = student.StudentId,
                SessionId = dto.SessionId,
                AttentionScore = dto.Score,
                IsAttentive = dto.IsAttentive,
                Timestamp = DateTime.UtcNow
            };

            // 3. Save to Database
            await _db.AttentionRecords.AddAsync(record);
            await _db.SaveChangesAsync();

            return Ok("Recorded");
        }

        // ---------------------------------------------------------
        // TEACHER: View Session Report
        // ---------------------------------------------------------
        [Authorize(Roles = "Teacher")]
        [HttpGet("report/{sessionId}")]
        public async Task<IActionResult> GetSessionReport(string sessionId)
        {
            var records = await _db.AttentionRecords
                .Where(r => r.SessionId == sessionId)
                .Include(r => r.Student)
                .OrderBy(r => r.Timestamp)
                .Select(r => new
                {
                    StudentName = r.Student.FirstName + " " + r.Student.LastName,
                    r.AttentionScore,
                    r.IsAttentive,
                    r.Timestamp
                })
                .ToListAsync();

            if (!records.Any()) return Ok(new List<object>());

            return Ok(records);
        }

        // ---------------------- TEACHER: SESSION SUMMARY (ALL STUDENTS) ----------------------
        [Authorize(Roles = "Teacher")]
        [HttpGet("session-summary/{sessionId}")]
        public async Task<IActionResult> GetSessionSummary(string sessionId)
        {
            var summary = await _db.AttentionRecords
                .Where(r => r.SessionId == sessionId)
                .Include(r => r.Student)
                .GroupBy(r => r.StudentId)
                .Select(g => new
                {
                    StudentId = g.Key,
                    StudentName = g.First().Student.FirstName + " " + g.First().Student.LastName,
                    AverageScore = Math.Round(g.Average(r => r.AttentionScore) * 100, 1), // Convert to %
                    AttentiveCount = g.Count(r => r.IsAttentive),
                    TotalCount = g.Count()
                })
                .ToListAsync();

            // Calculate percentage based on counts
            var result = summary.Select(s => new {
                s.StudentId,
                s.StudentName,
                s.AverageScore,
                FocusPercentage = s.TotalCount == 0 ? 0 : Math.Round((double)s.AttentiveCount / s.TotalCount * 100, 1)
            });

            return Ok(result);
        }

        // ---------------------- STUDENT: MY SESSION SUMMARY ----------------------
        [Authorize(Roles = "Student")]
        [HttpGet("my-summary/{sessionId}")]
        public async Task<IActionResult> GetMySessionSummary(string sessionId)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdStr == null) return Unauthorized();
            var userId = Guid.Parse(userIdStr);

            var student = await _db.Students.FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null) return Unauthorized();

            var records = await _db.AttentionRecords
                .Where(r => r.SessionId == sessionId && r.StudentId == student.StudentId)
                .OrderBy(r => r.Timestamp)
                .ToListAsync();

            if (!records.Any()) return Ok(null); // No data yet

            var avgScore = records.Average(r => r.AttentionScore);
            var attentiveCount = records.Count(r => r.IsAttentive);
            var totalCount = records.Count();

            var summary = new
            {
                StudentName = student.FirstName + " " + student.LastName,
                AverageScore = Math.Round(avgScore * 100, 1),
                FocusPercentage = totalCount == 0 ? 0 : Math.Round((double)attentiveCount / totalCount * 100, 1),
                // Return simple timeline data for a potential graph
                Timeline = records.Select(r => new {
                    Time = r.Timestamp.ToString("HH:mm:ss"),
                    Score = Math.Round(r.AttentionScore * 100, 0)
                })
            };

            return Ok(summary);
        }
    }
}