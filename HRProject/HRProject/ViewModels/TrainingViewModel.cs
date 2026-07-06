using HRProject.Model.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HRProject.ViewModels
{
    public class TrainingViewModel
    {
        public Training Training { get; set; }
        public IEnumerable<SelectListItem> EmployeeList { get; set; }
    }
}