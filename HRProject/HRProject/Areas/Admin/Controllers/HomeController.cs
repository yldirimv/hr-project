using HRProject.Data.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HomeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public HomeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            ViewBag.TotalEmployees = _unitOfWork.Employee
                .GetAll(x => x.IsActive == true).Count();
            ViewBag.PendingLeaves = _unitOfWork.LeaveRequest
                .GetAll(x => x.Status == "Beklemede").Count();
            ViewBag.PaidPayrolls = _unitOfWork.Payroll
                .GetAll(x => x.Month == DateTime.Now.Month && x.Year == DateTime.Now.Year).Count();

            // Son izin talepleri
            ViewBag.RecentLeaves = _unitOfWork.LeaveRequest
                .GetAll(x => x.Status == "Beklemede", includeProperties: "Employee")
                .OrderByDescending(x => x.RequestDate)
                .Take(5)
                .ToList();

            // Son eklenen çalışanlar
            ViewBag.RecentEmployees = _unitOfWork.Employee
                .GetAll(x => x.IsActive == true, includeProperties: "Department")
                .OrderByDescending(x => x.HireDate)
                .Take(5)
                .ToList();

            return View();
        }
    }
}