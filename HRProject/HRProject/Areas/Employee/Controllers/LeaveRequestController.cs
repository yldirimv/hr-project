using HRProject.Data.Repository.IRepository;
using HRProject.Model.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HRProject.Areas.Employee.Controllers
{
    [Area("Employee")]
    [Authorize(Roles = "Employee")]
    public class LeaveRequestController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<IdentityUser> _userManager;

        public LeaveRequestController(IUnitOfWork unitOfWork, UserManager<IdentityUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        // Kendi izin taleplerini listele
        public IActionResult Index()
        {
            var userId = _userManager.GetUserId(User);
            var employee = _unitOfWork.Employee
                .GetFirstOrDefault(x => x.UserId == userId);

            if (employee == null) return Redirect("/Employee/Home/Index");

            var leaveRequests = _unitOfWork.LeaveRequest
                .GetAll(x => x.EmployeeId == employee.Id)
                .OrderByDescending(x => x.RequestDate);

            return View(leaveRequests);
        }

        // GET — izin talebi formu
        public IActionResult Create()
        {
            return View();
        }

        // POST — izin talebi oluştur
        [HttpPost]
        public IActionResult Create(LeaveRequest leaveRequest)
        {
            var userId = _userManager.GetUserId(User);
            var employee = _unitOfWork.Employee
                .GetFirstOrDefault(x => x.UserId == userId);

            if (employee == null) return Redirect("/Employee/Home/Index");

            leaveRequest.EmployeeId = employee.Id;
            leaveRequest.Status = "Beklemede";
            leaveRequest.RequestDate = DateTime.Now;

            _unitOfWork.LeaveRequest.Add(leaveRequest);
            _unitOfWork.Save();

            return Redirect("/Employee/LeaveRequest/Index");
        }

        // İzin talebini iptal et (sadece Beklemede olanlar)
        public IActionResult Cancel(int id)
        {
            var userId = _userManager.GetUserId(User);
            var employee = _unitOfWork.Employee
                .GetFirstOrDefault(x => x.UserId == userId);

            var leaveRequest = _unitOfWork.LeaveRequest
                .GetFirstOrDefault(x => x.Id == id && x.EmployeeId == employee.Id);

            if (leaveRequest != null && leaveRequest.Status == "Beklemede")
            {
                _unitOfWork.LeaveRequest.Remove(leaveRequest);
                _unitOfWork.Save();
            }

            return Redirect("/Employee/LeaveRequest/Index");
        }
    }
}