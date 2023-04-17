using Lkq.Data.PGWTruckload.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;

namespace Lkq.Data.PGWTruckload.Contracts
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
    {
        private readonly PgwDbContext _DbContext;
        private readonly DbSet<TEntity> _DbSet;

        public Repository(PgwDbContext context)
        {
            this._DbContext = context;
            this._DbSet = this._DbContext.Set<TEntity>();
        }

        public void Add(TEntity entity)
        {
            this._DbSet.Add(entity);
        }

        public async Task AddAsync(TEntity entity)
        {
            _DbContext.Set<TEntity>().Add(entity);
            await _DbContext.SaveChangesAsync();
        }

        public void AddRange(IEnumerable<TEntity> entities)
        {
            _DbContext.Set<TEntity>().AddRange(entities);
        }

        public async Task AddRangeAsync(IEnumerable<TEntity> entities)
        {
            _DbContext.Set<TEntity>().AddRange(entities);
            await _DbContext.SaveChangesAsync();
        }

        public bool Contains(Expression<Func<TEntity, bool>> predicate)
        {
            return Count(predicate) > 0 ? true : false;
        }

        public int Count(Expression<Func<TEntity, bool>> predicate)
        {
            return _DbContext.Set<TEntity>().Where(predicate).Count();
        }

        public void Delete(TEntity entity)
        {
            this._DbSet.Remove(entity);
        }

        public async Task DeleteRangeAsync(IEnumerable<TEntity> entity)
        {
            this._DbSet.RemoveRange(entity);
            await _DbContext.SaveChangesAsync();
        }

        public IEnumerable<TEntity> GetAll()
        {
            return this._DbSet;
            //return await this._DbContext.Set<TEntity>().ToListAsync();
        }

        public async void BeginTransaction()
        {
            await _DbContext.Database.BeginTransactionAsync();
        }

        public async void RollBack()
        {
            await _DbContext.Database.RollbackTransactionAsync();
        }

        public async void Commit()
        {
            await _DbContext.Database.CommitTransactionAsync();
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            return await this._DbContext.Set<TEntity>().ToListAsync();
        }

        public IEnumerable<TEntity> FindAll(Expression<Func<TEntity, bool>> match)
        {
            return _DbContext.Set<TEntity>().Where(match).ToList();
        }

        public async Task<IEnumerable<TEntity>> FindAllAsync()
        {
            return await _DbContext.Set<TEntity>().ToListAsync();
        }

        public async Task<TEntity> FindByIdAsync(int id)
        {
            return await _DbContext.Set<TEntity>().FindAsync(id);
        }

        public async Task UpdateRangeAsync(IEnumerable<TEntity> entities)
        {
            _DbContext.UpdateRange(entities);
            await _DbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<TEntity>> FindAllAsync(Expression<Func<TEntity, bool>> match)
        {
            return await _DbContext.Set<TEntity>().Where(match).ToListAsync();
        }

        public TEntity GetById(int Id)
        {
            return this._DbSet.Find(Id);
        }
        public async Task<TEntity> GetByIdAsync(int Id)
        {
            return await this._DbSet.FindAsync(Id);
        }
        public async Task<TEntity> GetByIdAsync(long Id)
        {
            return await this._DbSet.FindAsync(Id);
        }

        public async Task<TEntity> GetByTrackIdAsync(Expression<Func<TEntity, bool>> match)
        {
            return await this._DbSet.AsNoTracking().FirstOrDefaultAsync(match);
        }

        public async Task<IEnumerable<TEntity>> GetAllByTrackIdAsync(Expression<Func<TEntity, bool>> match)
        {
            return await this._DbSet.AsNoTracking().Where(match).ToListAsync();
        }

        public async Task<TEntity> GetByLoadIdAsync(int Id)
        {
            return await this._DbSet.FindAsync(Id);
        }

        public async Task<TEntity> GetByIdAsync(string name)
        {
            return await this._DbSet.FindAsync(name);
        }

        public void Update(TEntity entity)
        {
            this._DbContext.Attach(entity);
            this._DbContext.Entry(entity).State = EntityState.Modified;
        }

        public async Task UpdateAsync(TEntity entity)
        {
            _DbContext.Update<TEntity>(entity);
            await _DbContext.SaveChangesAsync();
        }

        public void Remove(TEntity entity)
        {
            _DbContext.Set<TEntity>().Remove(entity);
        }

        public void RemoveRange(IEnumerable<TEntity> entities)
        {
            _DbContext.Set<TEntity>().RemoveRange(entities);
        }

        public async Task RemoveAsync(TEntity entity)
        {
            _DbContext.Set<TEntity>().Remove(entity);
            await _DbContext.SaveChangesAsync();
        }

        public async Task RemoveRangeAsync(IEnumerable<TEntity> entities)
        {
            _DbContext.Set<TEntity>().RemoveRange(entities);
            await _DbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<TType>> FindAllAsync<TType>(Expression<Func<TEntity, bool>> match, Expression<Func<TEntity, TType>> select)
        {
            return await _DbContext.Set<TEntity>().Where(match).Select(select).ToListAsync();
        }

        public TEntity FindById(int id)
        {
            return _DbContext.Set<TEntity>().Find(id);
        }

        public async Task<TType> GetMaxValue<TType>(Expression<Func<TEntity, TType>> select)
        {
            return _DbContext.Set<TEntity>().Select(select).Max();
        }

        public async Task<TType> GetMaxValue<TType>(Expression<Func<TEntity, bool>> match, Expression<Func<TEntity, TType>> select)
        {
            return _DbContext.Set<TEntity>().Where(match).Select(select).DefaultIfEmpty().Max();
        }

        private TEntity UpdatedEntity(TEntity CurrentValue)
        {
            var keyName = _DbContext.Model.FindEntityType(typeof(TEntity)).FindPrimaryKey().Properties
                            .Select(x => x.Name).ToList();
            TEntity orignalValue = null;
            if (keyName.Count > 2)
            {
                orignalValue = _DbContext.Find<TEntity>(CurrentValue.GetType().GetProperty(keyName[0]).GetValue(CurrentValue, null),
                    CurrentValue.GetType().GetProperty(keyName[1]).GetValue(CurrentValue, null), CurrentValue.GetType().GetProperty(keyName[2]).GetValue(CurrentValue, null));
            }
            else if (keyName.Count > 1)
            {
                orignalValue = _DbContext.Find<TEntity>(CurrentValue.GetType().GetProperty(keyName[0]).GetValue(CurrentValue, null), CurrentValue.GetType().GetProperty(keyName[1]).GetValue(CurrentValue, null));
            }
            else
            {
                orignalValue = _DbContext.Find<TEntity>(CurrentValue.GetType().GetProperty(keyName[0]).GetValue(CurrentValue, null));
            }

            if (orignalValue != null)
            {
                //_DbContext.Attach(orignalValue);
                Type myType = orignalValue.GetType();
                IList<PropertyInfo> props = new List<PropertyInfo>(myType.GetProperties());

                foreach (PropertyInfo prop in props)
                {
                    object propValue = prop.GetValue(orignalValue, null);
                    var currentValue = CurrentValue.GetType().GetProperty(prop.Name).GetValue(CurrentValue, null);
                    if (propValue?.ToString() != currentValue?.ToString())
                    {
                        prop.SetValue(orignalValue, currentValue, null);
                    }
                }
                return orignalValue;
            }
            return CurrentValue;
        }
    }
}