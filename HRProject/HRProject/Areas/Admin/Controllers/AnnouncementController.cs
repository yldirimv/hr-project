using HRProject.Data.Repository.IRepository;
using HRProject.Model.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRProject.Areas.Admin.Controllers
{

    [Area("Admin")]
    [Authorize(Roles = "Admin")] //url öğrenilirse erişşim engellensin diye kimlik kontrol
    public class AnnouncementController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AnnouncementController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            var announcements = _unitOfWork.Announcement.GetAll(); 
            return View(announcements);
        }

        public IActionResult Create()
        {
            return View(); //ekleme için get istegi
        }

        [HttpPost]
        public IActionResult Create(Announcement announcement)
        {
            if (string.IsNullOrEmpty(announcement.Title) || string.IsNullOrEmpty(announcement.Content))
            {
                return RedirectToAction("Create");
            }

            announcement.PublishDate = DateTime.Now;
            _unitOfWork.Announcement.Add(announcement);
            _unitOfWork.Save();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id) //once idye göre kaydı buluyor. bulduyda remove.
        {
            var announcement = _unitOfWork.Announcement.GetFirstOrDefault(x => x.Id == id);
            if (announcement != null)
            {
                _unitOfWork.Announcement.Remove(announcement);
                _unitOfWork.Save();
            }
            return RedirectToAction("Index");
        }
    }
}
