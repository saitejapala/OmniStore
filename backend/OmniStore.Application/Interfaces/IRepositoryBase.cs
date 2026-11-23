using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
namespace OmniStore.Application.Interfaces
{
    public interface IRepositoryBase<T> where T : class
    {
        #region Async
        Task<IEnumerable<T>> GetValuesAsync();
        Task<T?> FindValueAsync(int id);
        Task<T> AddAsync(T data);
        Task UpdateAsync(T data);
        Task DeleteAsync(int id);
        Task<IEnumerable<T>> GetAllByIdAsync(Expression<Func<T, bool>> condition);
        Task<T?> GetAsync(Expression<Func<T, bool>> condition);
        #endregion

        #region Non Async
        IEnumerable<T> GetValues();
        T? FindValue(int id);
        T Add(T data);
        void Update(T data);
        void Delete(int id);
        IEnumerable<T> GetAllById(Expression<Func<T, bool>> condition);
        T? Get(Expression<Func<T, bool>> condition);
        IQueryable<T> GetAsIQueryable(Expression<Func<T, bool>> condition, bool isAsNoTracking = true);

        #endregion
    }
}
