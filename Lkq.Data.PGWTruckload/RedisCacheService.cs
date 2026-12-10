using Lkq.Data.PGWTruckload.Interfaces;
using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.Extensibility;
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
            var connectionString = Environment.GetEnvironmentVariable("REDIS_CONNECTION_STRING");
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Set the REDIS_CONNECTION_STRING environment variable.");
            }
            var options = ConfigurationOptions.Parse(connectionString);

            var deltaBackOffInMilliseconds = (int)TimeSpan.FromSeconds(5).TotalMilliseconds;
            var maxDeltaBackOffInMilliseconds = (int)TimeSpan.FromSeconds(20).TotalMilliseconds;
            options.ConnectRetry = 3;
            options.ReconnectRetryPolicy = new ExponentialRetry(deltaBackOffInMilliseconds, maxDeltaBackOffInMilliseconds);
            options.ConnectTimeout = 5000;

            try
            {
                _connection = _connection ?? new Lazy<ConnectionMultiplexer>(() => ConnectionMultiplexer.Connect(options));
                var redis = _connection.Value;
                _cache = redis.GetDatabase();
            }
            catch (RedisException)
            {
                // Redis is optional; requests can proceed without a cache.
                LogRedisFailure();
            }
        }

        public bool TryGetValue<T>(string key, out T value)
        {
            value = default(T);
            var cache = _cache;
            if (cache == null || !cache.IsConnected(key))
            {
                return false;
            }

            try
            {
                RedisValue data = cache.StringGet(key);
                if (data.IsNullOrEmpty)
                {
                    value = default(T);
                    return false;
                }

                value = JsonConvert.DeserializeObject<T>(data);
                return true;
            }
            catch (RedisException)
            {
                LogRedisFailure();
                return false;
            }
        }

        public void Set(string key, object data, int? cacheTime)
        {
            var cache = _cache;
            if (cache == null || !cache.IsConnected(key))
            {
                return;
            }

            // Serialize before starting background work so programming errors
            // are still visible to the caller.
            var serializedData = Serialize(data);
            _ = SetSafelyAsync(cache, key, serializedData, TimeSpan.FromSeconds(cacheTime ?? 3600));
        }

        private static async Task SetSafelyAsync(IDatabase cache, string key, string data, TimeSpan expiry)
        {
            try
            {
                await cache.StringSetAsync(key, data, expiry).ConfigureAwait(false);
            }
            catch (RedisException)
            {
                LogRedisFailure();
            }
        }

        public void Remove(string key)
        {
            var cache = _cache;
            if (cache == null || !cache.IsConnected(key))
            {
                return;
            }

            try
            {
                cache.KeyDelete(key);
            }
            catch (RedisException)
            {
                LogRedisFailure();
            }
        }

        private static void LogRedisFailure()
        {
            try
            {
                new TelemetryClient(TelemetryConfiguration.CreateDefault())
                    .TrackEvent("Redis failure, silently falling back to uncached");
            }
            catch (Exception)
            {
                // Telemetry must not prevent the application from proceeding.
            }
        }

        private static string Serialize(object o)
        {
            return o == null
                ? null
                : JsonConvert.SerializeObject(o);
        }
    }
}
