using FYP.API.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FYP.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class StudentController(FYPDbContext _db) : ControllerBase
    {
        [Authorize(Roles = "Student")]
        [HttpGet("courses")]
        public async Task<ActionResult> GetStudentCourses()
        {
            
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (userIdClaim == null)
                return Unauthorized();

            var userId = Guid.Parse(userIdClaim);

            
            var student = await _db.Students.FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null)
                return NotFound("Student not found.");

            var courses = await _db.Enrollments
                .Where(e => e.StudentId == student.StudentId)
                .Include(e => e.CourseOffering)
                    .ThenInclude(co => co.Course)
                .Select(e => new
                {
                    e.CourseOffering.Course.CourseTitle,
                    e.CourseOffering.Course.CreditHours
                })
                .Distinct()
                .ToListAsync();

            return Ok(courses);
        }


        [Authorize(Roles = "Student")]
        [HttpGet("teachers")]
        public async Task<ActionResult> GetCourseTeachers()
        {
           
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized();

            var userId = Guid.Parse(userIdClaim);

            
            var student = await _db.Students.FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null)
                return NotFound("Student not found.");

            
            var teachers = await _db.Enrollments
                .Where(e => e.StudentId == student.StudentId)
                .Include(e => e.CourseOffering)
                    .ThenInclude(co => co.Teacher)
                .Select(e => new
                {
                    e.CourseOffering.Teacher.FirstName,
                    e.CourseOffering.Teacher.LastName,
                    e.CourseOffering.Teacher.Email
                })
                .Distinct()
                .ToListAsync();

            return Ok(teachers);
        }

    }
}
