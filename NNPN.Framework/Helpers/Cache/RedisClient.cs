using Newtonsoft.Json;
using NNPN.Framework.Helpers.Cache;
using StackExchange.Redis;

namespace NNPN.BookingFit.Business
{
    public interface IRedisClient
    {
        Task<bool> WriteKeyDays<T>(string key, T value, double days);
        Task<T> ReadKey<T>(string key);
        Task<bool> DeleteKey(string key);
        Task<T> GetDataWithCache<T>(Func<Task<T>> getDataFunc, string cacheKey, bool isForceReload, double cacheDurationInDays = 1);
        Task<bool> WriteKeyStringDb<T>(CacheConstantModel cache, string id, T value);
        Task<T> ReadKeyStringDb<T>(CacheConstantModel cache, string id);
        Task<bool> DeleteKeyDb(CacheConstantModel cache, string id);
    }
    public class RedisClient : IRedisClient
    {
        private readonly IConnectionMultiplexer _redis;

        public RedisClient(IConnectionMultiplexer redis)
        {
            _redis = redis;
        }

        public async Task<bool> WriteKeyDays<T>(string key, T value, double days)
        {
            var db = _redis.GetDatabase();
            string jsonValue = JsonConvert.SerializeObject(value);
            return db.StringSet(key, jsonValue, TimeSpan.FromDays(days));
        }

        public async Task<T> ReadKey<T>(string key)
        {
            var db = _redis.GetDatabase();
            string jsonValue = db.StringGet(key);
            if (string.IsNullOrEmpty(jsonValue))
            {
                return default(T);
            }
            return JsonConvert.DeserializeObject<T>(jsonValue);
        }
        public async Task<bool> DeleteKey(string key)
        {
            var db = _redis.GetDatabase();
            return await db.KeyDeleteAsync(key);
        }
        public async Task<T> GetDataWithCache<T>(Func<Task<T>> getDataFunc, string cacheKey, bool isForceReload, double cacheDurationInDays = 1)
        {
            if (isForceReload)
            {
                var data = await getDataFunc();
                await WriteKeyDays<T>(cacheKey, data, cacheDurationInDays);
                return data;
            }
            else
            {
                var cachedData = await ReadKey<T>(cacheKey);
                if (cachedData == null || cachedData.Equals(default(T)))
                {
                    var data = await getDataFunc();
                    await WriteKeyDays(cacheKey, data, cacheDurationInDays);
                    return data;
                }
                return cachedData;
            }
        }

        public async Task<bool> WriteKeyStringDb<T>(CacheConstantModel cache, string id, T value)
        {
            var redis = _redis.GetDatabase(db: cache.CacheDB);
            string jsonValue = JsonConvert.SerializeObject(value);
            return redis.StringSet(cache.Key + id, jsonValue, TimeSpan.FromSeconds(cache.ExpireTime));
        }
        public async Task<T> ReadKeyStringDb<T>(CacheConstantModel cache, string id)
        {
            var redis = _redis.GetDatabase(db: cache.CacheDB);
            string jsonValue = redis.StringGet(cache.Key + id);
            if (string.IsNullOrEmpty(jsonValue))
            {
                return default(T);
            }
            return JsonConvert.DeserializeObject<T>(jsonValue);
        }
        public async Task<bool> DeleteKeyDb(CacheConstantModel cache, string id)
        {
            var redis = _redis.GetDatabase(db: cache.CacheDB);
            return await redis.KeyDeleteAsync(cache.Key + id);
        }
    }
}