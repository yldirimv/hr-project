using HRProject.Data.Repository.IRepository;
using HRProject.Model.Entities;
using HRProject.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HRProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PayrollController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public PayrollController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var payrolls = _unitOfWork.Payroll
                .GetAll(includeProperties: "Employee")
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Month);
            return View(payrolls);
        }

        public IActionResult Create()
        {
            var viewModel = new PayrollViewModel
            {
                Payroll = new Payroll
                {
                    Month = DateTime.Now.Month,
                    Year = DateTime.Now.Year,
                    PaymentDate = DateTime.Now
                },
                EmployeeList = _unitOfWork.Employee
                    .GetAll(x => x.IsActive == true)
                    .Select(x => new SelectListItem
                    {
                        Text = x.FullName,
                        Value = x.Id.ToString()
                    }).ToList()
            };
            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Create(PayrollViewModel viewModel)
        {
            var employee = _unitOfWork.Employee
                .GetFirstOrDefault(x => x.Id == viewModel.Payroll.EmployeeId);

            if (employee == null) return RedirectToAction("Index");

            // Saatlik ücret hesapla (aylık 160 saat varsayımı)
            decimal hourlyRate = employee.BaseSalary / 160;

            // O aya ait devam kayıtlarını çek
            var attendanceRecords = _unitOfWork.AttendanceRecord
                .GetAll(x => x.EmployeeId == employee.Id
                    && x.Date.Month == viewModel.Payroll.Month
                    && x.Date.Year == viewModel.Payroll.Year);

            decimal overtimePay = 0;
            decimal absentDeduction = 0;

            foreach (var record in attendanceRecords)
            {
                if (!record.CheckIn.HasValue || !record.CheckOut.HasValue) continue;

                var totalHours = (decimal)(record.CheckOut.Value - record.CheckIn.Value).TotalHours;

                if (record.Status == "Fazla Mesai")
                {
                    // Fazla mesai: 1.5x saatlik ücret
                    overtimePay += totalHours * hourlyRate * 1.5m;
                }
                else if (record.Status == "Devamsız")
                {
                    // Devamsız: saatlik ücret kadar kesinti
                    absentDeduction += totalHours * hourlyRate;
                }
                // Normal Mesai ve İzin: base maaşa dahil, ekstra hesaplama yok
            }

            // Brüt maaş hesapla
            viewModel.Payroll.GrossSalary = employee.BaseSalary + overtimePay - absentDeduction;

            // Net maaş hesapla
            viewModel.Payroll.NetSalary = viewModel.Payroll.GrossSalary - viewModel.Payroll.Deductions;

            _unitOfWork.Payroll.Add(viewModel.Payroll);
            _unitOfWork.Save();

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var payroll = _unitOfWork.Payroll.GetFirstOrDefault(x => x.Id == id);
            if (payroll != null)
            {
                _unitOfWork.Payroll.Remove(payroll);
                _unitOfWork.Save();
            }
            return RedirectToAction("Index");
        }
    }
}