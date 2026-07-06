using HRProject.Data.Repository.IRepository;
using HRProject.Model.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class LeaveRequestController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public LeaveRequestController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Tüm izin taleplerini listele
        public IActionResult Index()
        {
            var leaveRequests = _unitOfWork.LeaveRequest
                .GetAll(includeProperties: "Employee");
            return View(leaveRequests);
        }

        // Onayla
        public IActionResult Approve(int id)
        {
            var leaveRequest = _unitOfWork.LeaveRequest.GetFirstOrDefault(x => x.Id == id);
            if (leaveRequest != null)
            {
                leaveRequest.Status = "Onaylandı";
                _unitOfWork.LeaveRequest.Update(leaveRequest);

                // İzin günleri için otomatik devam kaydı oluştur
                var startDate = leaveRequest.StartDate.Date;
                var endDate = leaveRequest.EndDate.Date;

                for (var date = startDate; date <= endDate; date = date.AddDays(1))
                {
                    // Hafta sonu kontrolü — Cumartesi ve Pazar atla
                    if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                        continue;

                    // Aynı gün için zaten kayıt var mı kontrol et
                    var existing = _unitOfWork.AttendanceRecord
                        .GetFirstOrDefault(x => x.EmployeeId == leaveRequest.EmployeeId && x.Date == date);

                    if (existing == null)
                    {
                        var attendanceRecord = new AttendanceRecord
                        {
                            EmployeeId = leaveRequest.EmployeeId,
                            Date = date,
                            CheckIn = new TimeSpan(8, 0, 0),   // 08:00
                            CheckOut = new TimeSpan(16, 0, 0), // 16:00
                            Status = "İzin"
                        };
                        _unitOfWork.AttendanceRecord.Add(attendanceRecord);
                    }
                }

                _unitOfWork.Save();
            }
            return RedirectToAction("Index");
        }

        // Reddet
        public IActionResult Reject(int id)
        {
            var leaveRequest = _unitOfWork.LeaveRequest.GetFirstOrDefault(x => x.Id == id);
            if (leaveRequest != null)
            {
                leaveRequest.Status = "Reddedildi";
                _unitOfWork.LeaveRequest.Update(leaveRequest);
                _unitOfWork.Save();
            }
            return RedirectToAction("Index");
        }

        // Sil
        public IActionResult Delete(int id)
        {
            var leaveRequest = _unitOfWork.LeaveRequest.GetFirstOrDefault(x => x.Id == id);
            if (leaveRequest != null)
            {
                _unitOfWork.LeaveRequest.Remove(leaveRequest);
                _unitOfWork.Save();
            }
            return RedirectToAction("Index");
        }


    }
}