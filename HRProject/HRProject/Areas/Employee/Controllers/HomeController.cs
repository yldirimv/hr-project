using HRProject.Data.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HRProject.Areas.Employee.Controllers
{
    [Area("Employee")]
    //[Authorize(Roles = "Employee")]
    public class HomeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<IdentityUser> _userManager;

        public HomeController(IUnitOfWork unitOfWork, UserManager<IdentityUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }



        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var employee = _unitOfWork.Employee
                .GetFirstOrDefault(x => x.UserId == userId, includeProperties: "Department,Position");

            if (employee == null) return Content("Employee kaydı bulunamadı! UserId: " + userId);

            ViewBag.Employee = employee;
            ViewBag.PendingLeaves = _unitOfWork.LeaveRequest
                .GetAll(x => x.EmployeeId == employee.Id && x.Status == "Beklemede").Count();
            ViewBag.ApprovedLeaves = _unitOfWork.LeaveRequest
                .GetAll(x => x.EmployeeId == employee.Id && x.Status == "Onaylandı").Count();
            ViewBag.TotalLeaves = _unitOfWork.LeaveRequest
                .GetAll(x => x.EmployeeId == employee.Id).Count();

            return View();
        }
    }
}