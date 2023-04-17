using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Lkq.Data.PGWTruckload.Interfaces
{
    public interface IRepository<TEntity> where TEntity : class
    {
        IEnumerable<TEntity> GetAll();

        Task<IEnumerable<TEntity>> GetAllAsync();

        Task<IEnumerable<TEntity>> FindAllAsync(Expression<Func<TEntity, bool>> match);

        TEntity GetById(int Id);

        Task<TEntity> GetByIdAsync(long Id);
        Task<TEntity> GetByIdAsync(int Id);

        Task<TEntity> GetByLoadIdAsync(int Id);

        Task<TEntity> GetByIdAsync(string Id);

        Task<IEnumerable<TEntity>> FindAllAsync();

        Task<TEntity> GetByTrackIdAsync(Expression<Func<TEntity, bool>> match);

        Task<IEnumerable<TEntity>> GetAllByTrackIdAsync(Expression<Func<TEntity, bool>> match);

        void Add(TEntity entity);

        Task AddAsync(TEntity entity);

        /// <summary>
        /// Add multiple records
        /// </summary>
        /// <param name="entities"></param>
        void AddRange(IEnumerable<TEntity> entities);

        Task AddRangeAsync(IEnumerable<TEntity> entities);

        void Update(TEntity entity);

        IEnumerable<TEntity> FindAll(Expression<Func<TEntity, bool>> match);

        Task<IEnumerable<TType>> FindAllAsync<TType>(Expression<Func<TEntity, bool>> match, Expression<Func<TEntity, TType>> select);

        Task UpdateAsync(TEntity entity);

        void Delete(TEntity entity);

        Task RemoveAsync(TEntity entity);

        Task<TType> GetMaxValue<TType>(Expression<Func<TEntity, TType>> select);

        Task<TType> GetMaxValue<TType>(Expression<Func<TEntity, bool>> match, Expression<Func<TEntity, TType>> select);

        Task UpdateRangeAsync(IEnumerable<TEntity> entities);

        Task DeleteRangeAsync(IEnumerable<TEntity> entity);

        void BeginTransaction();

        void RollBack();

        void Commit();
    }
}