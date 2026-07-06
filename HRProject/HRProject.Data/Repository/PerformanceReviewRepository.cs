using HRProject.Data.Repository.IRepository;
using HRProject.Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRProject.Data.Repository
{
    public class PerformanceReviewRepository : Repository<PerformanceReview>, IPerformanceReviewRepository

    {
        private readonly ApplicationDbContext _context;

        public PerformanceReviewRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
