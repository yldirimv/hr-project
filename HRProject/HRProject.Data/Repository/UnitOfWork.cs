using HRProject.Data.Repository.IRepository;
using HRProject.Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRProject.Data.Repository
{
    public class UnitOfWork:IUnitOfWork
    {
        //Eğer her repository kendi ayrı _context'ine sahip olsaydı,
        //Employee.Add() ve Department.Update() farklı veritabanı bağlantıları
        //kullanırdı, ve Save() çağırdığında sadece biri kaydedilirdi, diğeri kaybolurdu.
        //UnitOfWork, tüm repository'lerin aynı _context'i paylaşmasını garanti ediyor,
        //böylece Save() tek seferde hepsini güvenle kaydediyor.



        private readonly ApplicationDbContext _context;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context; // ortak bağlantı burada sağlanıyor.
        }


        //propertyler. her çağırıldığında yeni EmployeeRepository nesnesi oluşturuluyor. 
        //fakat hepsine aaynı _context veriliyor
        public IEmployeeRepository Employee => new EmployeeRepository(_context);
        public IDepartmentRepository Department => new DepartmentRepository(_context);
        public IPositionRepository Position => new PositionRepository(_context);
        public IAttendanceRecordRepository AttendanceRecord => new AttendanceRecordRepository(_context);
        public ILeaveRequestRepository LeaveRequest => new LeaveRequestRepository(_context);
        public IPayrollRepository Payroll => new PayrollRepository(_context);
        public ITrainingRepository Training => new TrainingRepository(_context);
        public IPerformanceReviewRepository PerformanceReview => new PerformanceReviewRepository(_context);
        public IAnnouncementRepository Announcement => new AnnouncementRepository(_context);

        public void Dispose()
        {
            _context.Dispose(); //db bağlantısını kapatıyor
        }

        public void Save()
        {
            _context.SaveChanges();//ef core asıl kaydet komutu burda cağrılıyo
            //tüm birikmiş isler tek seferde db'ye gonderiliyo
        }




    }
}
