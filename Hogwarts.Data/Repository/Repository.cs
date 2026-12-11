using Hogwarts.Data.Context;
using Hogwarts.Domain.Entities;
using Hogwarts.Domain.Interfaces.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace Hogwarts.Data.Repository
{
    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        protected readonly MyContext _myContext;
        private readonly DbSet<T> _dbSet;

        public Repository(MyContext myContext)
        {
            _myContext = myContext;
            _dbSet = _myContext.Set<T>();
        }

        public async Task<T> InsertAsync(T item)
        {
            if (item.id == Guid.Empty)
            {
                item.id = Guid.NewGuid();
            }

            _dbSet.Add(item);
            await _myContext.SaveChangesAsync();
            return item;
        }

        public async Task<T> UpdateAsync(T item)
        {
            var result = await _dbSet.SingleOrDefaultAsync(p => p.id.Equals(item.id));

            if (result == null)
            {
                return null;
            }

            _myContext.Entry(result).CurrentValues.SetValues(item);
            await _myContext.SaveChangesAsync();
            return result;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var result = await _dbSet.SingleOrDefaultAsync(p => p.id.Equals(id));

            if (result == null)
            {
                return false;
            }

            _dbSet.Remove(result);
            await _myContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistAsync(Guid id)
        {
            return await _dbSet.AnyAsync(p => p.id.Equals(id));
        }

        public async Task<T> SelectAsync(Guid id)
        {
            return await _dbSet.AsNoTracking().SingleOrDefaultAsync(p => p.id.Equals(id));
        }
    }
}
