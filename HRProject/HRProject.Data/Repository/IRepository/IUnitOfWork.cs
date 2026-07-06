using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRProject.Data.Repository.IRepository
{
    //tüm Repository burada toplanır. içinde her tablo icin ayrı repo çekmeceleri var.
    //controller tek bir IUnitOfWork nesnesi alıp onun üzerinden istediği tabloya ulaşabiliyor

    //disposable metodu, veritabanı bağlantısını iş bitince düzgün kapatabilmek için 

    public interface IUnitOfWork : IDisposable
    {
        IDepartmentRepository Department { get; }
        IEmployeeRepository Employee { get; }
        IPositionRepository Position { get; }
        IAnnouncementRepository Announcement { get; }
        IAttendanceRecordRepository AttendanceRecord { get; }
        ILeaveRequestRepository LeaveRequest { get; }
        ITrainingRepository Training { get; }
        IPayrollRepository Payroll { get; }
        IPerformanceReviewRepository PerformanceReview { get; }
        void Save(); //tüm değişiklikleri tek seferde veritababnına yazar.
    }
}
