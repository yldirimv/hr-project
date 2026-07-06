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
    public class PerformanceReviewController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public PerformanceReviewController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var reviews = _unitOfWork.PerformanceReview
                .GetAll(includeProperties: "Employee")
                .OrderByDescending(x => x.ReviewDate);
            return View(reviews);
        }

        public IActionResult Create()
        {
            var viewModel = new PerformanceReviewViewModel
            {
                PerformanceReview = new PerformanceReview
                {
                    ReviewDate = DateTime.Now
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
        public IActionResult Create(PerformanceReviewViewModel viewModel)
        {
            _unitOfWork.PerformanceReview.Add(viewModel.PerformanceReview);
            _unitOfWork.Save();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var review = _unitOfWork.PerformanceReview.GetFirstOrDefault(x => x.Id == id);
            if (review != null)
            {
                _unitOfWork.PerformanceReview.Remove(review);
                _unitOfWork.Save();
            }
            return RedirectToAction("Index");
        }
    }
}