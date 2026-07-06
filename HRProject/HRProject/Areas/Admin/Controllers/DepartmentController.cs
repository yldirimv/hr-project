using HRProject.Data.Repository.IRepository;
using HRProject.Model.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRProject.Areas.Admin.Controllers
{

    [Area("Admin")]
    [Authorize(Roles ="Admin")] //url öğrenilirse erişşim engellensin diye kimlik kontrolü gerekli..
    public class DepartmentController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public DepartmentController(IUnitOfWork unitOfWork)
        {
            _unitOfWork= unitOfWork;
        }
        public IActionResult Index()
        {
            var departments = _unitOfWork.Department.GetAll(); //tüm departmanları çekip viewa gönderir
            return View(departments);
        }

        public IActionResult Create()
        {
            return View(); //ekleme için get istegi
        }

        [HttpPost]
        public IActionResult Create(Department department) // ekleme icin post isteği
        {
            _unitOfWork.Department.Add(department); //departmana ekliyor. kullanıcı formu doldurup gönderdiğinde çalışıyor..
            _unitOfWork.Save(); //add change tracker a ekleniyor.save ile db ye yazılıyor.
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id) //once idye göre kaydı buluyor. bulduyda remove.
        {
            var department = _unitOfWork.Department.GetFirstOrDefault(x => x.Id == id);
            if (department != null)
            {
                _unitOfWork.Department.Remove(department);
                _unitOfWork.Save();
            }
            return RedirectToAction("Index");
        }
    }
}
