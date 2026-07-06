using HRProject.Data.Repository.IRepository;
using HRProject.Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRProject.Data.Repository
{
    public class EmployeeRepository :Repository<Employee>,IEmployeeRepository
        //Repository<T> classından miras alıyor. T yerine Employee kondu. 
        //tum add,update vs temel metotlar otomatik olaak EmployeeRepository e geliyor
        //aynı zamanda IEmployeeRepository interface ini uyguluyor sözlesmeyi yerine getiriyorum diyor


    {
        private readonly ApplicationDbContext _context;


        //base context, önce üst class'ın constructor ını cağırıyor.=>>Repository<Employee>
        public EmployeeRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
