using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232.LMS.Repositories.GenericRepository
{
    public interface  IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(object id);

        Task InsertAsync(T entity);

        void Update(T entity);

        void Delete(T entity);

        IQueryable<T> Query();
    }
}
