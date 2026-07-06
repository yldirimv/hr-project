using HRProject.Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRProject.Data.Repository.IRepository
{
    public interface IEmployeeRepository : IRepository<Employee>
    {
        //IRepository<T> deki genel metotları Employee'ye özgü isimle paketler. 
        //yani kod içinde IRepository<Vehicle> yerine IVehicleRepository diye konuşabiliyorsun 

        //Bonus: yarın "sadece kırmızı arabaları getir" gibi Vehicle'a özel bir metod eklemek istersen, bunu buraya eklersin, genel IRepository'yi bozmadan:
        //csharppublic interface IVehicleRepository : IRepository<Vehicle>
        //{
        //    void MarkAsSold(int id);  // örnek özel metod
        //}
    }
}
