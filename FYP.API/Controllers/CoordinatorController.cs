using FYP.API.Data;
using FYP.API.Models.DTO;
using FYP.API.Models.Entities;
using FYP.API.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using static FYP.API.Models.Enums.Credit;
using static FYP.API.Models.Enums.ProvinceEnum;
using static FYP.API.Models.Enums.QualificationEnum;
using static FYP.API.Models.Enums.RoleEnum;
using static FYP.API.Models.Enums.Semester;

namespace FYP.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CoordinatorController(FYPDbContext _db) : ControllerBase
    {
        //<------------------------------------------TEACHER-------------------------------------------------->

        [Authorize(Roles = "Coordinator")]
        [HttpGet("ViewTeachers")]
        public async Task<IActionResult> GetAllTeachers()
        {
            var teacher = await _db.Teachers.ToListAsync();
            if (teacher is null)
                return NotFound("No teacher found!");
            return Ok(teacher); 
        }


        [Authorize(Roles = "Coordinator")]
        [HttpGet("ViewTeacher/{id}")]
        public async Task<IActionResult> GetTeacherById(Guid id)
        {
            var teacher = await _db.Teachers.FirstOrDefaultAsync(t => t.TeacherId == id);
            if (teacher is null)
                return NotFound("No teacher found!");
            return Ok(teacher);
        }

        [Authorize(Roles = "Coordinator")]
        [HttpPost("AddTeacher")]
        public async Task<IActionResult> AddTeacher([FromBody] TeacherDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            Teacher teacher = new()
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Cnic = dto.Cnic,
                Email = dto.Email,
                DateOfBirth = dto.DateOfBirth,
                Qualification = (Qualifications)dto.Qualification,
                Province = (Provinces)dto.Province,
                City = dto.City,
                PersonalNumber = dto.PersonalNumber,
                Address = dto.Address,
                EmergencyNumber = dto.EmergencyNumber,
                DepartmentId = dto.DepartmentId,
                UserId = dto.UserId
            };
            await _db.Teachers.AddAsync(teacher);
            await _db.SaveChangesAsync();
            return Ok(new ApiResponse<string>(true, "Teacher created successfully!"));

        }

        [Authorize(Roles = "Coordinator")]
        [HttpPut("EditTeacher/{id}")]
        public async Task<IActionResult> EditTeacher(Guid id, [FromBody] TeacherDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var teacher = await _db.Teachers.FirstOrDefaultAsync(t => t.TeacherId == id);
            if (teacher is null)
                return NotFound("No teacher found!");

            teacher.FirstName = dto.FirstName;
            teacher.LastName = dto.LastName;
            teacher.Cnic = dto.Cnic;
            teacher.Email = dto.Email;
            teacher.DateOfBirth = dto.DateOfBirth;
            teacher.Qualification = (Qualifications)dto.Qualification;
            teacher.Province = (Provinces)dto.Province;
            teacher.City = dto.City;
            teacher.PersonalNumber = dto.PersonalNumber;
            teacher.Address = dto.Address;
            teacher.EmergencyNumber = dto.EmergencyNumber;
            teacher.DepartmentId = dto.DepartmentId;
            teacher.UserId = dto.UserId;
            await _db.SaveChangesAsync();
            return Ok("Teacher Edited Successfully!");

        }
        [Authorize(Roles = "Coordinator")]
        [HttpDelete("DeleteTeacher/{id}")]
        public async Task<IActionResult> DeleteTeacher(Guid id)
        {
            var teacher = await _db.Teachers.FirstOrDefaultAsync(t => t.TeacherId == id);
            if (teacher is null)
                return NotFound("No teacher found!");
            _db.Teachers.Remove(teacher);
            await _db.SaveChangesAsync();
            return Ok("Teacher Deleted Successfully!");
        }

        [Authorize(Roles = "Coordinator")]
        [HttpGet("GetTeacherDropdowns")]
        public async Task<IActionResult> GetTeacherDropdowns()
        {
            var departments = await _db.Departments.ToListAsync();
            var users = await _db.Users.Where(u => u.Role == Roles.Teacher).Select(u => new TeacherUserDto { UserId = u.UserId, UserName = u.UserName }).ToListAsync();
            var qualification = Enum.GetValues(typeof(Qualifications)).Cast<Qualifications>().Where(q => q != Qualifications.None);
            var province = Enum.GetValues(typeof(Provinces)).Cast<Provinces>().Where(p => p != Provinces.None);
            return Ok(new
            {
                departments,
                qualification,
                province,
                users
            });
        }

        //<------------------------------------------STUDENT-------------------------------------------------->

        [Authorize(Roles = "Coordinator")]
        [HttpGet("GetStudentDropdowns")]
        public async Task<IActionResult> GetStudentDropdowns()
        {
            var departments = await _db.Departments.ToListAsync();
            var users = await _db.Users.Where(u => u.Role == Roles.Student).Select(u => new StudentUserDTO  { UserId = u.UserId, UserName = u.UserName }).ToListAsync();
            var qualification = Enum.GetValues(typeof(Qualifications)).Cast<Qualifications>().Where(q => q != Qualifications.None);
            var province = Enum.GetValues(typeof(Provinces)).Cast<Provinces>().Where(p => p != Provinces.None);
            return Ok(new
            {
                departments,
                qualification,
                province,
                users
            });
        }


        [Authorize(Roles = "Coordinator")]
        [HttpGet("ViewStudents")]
        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _db.Students.ToListAsync();
            if (students is null)
                return NotFound("No teacher found!");
            return Ok(students);
        }

        [Authorize(Roles = "Coordinator")]
        [HttpGet("ViewStudent/{id}")]
        public async Task<IActionResult> GetStudentById(Guid id)
        {
            var student = await _db.Students.FirstOrDefaultAsync(s => s.StudentId == id);
            if (student is null)
                return NotFound("No student found!");
            return Ok(student);
        }


        [Authorize(Roles = "Coordinator")]
        [HttpPost("AddStudent")]
        public async Task<IActionResult> AddStudent([FromBody] StudentDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            Student student = new()
            {
                StudentId = Guid.NewGuid(),
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Cnic = dto.Cnic,
                Email = dto.Email,
                DateOfBirth = dto.DateOfBirth,
                Qualification = (Qualifications)dto.Qualification,
                Province = (Provinces)dto.Province,
                City = dto.City,
                PersonalNumber = dto.PersonalNumber,
                Address = dto.Address,
                GuardianNumber = dto.GuardianNumber,
                EnrollmentDate = dto.EnrollmentDate,
                EnrollmentNumber = dto.EnrollmentNumber,
                CurrentSemester = (Semesters)dto.CurrentSemester,
                Section = dto.Section,
                Batch = dto.Batch,
                DepartmentId = dto.DepartmentId,
                UserId = dto.UserId
            };

            await _db.Students.AddAsync(student);

            // Get courses offered for student's current semester
            var courseOfferings = await _db.CourseOfferings
                .Where(co => co.Semester == student.CurrentSemester)
                .ToListAsync();

            var enrollments = courseOfferings.Select(co => new Enrollment
            {
                EnrollmentId = Guid.NewGuid(),
                StudentId = student.StudentId,
                CourseOfferingId = co.CourseOfferingId,
                Semester = student.CurrentSemester
            }).ToList();

            await _db.Enrollments.AddRangeAsync(enrollments);

            await _db.SaveChangesAsync();

            return Ok(new ApiResponse<string>(true, "Student created and enrolled in semester courses successfully!"));
        }

        [Authorize(Roles = "Coordinator")]
        [HttpPut("EditStudent/{id}")]
        public async Task<IActionResult> EditStudent(Guid id, [FromBody] StudentDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var student = await _db.Students.FirstOrDefaultAsync(s => s.StudentId == id);
            if (student is null)
                return NotFound("No student found!");

            bool semesterChanged = student.CurrentSemester != (Semesters)dto.CurrentSemester;

            student.FirstName = dto.FirstName;
            student.LastName = dto.LastName;
            student.Cnic = dto.Cnic;
            student.Email = dto.Email;
            student.DateOfBirth = dto.DateOfBirth;
            student.Qualification = (Qualifications)dto.Qualification;
            student.Province = (Provinces)dto.Province;
            student.City = dto.City;
            student.PersonalNumber = dto.PersonalNumber;
            student.Address = dto.Address;
            student.GuardianNumber = dto.GuardianNumber;
            student.EnrollmentDate = dto.EnrollmentDate;
            student.EnrollmentNumber = dto.EnrollmentNumber;
            student.Section = dto.Section;
            student.Batch = dto.Batch;
            student.DepartmentId = dto.DepartmentId;
            student.UserId = dto.UserId;

            if (semesterChanged)
            {
                student.CurrentSemester = (Semesters)dto.CurrentSemester;

                // Remove old enrollments for this student
                var oldEnrollments = await _db.Enrollments
                    .Where(e => e.StudentId == student.StudentId)
                    .ToListAsync();
                _db.Enrollments.RemoveRange(oldEnrollments);

                // Add new enrollments for new semester courses
                var newCourseOfferings = await _db.CourseOfferings
                    .Where(co => co.Semester == student.CurrentSemester)
                    .ToListAsync();

                var newEnrollments = newCourseOfferings.Select(co => new Enrollment
                {
                    EnrollmentId = Guid.NewGuid(),
                    StudentId = student.StudentId,
                    CourseOfferingId = co.CourseOfferingId,
                    Semester = student.CurrentSemester
                }).ToList();

                await _db.Enrollments.AddRangeAsync(newEnrollments);
            }

            await _db.SaveChangesAsync();
            return Ok("Student edited and enrollments updated successfully!");
        }


        [Authorize(Roles = "Coordinator")]
        [HttpDelete("DeleteStudent/{id}")]
        public async Task<IActionResult> EditStudent(Guid id)
        {
            var student = await _db.Students.FirstOrDefaultAsync(s => s.StudentId == id);
            if (student is null)
                return NotFound("No student found!");

            _db.Students.Remove(student);
            _db.SaveChanges();
            return Ok("Student deleted successfully!");

        }
        [Authorize(Roles = "Coordinator")]
        [HttpGet("ViewCourses")]
        public async Task<IActionResult> GetCourses()
        {
            var course = await _db.Courses.ToListAsync();
            if (course is null)
                return NotFound();
            return Ok(course);
         
        }
        [Authorize(Roles = "Coordinator")]
        [HttpGet("ViewCourse/{id}")]
        public async Task<IActionResult> GetCourseById(Guid id)
        {
            var course = await _db.Courses.FirstOrDefaultAsync(c => c.CourseId == id);
            if (course is null)
                return NotFound();
            return Ok(course);
        }
        
        [Authorize(Roles = "Coordinator")]
        [HttpPost("AddCourse")]
        public async Task<IActionResult> CreateCourse(CourseDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            Course course = new()
            {
                CourseTitle = dto.CourseTitle,
                CreditHours = (Credits)dto.CreditHours,
                DepartmentId = dto.DepartmentId
            };

             _db.Courses.Add(course);
            await _db.SaveChangesAsync();

            return Ok("Course created successfully!");
        }
        [Authorize(Roles = "Coordinator")]
        [HttpPut("EditCourse/{id}")]
        public async Task<IActionResult> EditCourse(Guid id, [FromBody] CourseDto dto)
        {
            var course = await _db.Courses.FirstOrDefaultAsync(c => c.CourseId == id);
            if (course is null)
                return NotFound();
            course.CourseTitle = dto.CourseTitle;
            course.CreditHours = dto.CreditHours;
            course.DepartmentId = dto.DepartmentId;

            await _db.SaveChangesAsync();
            return NoContent();
        }

        [Authorize(Roles = "Coordinator")]
        [HttpDelete("DeleteCourse/{id}")]
        public async Task<IActionResult> DeleteCourse(Guid id)
        {
            var course = await _db.Courses.FirstOrDefaultAsync(c => c.CourseId == id);
            if (course is null)
                return NotFound();
            _db.Courses.Remove(course);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [Authorize(Roles ="Coordinator")]
        [HttpPost("AssignCourseToTeacher")]
        public async Task<IActionResult> AssignCourseToTeacher( [FromBody] CourseOfferingDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
           
            CourseOffering courseOffering = new()
            {
               Semester = (Semesters) dto.Semester,
               CourseId = dto.CourseId,
               TeacherId = dto.TeacherId
            };

            await _db.CourseOfferings.AddAsync(courseOffering);
            await _db.SaveChangesAsync();
            return Ok("Course Assigned to Teacher.");
        }
        [Authorize(Roles="Coordinator")]
        [HttpPut("EditCourseAssignedToTeacher/{id}")]
        public async Task<IActionResult> EditCourseAssignedToTeacher(Guid id, [FromBody] CourseOffering courseOffering)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); 
            }
            var assignedCourse = await _db.CourseOfferings.FirstOrDefaultAsync(co => co.CourseOfferingId == id);
            if (assignedCourse is null) return NotFound("No Assigned Course Found");

            assignedCourse.Semester = courseOffering.Semester;
            assignedCourse.CourseOfferingId = courseOffering.CourseOfferingId;
            assignedCourse.TeacherId = courseOffering.TeacherId;
            await _db.SaveChangesAsync();

            return NoContent();

        }

        [Authorize(Roles ="Coordinator")]
        [HttpGet("ViewAllAssignedCoursesToTeachers")]
        public async Task<IActionResult> ViewAllAssignedCoursesToTeachers()
        {
            var assignedCourses = await _db.CourseOfferings.ToListAsync();
            if (assignedCourses is null) return NotFound("No assigned courses found.");
            return Ok(assignedCourses);
        }


        [Authorize(Roles = "Coordinator")]
        [HttpGet("ViewAllAssignedCoursesToTeachers/{id}")]
        public async Task<IActionResult> ViewAllAssignedCoursesToTeachersById(Guid id)
        {
            var assignedCourse = await _db.CourseOfferings.FirstOrDefaultAsync(co => co.CourseOfferingId == id);
            if (assignedCourse is null) return NotFound("No assigned course found.");
            return Ok(assignedCourse);
        }
        [Authorize(Roles = "Coordinator")]
        [HttpDelete("DeleteAssignedCourse/{id}")]
        public async Task<IActionResult> DeleteAssignedCourse(Guid id)
        {
            var assignedCourse = await _db.CourseOfferings.FirstOrDefaultAsync(co => co.CourseOfferingId == id);
            if (assignedCourse is null) return NotFound("No assigned course found.");

            _db.CourseOfferings.Remove(assignedCourse);
            await _db.SaveChangesAsync();
            return NoContent();
        }


        [Authorize(Roles = "Coordinator")]
        [HttpGet("ViewEnrolledStudents")]
        public async Task<IActionResult> ViewEnrolledStudents()
        {
            var enrolledStudents = await _db.Enrollments.ToListAsync();

            if (enrolledStudents == null || !enrolledStudents.Any())
                return NotFound("No Enrolled Student Found!");

            return Ok(enrolledStudents);
        }

        [Authorize(Roles = "Coordinator")]
        [HttpGet("ViewEnrolledStundents/{id}")]
        public async Task<IActionResult> ViewEnrolledStudents(Guid id)
        {
            var enrolledStudent = await _db.Enrollments.FirstOrDefaultAsync(es=>es.EnrollmentId==id);
            if (enrolledStudent is null) return NotFound("No Enrolled Student Found!");
            return Ok(enrolledStudent);
        }

        [Authorize(Roles ="Coordinator")]
        [HttpPost("EnrollStudents")]
        public async Task<IActionResult> EnrollStundents([FromBody] EnrollmentDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var semester = (Semesters)dto.Semester;

           
            var students = await _db.Students
                .Where(s => s.CurrentSemester == semester)
                .ToListAsync();

            if (!students.Any())
            {
                return NotFound("No students found in the selected semester.");
            }

            
            var courseOffering = await _db.CourseOfferings
                .FirstOrDefaultAsync(co => co.CourseOfferingId == dto.CourseOfferingId && co.Semester == semester);

            if (courseOffering == null)
            {
                return NotFound("Course offering not found for the selected semester.");
            }

            
            foreach (var student in students)
            {
                var enrollment = new Enrollment
                {
                    EnrollmentId = Guid.NewGuid(),
                    CourseOfferingId = dto.CourseOfferingId,
                    Semester = semester,
                    StudentId = student.StudentId
                };

                await _db.Enrollments.AddAsync(enrollment);
            }

            await _db.SaveChangesAsync();

            return Ok($"{students.Count} students successfully enrolled in the course.");
        }

        [Authorize(Roles ="Coordinator")]
        [HttpPut("EditEnrolledStudent/{id}")]
        public async Task<IActionResult> EditEnrolledStudent(Guid id, [FromBody] Enrollment enrollment)
        {
            var enrolledStudent = await _db.Enrollments.FirstOrDefaultAsync(es => es.EnrollmentId == id);
            if (enrolledStudent is null) return NotFound("No Enrolled Student Found!");

            enrollment.Semester = enrolledStudent.Semester;
            enrollment.StudentId = enrolledStudent.StudentId;
            enrollment.CourseOfferingId = enrolledStudent.CourseOfferingId;

            await _db.SaveChangesAsync();
            return NoContent();
        }
        [Authorize(Roles = "Coordinator")]
        [HttpDelete("DeleteEnrolledStudent/{id}")]
        public async Task<IActionResult> EditEnrolledStudent(Guid id)
        {
            var enrolledStudent = await _db.Enrollments.FirstOrDefaultAsync(es => es.EnrollmentId == id);
            if (enrolledStudent is null) return NotFound("No Enrolled Student Found!");

             _db.Enrollments.Remove(enrolledStudent);

            await _db.SaveChangesAsync();
            return NoContent();
        }


        [Authorize(Roles = "Coordinator")]
        [HttpPut("PromoteStudents")]
        public async Task<IActionResult> PromoteStudents([FromBody] PromoteStudentsDto dto)
        {
            var promotionSemester = dto.PromotionSemester;

            if (!Enum.IsDefined(typeof(Semesters), promotionSemester))
                return BadRequest("Invalid promotion semester.");

            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
             
                var students = await _db.Students
                    .Where(s => s.CurrentSemester == dto.CurrentSemester)
                    .ToListAsync();

                if (!students.Any())
                    return NotFound("No students found in this semester.");

                var studentIds = students.Select(s => s.StudentId).ToList();

                
                var oldEnrollments = await _db.Enrollments
                    .Where(e => studentIds.Contains(e.StudentId))
                    .ToListAsync();
                _db.Enrollments.RemoveRange(oldEnrollments);

                
                foreach (var student in students)
                {
                    student.CurrentSemester = promotionSemester;
                }

                
                var newOfferings = await _db.CourseOfferings
                    .Where(co => co.Semester == promotionSemester)
                    .ToListAsync();

                
                var newEnrollments = new List<Enrollment>();
                foreach (var student in students)
                {
                    foreach (var offering in newOfferings)
                    {
                        newEnrollments.Add(new Enrollment
                        {
                            EnrollmentId = Guid.NewGuid(),
                            StudentId = student.StudentId,
                            CourseOfferingId = offering.CourseOfferingId,
                            Semester = promotionSemester
                        });
                    }
                }

                await _db.Enrollments.AddRangeAsync(newEnrollments);

                await _db.SaveChangesAsync();

                await transaction.CommitAsync();

                return Ok($"{students.Count} students promoted to {promotionSemester} and assigned new courses.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, $"An error occurred while promoting students: {ex.Message}");
            }
        }










    }
}
