using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaxiApp.Domain.Interfaces.Repositories;
using TaxiApp.Persistence.Context;

namespace TaxiApp.Persistence.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {private readonly AppDbContext _context;

        public Repository(AppDbContext context)
        {
            _context = context;
        }

        public async Task Create(T entity)
        {
            _context.Set<T>().Add(entity);
             await _context.SaveChangesAsync();
        }

        public async Task Delete(T entity)
        {
           _context.Set<T>().Remove(entity);
           await _context.SaveChangesAsync();
        }

        public async Task<List<T>> GetAllAsync()
        {
           return await _context.Set<T>().ToListAsync();
        }

        public async Task<T?> GetByIdAsync(Guid id)
        {
            return await _context.Set<T>().FindAsync(id);
        }

        public async Task Update(T entity)
        {
           _context.Set<T>().Update(entity);
           await _context.SaveChangesAsync();
        }
    }
}
