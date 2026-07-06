using HRProject.Model.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HRProject.ViewModels
{
    public class PerformanceReviewViewModel
    {
        public PerformanceReview PerformanceReview { get; set; }
        public IEnumerable<SelectListItem> EmployeeList { get; set; }
    }
}