using Microsoft.EntityFrameworkCore;
using Sıralı6.Application.Interfaces;
using Sıralı6.Persistance.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Persistance.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly Sıralı6Context _sıralı6Context;

        public Repository(Sıralı6Context sıralı6Context)
        {
            _sıralı6Context = sıralı6Context;
        }

        public async Task CreateAsync(T entity)
        {
            _sıralı6Context.Set<T>().Add(entity);
            await _sıralı6Context.SaveChangesAsync();
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _sıralı6Context.Set<T>().ToListAsync();
        }

        public async Task<T?> GetByFilterAsync(Expression<Func<T, bool>> filter)
        {
            return await _sıralı6Context.Set<T>().SingleOrDefaultAsync(filter);
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _sıralı6Context.Set<T>().FindAsync(id);
        }

        public async Task RemoveAsync(T entity)
        {
            _sıralı6Context.Set<T>().Remove(entity);
            await _sıralı6Context.SaveChangesAsync();
        }

        public async Task UpdateAsync(T entity)
        {
            _sıralı6Context.Set<T>().Update(entity);
            await _sıralı6Context.SaveChangesAsync();
        }
    }
}
