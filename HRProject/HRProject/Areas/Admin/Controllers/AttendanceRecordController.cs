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
    public class AttendanceRecordController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AttendanceRecordController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var records = _unitOfWork.AttendanceRecord
                .GetAll(includeProperties: "Employee");
            return View(records);
        }

        public IActionResult Create()
        {
            var viewModel = new AttendanceRecordViewModel
            {
                AttendanceRecord = new AttendanceRecord(),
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
        public IActionResult Create(AttendanceRecordViewModel viewModel)
        {
            _unitOfWork.AttendanceRecord.Add(viewModel.AttendanceRecord);
            _unitOfWork.Save();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var record = _unitOfWork.AttendanceRecord.GetFirstOrDefault(x => x.Id == id);
            if (record != null)
            {
                _unitOfWork.AttendanceRecord.Remove(record);
                _unitOfWork.Save();
            }
            return RedirectToAction("Index");
        }
    }
}