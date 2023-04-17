using Oracle.ManagedDataAccess.Client;
using System;
using System.Threading.Tasks;

namespace Lkq.Data.PGWTruckload.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<TEntity> Repository<TEntity>() where TEntity : class;
        /// <summary>
        /// Complete method 
        /// </summary>
        /// <returns></returns>
        int Complete();

        void StartTransaction();
        void EndTransaction();
        void RollBackTransaction();
        Task<bool> ExecuteStoredProcedure(string sqlQuery, OracleParameter[] input);
        Task<long> GetSequenceNextValue(string sqlQuery, OracleParameter input);
        Task<string> GetSequenceNextStringValue(string sqlQuery, OracleParameter parameter);
    }
}
