using HRProject.Data.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HRProject.Areas.Employee.Controllers
{
    [Area("Employee")]
    [Authorize(Roles = "Employee")]
    public class PayrollController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<IdentityUser> _userManager;

        public PayrollController(IUnitOfWork unitOfWork, UserManager<IdentityUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var userId = _userManager.GetUserId(User);
            var employee = _unitOfWork.Employee.GetFirstOrDefault(x => x.UserId == userId);
            if (employee == null) return Redirect("/Employee/Home/Index");

            var payrolls = _unitOfWork.Payroll
                .GetAll(x => x.EmployeeId == employee.Id)
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Month);

            return View(payrolls);
        }
    }
}