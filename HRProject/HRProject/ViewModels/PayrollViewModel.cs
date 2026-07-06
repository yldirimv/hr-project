using HRProject.Model.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HRProject.ViewModels
{
    public class PayrollViewModel
    {
        public Payroll Payroll { get; set; }
        public IEnumerable<SelectListItem> EmployeeList { get; set; }
    }
}