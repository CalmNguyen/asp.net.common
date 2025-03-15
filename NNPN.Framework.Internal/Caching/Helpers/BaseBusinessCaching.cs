//using NNPN.Framework.Client.Serializer;
using Newtonsoft.Json;
using NNPN.Framework.Helpers;
using NNPN.Framework.Internal.Caching.Redis;
using NNPN.Framework.Logging;
using System.Collections;
using System.Reflection;

namespace NNPN.Framework.Internal.Caching.Helpers
{
    public class BaseBusinessCaching
    {
        public readonly bool IsRedisClientEnable = Convert.ToBoolean(AppHelpers.GetAppSetting(RedisConfig.ClientEnable)); // Bat tat reids

        /// <summary>
        /// Prefix for cache: Ex: NNPN_<keycache>
        /// </summary>
        /// <value>
        /// The cache name prefix.
        /// </value>
        /// <created>06/21/2015 2:31 PM</created>
        protected string CacheNamePrefix { get; set; }

        protected string CacheNamePrefixFull
        {
            get
            {
                return GetCacheSectionPrefix(CacheNamePrefix);
            }
        }

        protected string GetCacheSectionPrefix(string prefixSection)
        {
            string cachePrefix = AppHelpers.GetAppSetting(RedisConfig.ClientCachePrefix);
            return string.Concat(cachePrefix, prefixSection);
        }

        protected int VirtualOrderRedisDbIndex { get; set; }

        /// <summary>
        /// Gets the data with caching day. (Default 1 day)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="paramObj">The parameter object.</param>
        /// <param name="cachingKey">The caching key.</param>
        /// <param name="InvokeMethod">The invoke method.</param>
        /// <returns></returns>
        /// <author>anhnguyen</author>
        /// <created>19/11/2015 14:28 PM</created>
        protected T GetDataWithCachingDay<T>(object[] paramObj, string cachingKey, Func<object[], T> InvokeMethod) where T : new()
        {
            return GetDataWithCaching<T>(paramObj, cachingKey, InvokeMethod, day: RedisReadClient.RedisReadClientExpiresTimeDay);
        }

        protected T GetDataWithCachingMinute<T>(object[] paramObj, string cachingKey, Func<object[], T> InvokeMethod) where T : new()
        {
            return GetDataWithCaching<T>(paramObj, cachingKey, InvokeMethod, minute: RedisReadClient.RedisReadClientExpiresTimeMinute);
        }

        /// <summary>
        /// Gets the data with caching. (Default 60 minutes)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="paramObj">The parameter object.</param>
        /// <param name="cachingKey">The caching key.</param>
        /// <param name="InvokeMethod">The invoke method.</param>
        /// <param name="minute">The minute.</param>
        /// <param name="day">The day.</param>
        /// <returns></returns>
        /// <author>anhnguyen</author>
        /// <created>19/11/2015 14:28 PM</created>
        protected T GetDataWithCaching<T>(object[] paramObj, string cachingKey, Func<object[], T> InvokeMethod, long minute = 0, long day = 0) where T : new()
        {
            T objResult = new T();

            try
            {
                string key = CachingHelpers.GenerateCachingKey(paramObj, GetCacheSectionPrefix(CacheNamePrefix) + cachingKey);

                var dataCache = IsRedisClientEnable ? RedisReadClient.GetKeyAsStrings(key) : null;
                if (dataCache != null)
                {
                    objResult = JsonConvert.DeserializeObject<T>(dataCache);
                }
                else
                {
                    objResult = InvokeMethod(paramObj);
                    if (IsRedisClientEnable)
                    {
                        if (objResult != null && (!ListHelpers.IsList<T>(objResult) || (ListHelpers.IsList<T>(objResult) && (objResult as IList).Count > 0)))
                        {
                            if (minute > 0 && day == 0)
                            {
                                WriteKeyMinutes(key, objResult, minute);
                            }
                            else if (day > 0 && minute == 0)
                            {
                                WriteKeyDays(key, objResult, minute);
                            }
                            else
                            {
                                WriteKey(key, objResult); // Mặc định 60 phút
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                objResult = InvokeMethod(paramObj);
                CommonLogger.WriteLog(ex, SystemLogSource.RedisCaching);
            }

            return objResult;
        }

        protected async Task<T> GetDataWithCachingAsync<T>(string cachingKey, Func<Task<T>> InvokeMethod, long minute = 0L, long day = 0L) where T : new()
        {
            T objResult = new T();
            try
            {
                var dataCache = RedisReadClient.GetKeyAsStrings(cachingKey);
                if (dataCache != null)
                {
                    objResult = JsonConvert.DeserializeObject<T>(dataCache);
                }
                else
                {
                    objResult = await InvokeMethod();
                    if (objResult != null && (!ListHelpers.IsList<T>(objResult) || (ListHelpers.IsList<T>(objResult) && (objResult as IList).Count > 0)))
                    {
                        if (minute > 0 && day == 0)
                        {
                            WriteKeyMinutes(cachingKey, objResult, (double)minute);
                        }
                        else if (day > 0 && minute == 0)
                        {
                            WriteKeyDays(cachingKey, objResult, (double)day);
                        }
                        else
                        {
                            WriteKey(cachingKey, objResult);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                objResult = await InvokeMethod();
                CommonLogger.WriteLog(ex, SystemLogSource.RedisCaching);
            }
            return objResult;
        }

        protected async Task<T> GetDataWithCachingDayAsync<T>(string cachingKey, Func<Task<T>> InvokeMethod) where T : new()
        {
            return await GetDataWithCachingAsync(cachingKey, InvokeMethod, 0L, RedisReadClient.RedisReadClientExpiresTimeDay);
        }

        protected async Task<T> GetDataWithCachingMinuteAsync<T>(string cachingKey, Func<Task<T>> InvokeMethod) where T : new()
        {
            return await GetDataWithCachingAsync(cachingKey, InvokeMethod, RedisReadClient.RedisReadClientExpiresTimeMinute, 0L);
        }

        protected async Task<T> GetDataWithCachingAsync<T>(object[] paramObj, string cachingKey, Func<object[], Task<T>> InvokeMethod, long minute = 0L, long day = 0L) where T : new()
        {
            T objResult = new T();
            try
            {
                string key = CachingHelpers.GenerateCachingKey(paramObj, cachingKey);
                var dataCache = RedisReadClient.GetKeyAsStrings(key);
                if (dataCache != null)
                {
                    objResult = JsonConvert.DeserializeObject<T>(dataCache);
                }
                else
                {
                    objResult = await InvokeMethod(paramObj);
                    if (objResult != null && (!ListHelpers.IsList<T>(objResult) || (ListHelpers.IsList<T>(objResult) && (objResult as IList).Count > 0)))
                    {
                        if (minute > 0 && day == 0)
                        {
                            WriteKeyMinutes(key, objResult, (double)minute);
                        }
                        else if (day > 0 && minute == 0)
                        {
                            WriteKeyDays(key, objResult, (double)day);
                        }
                        else
                        {
                            WriteKey(key, objResult);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                objResult = await InvokeMethod(paramObj);
                CommonLogger.WriteLog(ex, SystemLogSource.RedisCaching);
            }
            return objResult;
        }

        protected async Task<T> GetDataWithCachingDayAsync<T>(object[] paramObj, string cachingKey, Func<object[], Task<T>> InvokeMethod) where T : new()
        {
            return await GetDataWithCachingAsync(paramObj, cachingKey, InvokeMethod, 0L, RedisReadClient.RedisReadClientExpiresTimeDay);
        }

        protected async Task<T> GetDataWithCachingMinuteAsync<T>(object[] paramObj, string cachingKey, Func<object[], Task<T>> InvokeMethod) where T : new()
        {
            return await GetDataWithCachingAsync(paramObj, cachingKey, InvokeMethod, RedisReadClient.RedisReadClientExpiresTimeMinute, 0L);
        }

        protected async Task<T> GetDataWithCachingAsync<T>(object paramObj, string cachingKey, Func<object, Task<T>> InvokeMethod, long minute = 0L, long day = 0L) where T : new()
        {
            T objResult = new T();
            try
            {
                string key = CachingHelpers.GenerateCachingKeyFromObject(paramObj, cachingKey);
                var dataCache = RedisReadClient.GetKeyAsStrings(key);
                if (dataCache != null)
                {
                    objResult = JsonConvert.DeserializeObject<T>(dataCache);
                }
                else
                {
                    objResult = await InvokeMethod(paramObj);
                    if (objResult != null && (!ListHelpers.IsList<T>(objResult) || (ListHelpers.IsList<T>(objResult) && (objResult as IList).Count > 0)))
                    {
                        if (minute > 0 && day == 0)
                        {
                            WriteKeyMinutes(key, objResult, (double)minute);
                        }
                        else if (day > 0 && minute == 0)
                        {
                            WriteKeyDays(key, objResult, (double)day);
                        }
                        else
                        {
                            WriteKey(key, objResult);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                objResult = await InvokeMethod(paramObj);
                CommonLogger.WriteLog(ex, SystemLogSource.RedisCaching);
            }
            return objResult;
        }

        protected async Task<T> GetDataWithCachingDayAsync<T>(object paramObj, string cachingKey, Func<object, Task<T>> InvokeMethod) where T : new()
        {
            return await GetDataWithCachingAsync(paramObj, cachingKey, InvokeMethod, 0L, RedisReadClient.RedisReadClientExpiresTimeDay);
        }

        protected async Task<T> GetDataWithCachingMinuteAsync<T>(object paramObj, string cachingKey, Func<object, Task<T>> InvokeMethod) where T : new()
        {
            return await GetDataWithCachingAsync(paramObj, cachingKey, InvokeMethod, RedisReadClient.RedisReadClientExpiresTimeMinute, 0L);
        }

        protected void RemoveCacheByKey(string key)
        {
            RedisWriteClient.DeleteKey(key);
        }

        protected void RemoveCacheExpires(string key)
        {
            RedisWriteClient.DeleteKeyExpires(key);
        }

        protected List<RedisKeyModel> GetKeys(string key)
        {
            return RedisWriteClient.GetKeys(key);
        }

        protected void RemoveCacheByKey(string key, int dbid)
        {
            try
            {
                RedisWriteClient.DeleteKey(dbid, key);
            }
            catch (NNPNException ex)
            {
                ex.AddSource(String.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name));
                throw ex;
            }
            catch (Exception ex)
            {
                CommonLogger.WriteLog(ex, SystemLogSource.RedisCaching);
            }
        }

        protected bool WriteKey<T>(string key, T value)
        {
            var json = JsonConvert.SerializeObject(value);
            return RedisWriteClient.SetKeyAsStrings(key, json);
        }

        protected bool WriteKeyMinutes<T>(string key, T value, double minute)
        {
            var json = JsonConvert.SerializeObject(value);
            return RedisWriteClient.SetKeyAsStrings(key, json, TimeSpan.FromMinutes(minute));
        }

        protected bool WriteKeyDays<T>(string key, T value, double day)
        {
            var strings = JsonConvert.SerializeObject(value);
            return RedisWriteClient.SetKeyAsStrings(key, strings, TimeSpan.FromDays(day));
        }

        protected T ReadKey<T>(string key)
        {
            T objResult = default(T);

            try
            {
                var dataCache = RedisReadClient.GetKeyAsStrings(key);
                if (dataCache != null)
                {
                    objResult = JsonConvert.DeserializeObject<T>(dataCache);
                }
            }
            catch (Exception ex)
            {
                CommonLogger.WriteLog(ex, SystemLogSource.RedisCaching);
            }

            return objResult;
        }

        protected bool IsExists(string key)
        {
            return RedisReadClient.GetKeyAsBytes(key) != null;
        }

        protected bool IsExistOrder(string key)
        {
            return RedisReadClient.GetKeyAsBytes(key, VirtualOrderRedisDbIndex) != null;
        }

        protected bool WriteKeyOrder<T>(string key, T value)
        {
            var strings = JsonConvert.SerializeObject(value);
            return RedisWriteClient.SetKeyAsStrings(key, strings, VirtualOrderRedisDbIndex);
        }

        protected T ReadKeyOrder<T>(string key)
        {
            T objResult = default(T);

            try
            {
                string dataCache = RedisReadClient.GetKeyAsStrings(key, VirtualOrderRedisDbIndex);
                if (dataCache != null)
                {
                    objResult = JsonConvert.DeserializeObject<T>(dataCache);
                }
            }
            catch (Exception ex)
            {
                CommonLogger.WriteLog(ex, SystemLogSource.RedisCaching);
            }

            return objResult;
        }
    }
}