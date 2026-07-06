using HRProject.Data.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HRProject.Areas.Employee.Controllers
{
    [Area("Employee")]
    [Authorize(Roles = "Employee")]
    public class TrainingController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IWebHostEnvironment _hostEnvironment;

        public TrainingController(IUnitOfWork unitOfWork, UserManager<IdentityUser> userManager, IWebHostEnvironment hostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _hostEnvironment = hostEnvironment;
        }

        // Kendi eğitimlerini listele
        public IActionResult Index()
        {
            var userId = _userManager.GetUserId(User);
            var employee = _unitOfWork.Employee
                .GetFirstOrDefault(x => x.UserId == userId);

            if (employee == null) return Redirect("/Employee/Home/Index");

            var trainings = _unitOfWork.Training
                .GetAll(x => x.EmployeeId == employee.Id)
                .OrderByDescending(x => x.StartDate);

            return View(trainings);
        }

        // Sertifika yükle
        [HttpPost]
        public IActionResult UploadCertificate(int id, IFormFile certificateFile)
        {
            var training = _unitOfWork.Training.GetFirstOrDefault(x => x.Id == id);

            if (training == null) return Redirect("/Employee/Training/Index");

            if (certificateFile != null)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(certificateFile.FileName);
                string uploadPath = Path.Combine(_hostEnvironment.WebRootPath, "img", "certificates");
                Directory.CreateDirectory(uploadPath);

                using (var stream = new FileStream(Path.Combine(uploadPath, fileName), FileMode.Create))
                {
                    certificateFile.CopyTo(stream);
                }

                training.Certificate = "/img/certificates/" + fileName;
                training.IsCompleted = true;
                _unitOfWork.Training.Update(training);
                _unitOfWork.Save();
            }

            return Redirect("/Employee/Training/Index");
        }
    }
}