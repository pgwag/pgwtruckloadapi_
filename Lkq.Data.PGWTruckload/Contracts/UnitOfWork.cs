using Lkq.Data.PGWTruckload.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections;
using System.Threading.Tasks;

namespace Lkq.Data.PGWTruckload.Contracts
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly PgwDbContext _DbContext;
        private Hashtable repositories;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger _logger;

        public UnitOfWork(PgwDbContext context, IHttpContextAccessor httpContextAccessor, ILogger<UnitOfWork> logger)
        {
            this._DbContext = context;
            this._httpContextAccessor = httpContextAccessor;
            this._logger = logger;
        }
        public int Complete()
        {
            var Request = _httpContextAccessor.HttpContext.Request;
            //var tokenString = Request.Headers["Authorization"].Count > 0 ? Request.Headers["Authorization"][0] : null;
            //var jwtEncodedString = tokenString.Substring(7);
            //var token = new JwtSecurityToken(jwtEncodedString: jwtEncodedString);
            return _DbContext.SaveChanges();
        }

        public IRepository<TEntity> Repository<TEntity>() where TEntity : class
        {
            if (repositories == null)
                repositories = new Hashtable();

            var type = typeof(TEntity).Name;

            if (!repositories.ContainsKey(type))
            {
                var repositoryType = typeof(Repository<>);

                var repositoryInstance =
                    Activator.CreateInstance(repositoryType
                        .MakeGenericType(typeof(TEntity)), _DbContext);

                repositories.Add(type, repositoryInstance);
            }

            return (IRepository<TEntity>)repositories[type];
        }

        public async void StartTransaction()
        {
            await _DbContext.Database.BeginTransactionAsync();
        }
        public async void EndTransaction()
        {
            await _DbContext.Database.CommitTransactionAsync();
        }
        public async void RollBackTransaction()
        {
            await _DbContext.Database.RollbackTransactionAsync();
        }

        public void Dispose()
        {
            _DbContext.Dispose();
        }
        public async Task<bool> ExecuteStoredProcedure(string sqlQuery, OracleParameter[] input)
        {
            _logger.LogInformation(sqlQuery);
            var res = await _DbContext.Database.ExecuteSqlRawAsync(sqlQuery, input);
            return true;
        }

        public async Task<long> GetSequenceNextValue(string sqlQuery, OracleParameter parameter)
        {
            var res = await _DbContext.Database.ExecuteSqlRawAsync(sqlQuery, parameter);
            return Convert.ToInt64(parameter.Value.ToString());
        }

        public async Task<string> GetSequenceNextStringValue(string sqlQuery, OracleParameter parameter)
        {
            var res = await _DbContext.Database.ExecuteSqlRawAsync(sqlQuery, parameter);
            return parameter.Value.ToString();
        }
    }
}
