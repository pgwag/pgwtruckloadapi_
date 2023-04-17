using Lkq.Data.PGWTruckload.Interfaces;
using Microsoft.ApplicationInsights;
using Newtonsoft.Json;
using StackExchange.Redis;
using System;
using System.Threading.Tasks;

namespace Lkq.Data.PGWTruckload
{
    public class RedisCacheService : ICacheService
    {
        private static StackExchange.Redis.IDatabase _cache;
        private static Lazy<ConnectionMultiplexer> _connection;

        public RedisCacheService()
        {
            var connectionString = "B2BAZRNCREDIS01.redis.cache.windows.net:6380,password=REDACTED,ssl=True,abortConnect=False,defaultDatabase=3";
            var options = ConfigurationOptions.Parse(connectionString);

            var deltaBackOffInMilliseconds = TimeSpan.FromSeconds(5).Milliseconds;
            var maxDeltaBackOffInMilliseconds = TimeSpan.FromSeconds(20).Milliseconds;
            options.ConnectRetry = 3;
            options.ReconnectRetryPolicy = new ExponentialRetry(deltaBackOffInMilliseconds, maxDeltaBackOffInMilliseconds);
            options.ConnectTimeout = 5000;

            _connection = _connection ?? new Lazy<ConnectionMultiplexer>(() => ConnectionMultiplexer.Connect(options));
            var redis = _connection.Value;
            _cache = redis.GetDatabase();
        }

        public bool TryGetValue<T>(string key, out T value)
        {
            try
            {
                RedisValue data = _cache.StringGet(key);
                if (data.IsNullOrEmpty)
                {
                    value = default(T);
                    return false;
                }

                value = JsonConvert.DeserializeObject<T>(data);
                return true;
            }
            catch (Exception ex)
            {
                if (ex is RedisConnectionException || ex is RedisTimeoutException)
                {
                    new TelemetryClient().TrackEvent("Redis failure, silently falling back to uncached");
                    value = default(T);
                    return false;
                }

                throw;
            }
        }

        public void Set(string key, object data, int? cacheTime)
        {
            Task.Factory.StartNew(() => _cache.StringSet(key, Serialize(data), new TimeSpan(0, 0, cacheTime ?? 3600)));
        }

        public void Remove(string key)
        {
            _cache.KeyDelete(key);
        }

        private static string Serialize(object o)
        {
            return o == null
                ? null
                : JsonConvert.SerializeObject(o);
        }
    }
}
