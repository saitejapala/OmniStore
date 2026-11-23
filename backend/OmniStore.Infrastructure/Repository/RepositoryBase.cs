using Microsoft.EntityFrameworkCore;
using OmniStore.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace OmniStore.Infrastructure.Interfaces
{
    public class RepositoryBase<T> : IRepositoryBase<T> where T : class
    {
        private readonly OmniStoreDbContext  _dbContext;
        public RepositoryBase(OmniStoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        #region Async
        public async Task<T> AddAsync(T AddData)
        {
            await _dbContext.Set<T>().AddAsync(AddData);
            await _dbContext.SaveChangesAsync();
            return AddData;
        }

        public async Task DeleteAsync(int deleteId)
        {
            var deleteData = await _dbContext.Set<T>().FindAsync(deleteId);
            if (deleteData != null)
            {
                _dbContext.Set<T>().Remove(deleteData);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task<T?> FindValueAsync(int FindId)
        {
            return await _dbContext.Set<T>().FindAsync(FindId);
        }

        public async Task<IEnumerable<T>> GetValuesAsync()
        {
            return await _dbContext.Set<T>().ToListAsync() ?? [];
        }

        public async Task<IEnumerable<T>> GetAllByIdAsync(Expression<Func<T, bool>> condition)
        {
            return await _dbContext.Set<T>().Where(condition).ToListAsync();
        }
        public async Task<T?> GetAsync(Expression<Func<T, bool>> condition)
        {
            return await _dbContext.Set<T>().FirstOrDefaultAsync(condition);
        }

        public async Task UpdateAsync(T UpdateData)
        {
            _dbContext.Set<T>().Update(UpdateData);
            await _dbContext.SaveChangesAsync();
        }
        #endregion
        #region Non Async

        public IEnumerable<T> GetValues()
        {
            return _dbContext.Set<T>().ToList() ?? [];
        }

        public T? FindValue(int id)
        {
            return _dbContext.Set<T>().Find(id);
        }

        public T Add(T data)
        {
            _dbContext.Set<T>().Add(data);
            _dbContext.SaveChanges();
            return data;
        }

        public void Update(T data)
        {
            _dbContext.Set<T>().Update(data);
            _dbContext.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = _dbContext.Set<T>().Find(id);
            if (data != null)
            {
                _dbContext.Set<T>().Remove(data);
                _dbContext.SaveChanges();
            }
        }

        public IEnumerable<T> GetAllById(Expression<Func<T, bool>> condition)
        {
            return _dbContext.Set<T>().Where(condition).ToList() ?? [];
        }

        public T? Get(Expression<Func<T, bool>> condition)
        {
            return _dbContext.Set<T>().FirstOrDefault(condition);
        }
        public  IQueryable<T> GetAsIQueryable(Expression<Func<T, bool>> condition, bool isAsNoTracking = true)
        {
            var query = _dbContext.Set<T>().Where(condition);
            if (isAsNoTracking)
            {
                query = query.AsNoTracking();
            }
            return query;
        }
        #endregion

    }
}
