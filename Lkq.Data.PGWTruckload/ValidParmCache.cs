using Lkq.Data.PGWTruckload.Interfaces;
using Lkq.Models.PGWTruckload;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Lkq.Data.PGWTruckload
{
    public interface IValidParmCache
    {
        Task<IReadOnlyList<ValidParm>> GetAllAsync();
    }

    // VALID_PARM is a small lookup table that this API only reads. It used to be reloaded from Oracle
    // dozens of times per request; now it is loaded once and kept in memory for a few minutes.
    // Changes made directly in the database show up within CacheDuration.
    public class ValidParmCache : IValidParmCache
    {
        private const string CacheKey = "ValidParm:all";
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

        private readonly IMemoryCache _cache;
        private readonly IUnitOfWork _unitOfWork;

        public ValidParmCache(IMemoryCache cache, IUnitOfWork unitOfWork)
        {
            _cache = cache;
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<ValidParm>> GetAllAsync()
        {
            if (_cache.TryGetValue(CacheKey, out IReadOnlyList<ValidParm> cached))
                return cached;

            var rows = (await _unitOfWork.Repository<ValidParm>().FindAllAsync()).ToList().AsReadOnly();
            _cache.Set(CacheKey, (IReadOnlyList<ValidParm>)rows, CacheDuration);
            return rows;
        }
    }
}
