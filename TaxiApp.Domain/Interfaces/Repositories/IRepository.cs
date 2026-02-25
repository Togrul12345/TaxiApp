using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxiApp.Domain.Interfaces.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<T> GetByIdAsync(Guid id);
        Task Create(T entity);
        Task Update(T entity);
        Task Delete(T entity);
        Task<List<T>> GetAllAsync();

    }
}
