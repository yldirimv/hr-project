using HRProject.Data.Repository.IRepository;
using HRProject.Model.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRProject.Areas.Admin.Controllers
{

    [Area("Admin")]
    [Authorize(Roles = "Admin")] //url öğrenilirse erişşim engellensin diye kimlik kontrolü gerekli..
    public class PositionController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public PositionController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            var positions = _unitOfWork.Position.GetAll(); //tüm pozisyonları çekip viewa gönderir
            return View(positions);
        }

        public IActionResult Create()
        {
            return View(); //ekleme için get istegi
        }

        [HttpPost]
        public IActionResult Create(Position position) // ekleme icin post isteği
        {
            _unitOfWork.Position.Add(position); //positiona ekliyor. kullanıcı formu doldurup gönderdiğinde çalışıyor..
            _unitOfWork.Save(); //add change tracker a ekleniyor.save ile db ye yazılıyor.
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id) //once idye göre kaydı buluyor. bulduyda remove.
        {
            var position = _unitOfWork.Position.GetFirstOrDefault(x => x.Id == id);
            if (position != null)
            {
                _unitOfWork.Position.Remove(position);
                _unitOfWork.Save();
            }
            return RedirectToAction("Index");
        }
    }
}
