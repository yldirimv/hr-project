using HRProject.Data.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HRProject.Areas.Employee.Controllers
{
    [Area("Employee")]
    [Authorize(Roles = "Employee")]
    public class PerformanceReviewController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<IdentityUser> _userManager;

        public PerformanceReviewController(IUnitOfWork unitOfWork, UserManager<IdentityUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var userId = _userManager.GetUserId(User);
            var employee = _unitOfWork.Employee.GetFirstOrDefault(x => x.UserId == userId);
            if (employee == null) return Redirect("/Employee/Home/Index");

            var reviews = _unitOfWork.PerformanceReview
                .GetAll(x => x.EmployeeId == employee.Id)
                .OrderByDescending(x => x.ReviewDate);

            return View(reviews);
        }
    }
}