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
    public class TrainingController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
       

        public TrainingController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            
        }

        public IActionResult Index()
        {
            var trainings = _unitOfWork.Training
                .GetAll(includeProperties: "Employee")
                .OrderByDescending(x => x.StartDate);
            return View(trainings);
        }

        public IActionResult Create()
        {
            var viewModel = new TrainingViewModel
            {
                Training = new Training
                {
                    StartDate = DateTime.Now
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
        public IActionResult Create(TrainingViewModel viewModel, IFormFile? certificateFile)
        {
            
            _unitOfWork.Training.Add(viewModel.Training);
            _unitOfWork.Save();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var training = _unitOfWork.Training.GetFirstOrDefault(x => x.Id == id);
            if (training != null)
            {
                _unitOfWork.Training.Remove(training);
                _unitOfWork.Save();
            }
            return RedirectToAction("Index");
        }
    }
}