using FYP.API.Data;
using FYP.API.Models.DTO;
using FYP.API.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static FYP.API.Models.Enums.ProvinceEnum;
using static FYP.API.Models.Enums.QualificationEnum;
using static FYP.API.Models.Enums.RoleEnum;

namespace FYP.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class AdminController(FYPDbContext _db) : ControllerBase
    {
        [Authorize(Roles = "Admin")]
        [HttpPost("CreateDepartment")]

        public async Task<IActionResult> CreateDepartment([FromBody] DepartmentDto departmentDto)
        {

            if (await _db.Departments.AnyAsync(d => d.DepartmentName == departmentDto.DepartmentName))
                return BadRequest("Department already Exists!");
            Department department = new()
            {

                DepartmentName = departmentDto.DepartmentName
            };

            await _db.Departments.AddAsync(department);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Department Created Successfully", department });

        }
        [Authorize(Roles = "Admin")]
        [HttpGet("ViewDepartments")]

        public async Task<IActionResult> GetAllDepartments()
        {
            var departments = await _db.Departments.ToListAsync();
            if (departments is null)
                return BadRequest("No Departments Found");
            return Ok(departments);
        }
        [Authorize(Roles="Admin")]
        [HttpGet("ViewDepartments/{id}")]
        public async Task<IActionResult> GetDepartmentById(Guid id)
        {
            var department = await _db.Departments.FirstOrDefaultAsync(d => d.DepartmentId == id);
            if (department is null)
                return NotFound("No department found!");
            return Ok(department);

        }
        [Authorize(Roles="Admin")]
        [HttpPut("EditDepartment/{id}")]
        public async Task<IActionResult> EditDepartment(Guid id,[FromBody] DepartmentDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var department = await _db.Departments.FirstOrDefaultAsync(d => d.DepartmentId == id);
            if (department is null)
                return NotFound(new ApiResponse<string>(false,"No department found!"));

            department.DepartmentName = dto.DepartmentName;

            _db.SaveChanges();
            return Ok(new ApiResponse<Department>(true,"Department updated successfully!",department));
        }
        [Authorize(Roles="Admin")]
        [HttpDelete("DeleteDepartment/{id}")]
        public async Task<IActionResult> DeleteDepartment(Guid id)
        {
            var department = await _db.Departments.FirstOrDefaultAsync(d => d.DepartmentId == id);
            if (department is null)
                return NotFound( new ApiResponse<string>(false,"No department found!"));
            _db.Departments.Remove(department);
            _db.SaveChanges();
            return Ok(new ApiResponse<string>(true,"Department deleted successfully!"));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("ViewCoordinators")]

        public async Task<IActionResult> ViewUsers()
        {
            var users = await _db.Users.ToListAsync();

            if (users is null) return BadRequest("No Coordinators Found");
            return Ok(users);


        }
        [Authorize(Roles = "Admin")]
        [HttpGet("GetCoordinatorDropdowns")]
        public async Task<IActionResult> GetCoordinatorDropdowns()
        {
            var departments = await _db.Departments.ToListAsync();
            var users = await _db.Users.Where(u => u.Role == Roles.Coordinator).Select(u => new CoordinatorUserDTO { UserId = u.UserId, UserName = u.UserName }).ToListAsync();
            var qualification =  Enum.GetValues(typeof(Qualifications)).Cast<Qualifications>().Where(q => q != Qualifications.None);
            var province = Enum.GetValues(typeof(Provinces)).Cast<Provinces>().Where(p => p != Provinces.None);
            return Ok(new
            {
                departments,
                qualification,
                province,
                users
            });
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("ViewAllCoordinators")]
        public async Task<IActionResult> GetAllCoordinators()
        {
            var coord = await _db.Coordinators.ToListAsync();
            if (coord is null)
                return NotFound(new ApiResponse<string>(false, "No coordinator found!"));
            return Ok(coord);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("ViewCoordinator/{id}")]
        public async Task<IActionResult> GetCoordinatorById(Guid id)
        {
            var coord = await _db.Coordinators.FirstOrDefaultAsync(c => c.CoordinatorId == id);
            if (coord is null)
                return NotFound(new ApiResponse<string>(false, "No coordinator found!"));
            return Ok(new ApiResponse<Coordinator>(true, "Coordinators found!", coord));
        }
        [Authorize(Roles="Admin")]
        [HttpPut("EditCoordinator/{id}")]
        public async Task<IActionResult> EditCoordinators(Guid id, [FromBody] CoordinatorDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var coord = await _db.Coordinators.FirstOrDefaultAsync(c => c.CoordinatorId == id);
            if (coord is null)
                return NotFound(new ApiResponse<string>(false, "No coordinator found!"));
            coord.FirstName = dto.FirstName;
            coord.LastName = dto.LastName;
            coord.Cnic = dto.Cnic;
            coord.FatherName = dto.FatherName;
            coord.FatherCnic = dto.FatherCnic;
            coord.DateOfBirth = dto.DateOfBirth;
            coord.Qualification = (Qualifications)dto.Qualification;
            coord.Province = (Provinces)dto.Province;
            coord.City = dto.City;
            coord.PersonalNumber = dto.PersonalNumber;
            coord.FatherNumber = dto.FatherNumber;
            coord.EmergencyNumber = dto.EmergencyNumber;
            coord.UniversityName = dto.UniversityName;
            coord.DepartmentId = dto.DepartmentId;
            coord.UserId = dto.UserId;
            _db.SaveChanges();
            return Ok(new ApiResponse<Coordinator>(true, "Coordinator edited successfully!",coord));
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("DeleteCoordinator/{id}")]
        public async Task<IActionResult> DeleteCoordinator(Guid id)
        {
            var coord = await _db.Coordinators.FirstOrDefaultAsync(c => c.CoordinatorId == id);
            if (coord is null)
                return NotFound(new ApiResponse<string>(false, "No coordinator found!"));
            _db.Coordinators.Remove(coord);
            _db.SaveChanges();
            return Ok(new ApiResponse<string>(true, "Coordinator Deleted Successfully"));
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("AddCoordinator")]
        public async Task<IActionResult> AddCoordinator([FromBody] CoordinatorDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var coordinator = new Coordinator()
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Cnic = dto.Cnic,
                FatherName = dto.FatherName,
                FatherCnic = dto.FatherCnic,
                DateOfBirth = dto.DateOfBirth,
                Qualification = (Qualifications)dto.Qualification,
                Province = (Provinces)dto.Province,
                City = dto.City,
                PersonalNumber = dto.PersonalNumber,
                FatherNumber = dto.FatherNumber,
                EmergencyNumber = dto.EmergencyNumber,
                UniversityName = dto.UniversityName,
                DepartmentId = dto.DepartmentId,
                UserId = dto.UserId

            };
            await _db.Coordinators.AddAsync(coordinator);
            await _db.SaveChangesAsync();
            return Ok(new { message = "Coordinator created successfully.", coordinator });


        }
      
    }
}
