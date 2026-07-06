using HRProject.Data.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace HRProject.Data.Repository
{
    //gerçek iş burada yapılır.sözleşme burada yerine getirilir. 


    // örnek veriyorum 
    //kullanıcı eklenirken 
    // 1 formda bilgiler doldurulur kaydet butonuna basılır. tarayıcıdan sunucuya http post isteği gider
    // 2 controller isteği karşılar veriyi otomatik Employee nesnesine dönüştürür MODEL BINDING 
    // nesneyi UnitOfWork e teslim eder. controller , "trafik polisliği" yapar. isteği alıp doğru yere yönlendirir.
    // 3 UnitOfWork doğru repository'i bulur. _unitOfWork.Employee  bu çağrıldığında EmployeeRepository nesnesi döner
    // public IEmployeeRepository Employee => new EmployeeRepository(_context);
    // Yani _unitOfWork.Employee dediğinde, arka planda bir EmployeeRepository örneği oluşuyor.
    // EmployeeRepository Add metodunu çalıştırır. takip listesine alır.ef core bunu bellekte değişiklik listesi olarak tutar
    // AppDbContext de SaveChanges() tetiklenir. bellekteki her değişiklik listesi için otomatik sql kodu üretilir.
    // sql serverda kayıt olur INSERT INTO Employees(.....) VALUES (....)
    //    bakım kolaylığı ve test edilebilirlik: LOOSE COUPLING

    //View değişirse(form tasarımı), Controller'a dokunmana gerek yok
    //Veritabanı işlemleri değişirse(örneğin "ekleme yaparken email de gönder" gibi bir kural eklenirse), sadece Repository'ye dokunursun, Controller etkilenmez
    //Test yazarken, gerçek veritabanına bağlanmadan, sahte (mock) bir IUnitOfWork vererek Controller'ı test edebilirsin



    public class Repository<T> : IRepository<T> where T:class
    {
        private readonly ApplicationDbContext _context;
        internal DbSet<T> _dbset;

        public Repository (ApplicationDbContext context)
        {
            _context = context;
            _dbset = _context.Set<T>(); //bana T tipine karşılık gelen tabloyu ver der. Repository hangi tabloyla çalışacağını burda öğrenir.
            //_dbset Employee tablosuna bağlanmış bir nesne haline gelir
            // _unitOfWork.Employee ifadesi calıstı ve buraya kadar elimizde, içinde _dbset olan tam donanımlı bir EmployeeRepository nesnesi var.
            // _unitOfWork.Employee ifadesinin döndürüldüğü  değer olur
        }

        public void Add(T entity)
        {
            _dbset.Add(entity);//_unitOfWork.Employee kısmından sonra .Add(employee) kısmı burayıı calıştırır
                               //gelen entity'i takip listesine ekler. save den sonra gerçek kayıt olur
                               //T Employee,_dbset Employee tablosu,entity Controllerda oluşturduğum employee nesnesi. bu employee nesnesini ekle der
        }

        public IEnumerable<T> GetAll(Expression<Func<T, bool>>? filter = null, string? includeProperties = null)
        {
            //liste getirme metodu
            IQueryable<T> query = _dbset;
            if (filter != null)
            {
                query = query.Where(filter); // koşul varsa (örn 1000'den büyük) o koşula göre filtreler. null ise hepsini getirir.
            }

            if (includeProperties != null)
            {
                //propertyleri virgülle ayırıp listeler , include ile sorguya ekler
                foreach (var item in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(item);
                }
            }

            return query.ToList();
        }

        public T GetFirstOrDefault(Expression<Func<T, bool>> filter, string? includeProperties = null)
        {
            IQueryable<T> query = _dbset;
            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (includeProperties != null)
            {
                foreach (var item in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(item);
                }
            }

            return query.FirstOrDefault(); //üsttekinin aynısı sadece eşleşen ilk kaydı getirir. 
        }

        public void Remove(T entity)
        {
            _dbset.Remove(entity); // kaydı silinecek olarak işaretler. gerçek silme save olunca olur.
        }


        public void RemoveRange(IEnumerable<T> entities)
        {
            _dbset.RemoveRange(entities); //toplu silme yapar
        }


        public void Update(T entity)
        {
            _dbset.Update(entity); //gelen nesneyi değişti olarak işaretler
        }
    }
}
