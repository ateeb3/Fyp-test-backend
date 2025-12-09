using System.ComponentModel.DataAnnotations;

namespace FYP.API.Models.Entities
{
    public class Department
    {
        [Key]
        public Guid DepartmentId { get; set; }
        [Required]
        public string DepartmentName { get; set; }
    }
}
