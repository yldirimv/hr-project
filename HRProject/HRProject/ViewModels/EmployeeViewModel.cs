using HRProject.Model.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HRProject.ViewModels
{
    public class EmployeeViewModel
    {
        public Employee Employee { get; set; }
        public IEnumerable<SelectListItem> DepartmentList { get; set; }
        public IEnumerable<SelectListItem> PositionList { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
    }
}