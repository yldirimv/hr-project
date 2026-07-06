using HRProject.Data.Repository.IRepository;
using HRProject.Model.Entities ;
using HRProject.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HRProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class EmployeeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly UserManager<IdentityUser> _userManager;

        public EmployeeController(IUnitOfWork unitOfWork, IWebHostEnvironment hostEnvironment, UserManager<IdentityUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _hostEnvironment = hostEnvironment;
            _userManager = userManager;
        }

        // Sadece aktif çalışanları listele
        public IActionResult Index()
        {
            var employees = _unitOfWork.Employee
                .GetAll(includeProperties: "Department,Position");
            return View(employees);
        }

        // GET — form aç (yeni veya düzenleme)
        public IActionResult Upsert(int? id)
        {
            var depts = _unitOfWork.Department.GetAll().ToList();
            var positions = _unitOfWork.Position.GetAll().ToList();

            // Geçici test — kaç kayıt geliyor?
            ViewBag.DeptCount = depts.Count;
            ViewBag.PosCount = positions.Count;

            var viewModel = new EmployeeViewModel
            {
                Employee = new HRProject.Model.Entities.Employee(),
                DepartmentList = depts.Select(x => new SelectListItem
                {
                    Text = x.DepartmentName,
                    Value = x.Id.ToString()
                }).ToList(),
                PositionList = positions.Select(x => new SelectListItem
                {
                    Text = x.PositionName,
                    Value = x.Id.ToString()
                }).ToList()
            };

            if (id == null || id == 0)
            {
                return View(viewModel);
            }

            viewModel.Employee = _unitOfWork.Employee
                .GetFirstOrDefault(x => x.Id == id, includeProperties: "Department,Position");

            return View(viewModel);
        }

        // POST — kaydet (ekle veya güncelle)
        [HttpPost]
        public async Task<IActionResult> Upsert(EmployeeViewModel viewModel, IFormFile? file)
        {
            if (viewModel.Employee == null)
            {
                viewModel.Employee = new HRProject.Model.Entities.Employee();
            }
            // Resim yükleme
            if (file != null)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                string uploadPath = Path.Combine(_hostEnvironment.WebRootPath, "img", "employees");

                Directory.CreateDirectory(uploadPath); // klasör yoksa oluştur

                if (viewModel.Employee.Photo != null)
                {
                    var oldPath = Path.Combine(_hostEnvironment.WebRootPath, viewModel.Employee.Photo.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                using (var stream = new FileStream(Path.Combine(uploadPath, fileName), FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                viewModel.Employee.Photo = "/img/employees/" + fileName;
            }

            if (viewModel.Employee.Id == 0)
            {

                // Yeni çalışan — Identity hesabı oluştur
                var user = new IdentityUser
                {
                    UserName = viewModel.Email,
                    Email = viewModel.Email,
                    EmailConfirmed = true
                };
                var result = await _userManager.CreateAsync(user, viewModel.Password);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    return Content("Identity hatası: " + errors);
                }

                await _userManager.AddToRoleAsync(user, "Employee");
                viewModel.Employee.UserId = user.Id;

                viewModel.Employee.IsActive = true;
                _unitOfWork.Employee.Add(viewModel.Employee);
            }
            else
            {
                // Mevcut çalışan — güncelle
                _unitOfWork.Employee.Update(viewModel.Employee);
            }

            _unitOfWork.Save();
            return RedirectToAction("Index");
        }

        // Soft delete — silmek yerine pasif yaptık
        public IActionResult Delete(int id)
        {
            var employee = _unitOfWork.Employee.GetFirstOrDefault(x => x.Id == id);
            if (employee != null)
            {
                employee.IsActive = false;
                _unitOfWork.Employee.Update(employee);
                _unitOfWork.Save();
            }
            return RedirectToAction("Index");
        }

        public IActionResult Activate(int id)
        {
            var employee = _unitOfWork.Employee.GetFirstOrDefault(x => x.Id == id);
            if (employee != null)
            {
                employee.IsActive = true;
                _unitOfWork.Employee.Update(employee);
                _unitOfWork.Save();
            }
            return RedirectToAction("Index");
        }
    }
}