using System.ComponentModel.DataAnnotations;

namespace FYP.API.Models.DTO
{
    public class DepartmentDto
    {
        [Required]
        public string DepartmentName { get; set; }
    }
}
