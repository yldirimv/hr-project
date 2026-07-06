using HRProject.Data.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRProject.Areas.Employee.Controllers
{
    [Area("Employee")]
    [Authorize(Roles = "Employee")]
    public class AnnouncementController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AnnouncementController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var announcements = _unitOfWork.Announcement
                .GetAll(x => x.IsActive == true)
                .OrderByDescending(x => x.PublishDate);

            return View(announcements);
        }
    }
}