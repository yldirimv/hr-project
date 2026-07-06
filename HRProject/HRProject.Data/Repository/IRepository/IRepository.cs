using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace HRProject.Data.Repository.IRepository
{
    //controllerda IRepository<Employee> kullanırken controller gerçek Repository değil bu sözleşmeli olanı tanır
    //bu sayede Repository iç işleyişi değişse bile controller etkilenmez.o sadece "bu metotlar var" diye biliyor. arka planı bilmiyor

    public interface IRepository<T> where T : class
    { // interface, olması gereken metotları söyler. <T> kısmı generic. T yerine herhangi bir class koyulabilir.
      // where T:class, T mutlaka bir class olmalı şartı koyar
        void Add(T entity);//ekleme
        void Update(T entity);//guncelleme
        void Remove(T entity);//silme

        //tek kayıt getirir
        T GetFirstOrDefault(Expression<Func<T, bool>> filter, string? includeProperties = null);
        //liste halinde getirir
        IEnumerable<T> GetAll(Expression<Func<T, bool>>? filter = null, string? includeProperties = null);
        //toplu silme yapar
        void RemoveRange(IEnumerable<T> entities);
    }
}
