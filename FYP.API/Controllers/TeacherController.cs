using FYP.API.Data;
using FYP.API.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FYP.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class TeacherController(FYPDbContext _db) : ControllerBase
    {
        [Authorize(Roles ="Teacher")]
        [HttpGet("ViewCourses")]
        public async Task<IActionResult> ViewCourses()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdStr, out var userId))
                return Unauthorized();
            var teacher = await  _db.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);
            if (teacher is null)
                return NotFound("No teacher Found!");
            var courses = await _db.CourseOfferings
                .Where(co => co.TeacherId == teacher.TeacherId)
                .Include(co => co.Course)
                .Select(co => new
                {
                    // 🔥 MUST MATCH Frontend Expectation
                    CourseOfferingId = co.CourseOfferingId, // This comes from your CourseOffering entity
                    CourseTitle = co.Course.CourseTitle,    // This comes from the related Course entity
                    Semester = co.Semester
                })
                //.Select(co => new TeacherCourseDTO
                //{
                //    CourseId = co.Course.CourseId,
                //    CourseTitle = co.Course.CourseTitle,
                //    CreditHours = (int)co.Course.CreditHours
                //})
                .Distinct()
                .ToListAsync();


            return Ok(courses);
        }

        [Authorize(Roles = "Teacher")]
        [HttpGet("ViewStudents")]
        public async Task<IActionResult> ViewStudents()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if(!Guid.TryParse(userIdStr, out var userId))
                return Unauthorized();

            var teacher = await _db.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);
            if (teacher is null)
                return NotFound("No teacher found!");
            var courseOfferingId = await _db.CourseOfferings
                                            .Where(co => co.TeacherId == teacher.TeacherId)
                                            .Select(co => co.CourseOfferingId)
                                            .ToListAsync();

            var students = await _db.Enrollments.Where(e => courseOfferingId.Contains(e.CourseOfferingId))
                                                .Include(e => e.Student)
                                                .Select(e => new ViewStudentDto
                                                {
                                                    FirstName = e.Student.FirstName,
                                                    LastName = e.Student.LastName,
                                                    Email = e.Student.Email,
                                                    Semester = e.Student.CurrentSemester
                                                })
                                                .ToListAsync();

            return Ok(students);
        }

    }
}
