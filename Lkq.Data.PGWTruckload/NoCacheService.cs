using Lkq.Data.PGWTruckload.Interfaces;

namespace Lkq.Data.PGWTruckload
{
    // Redis is not used by this application, so this cache never stores anything:
    // every lookup is a miss. This keeps the same behaviour the app had when Redis was
    // unreachable: order lists are not filtered by cached permissions, and audit rows
    // record user id "0".
    public class NoCacheService : ICacheService
    {
        public bool TryGetValue<T>(string key, out T value)
        {
            value = default;
            return false;
        }

        public void Set(string key, object data, int? cacheTime = null)
        {
        }

        public void Remove(string key)
        {
        }
    }
}
