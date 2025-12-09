using FYP.API.Models.DTO;
using FYP.API.Models.Entities;
using static FYP.API.Models.Enums.ProvinceEnum;
using static FYP.API.Models.Enums.QualificationEnum;

namespace FYP.MVC.Models.DTO
{
    public class CoordinatorDropDownDto
    {
        public List<Department> departments { get; set; }
        public List<Qualifications> qualification { get; set; }
        public List<Provinces> province { get; set; }
        public List<CoordinatorUserDTO> CoordinatorUserDTOs { get; set; }
    }
}
