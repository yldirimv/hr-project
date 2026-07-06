using HRProject.Model.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HRProject.ViewModels
{
    public class AttendanceRecordViewModel
    {
        public AttendanceRecord AttendanceRecord { get; set; }
        public IEnumerable<SelectListItem> EmployeeList { get; set; }
    }
}