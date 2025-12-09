using FYP.API.Data;
using FYP.API.Models.DTO;
using FYP.API.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FYP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly FYPDbContext _db;
        private readonly IWebHostEnvironment _environment;

        public TasksController(FYPDbContext db, IWebHostEnvironment environment)
        {
            _db = db;
            _environment = environment;
        }

        // ... [Keep Helper: ValidateFile] ...
        private (bool isValid, string errorMessage) ValidateFile(IFormFile file)
        {
            const int MaxFileSize = 10 * 1024 * 1024;
            string[] AllowedExtensions = { ".pdf", ".docx", ".doc", ".zip", ".png", ".jpg" };

            if (file.Length > MaxFileSize) return (false, "File size exceeds 10MB limit.");
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext)) return (false, "Invalid file type.");
            return (true, "");
        }

        // ... [Keep: AssignTask, EditTask, SubmitTask, DeleteTask, GradeSubmission] ...
        // (Assuming these exist as per previous context. If you need them regenerated, let me know. 
        //  Focusing here on the GET endpoints for Pagination)

        // ---------------------- TEACHER: GET CREATED TASKS (PAGINATED) ----------------------
        [Authorize(Roles = "Teacher")]
        [HttpGet("created-tasks")]
        public async Task<IActionResult> GetCreatedTasks([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = "")
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var teacher = await _db.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);
            if (teacher == null) return Unauthorized();

            var query = _db.Tasks
                .Where(t => t.TeacherId == teacher.TeacherId);

            // Optional: Server-side search
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(t => t.Title.Contains(search));
            }

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var tasks = await query
                .Include(t => t.CourseOffering).ThenInclude(co => co.Course)
                .Include(t => t.Submissions).ThenInclude(s => s.Student)
                .OrderByDescending(t => t.DueDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new
                {
                    t.TaskId,
                    t.Title,
                    t.Description,
                    t.DueDate,
                    t.TotalMarks,
                    t.AllowLateSubmissions,
                    CourseName = t.CourseOffering.Course.CourseTitle,
                    t.AttachmentUrl,
                    // Stats calculated on the page data
                    SubmissionCount = t.Submissions.Count,
                    GradedCount = t.Submissions.Count(s => s.Grade != null),
                    Submissions = t.Submissions.Select(s => new
                    {
                        s.SubmissionId,
                        StudentName = s.Student.FirstName + " " + s.Student.LastName,
                        s.SubmittedAt,
                        s.IsLate,
                        s.SubmissionUrl,
                        s.Comments,
                        s.Grade,
                        s.Feedback
                    }).ToList()
                })
                .ToListAsync();

            // Return standardized paginated response
            return Ok(new
            {
                TotalCount = totalCount,
                TotalPages = totalPages,
                CurrentPage = page,
                PageSize = pageSize,
                Data = tasks
            });
        }

        // ---------------------- STUDENT: GET MY TASKS (PAGINATED & FILTERED) ----------------------
        [Authorize(Roles = "Student")]
        [HttpGet("my-tasks")]
        public async Task<IActionResult> GetMyTasks([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? status = null)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdStr == null) return Unauthorized("No User ID found in token.");
            var userId = Guid.Parse(userIdStr);
            var student = await _db.Students.FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null) return Unauthorized("Student profile not found.");

            var enrolledCourseIds = await _db.Enrollments
                .Where(e => e.StudentId == student.StudentId)
                .Select(e => e.CourseOfferingId)
                .ToListAsync();

            if (!enrolledCourseIds.Any()) return Ok(new { TotalCount = 0, Data = new List<object>() });

            var query = _db.Tasks
                .Where(t => enrolledCourseIds.Contains(t.CourseOfferingId));

            // 🔥 Server-Side Filtering
            if (status == "pending")
            {
                // Task has NO submissions by this student
                query = query.Where(t => !t.Submissions.Any(s => s.StudentId == student.StudentId));
            }
            else if (status == "submitted")
            {
                // Task HAS submissions by this student
                query = query.Where(t => t.Submissions.Any(s => s.StudentId == student.StudentId));
            }

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var tasks = await query
                .Include(t => t.CourseOffering).ThenInclude(co => co.Course)
                .OrderByDescending(t => t.DueDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new
                {
                    t.TaskId,
                    t.Title,
                    t.Description,
                    t.DueDate,
                    t.TotalMarks,
                    t.AllowLateSubmissions,
                    t.CourseOfferingId,
                    CourseName = t.CourseOffering.Course.CourseTitle,
                    t.AttachmentUrl,
                    MySubmission = t.Submissions.Where(s => s.StudentId == student.StudentId)
                                    .Select(s => new { s.SubmittedAt, s.SubmissionUrl, s.Grade, s.Feedback, s.Comments, s.IsLate })
                                    .FirstOrDefault()
                })
                .ToListAsync();

            return Ok(new
            {
                TotalCount = totalCount,
                TotalPages = totalPages,
                CurrentPage = page,
                PageSize = pageSize,
                Data = tasks
            });
        }
    }
}