using NNPN.Framework.Helpers;
using NNPN.Framework.Helpers.Extensions;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace NNPN.Framework.Internal.Caching.Helpers
{
    public static class CachingHelpers
    {
        public static string GenerateCachingKey(object[] paramObj, string CacheKey)
        {
            string key = CacheKey;
            foreach (var item in paramObj)
            {
                var typeName = TypeNameLower(item);
                if (!string.IsNullOrEmpty(typeName) && typeName.Contains("datetime"))
                {
                    key += "_" + item.ToString_ShortDate();
                }
                else
                {
                    key += "_" + item.ToStringEx();

                }
            }

            return key;
        }

        public static string GenerateCachingKeyFromObject(object paramObj, string CacheKey)
        {
            string text = CacheKey;
            Type type = paramObj.GetType();
            IList<PropertyInfo> list = new List<PropertyInfo>(type.GetProperties());
            foreach (PropertyInfo item in list)
            {
                object value = item.GetValue(paramObj, null);
                if (value != null)
                {
                    text = text + "_" + value.ToString();
                }
            }
            return text;
        }
        private static string TypeNameLower(object obj)
        {
            if (obj != null) { return obj.GetType().Name.ToLower(); }
            else { return null; }
        }

        public static string GenerateConsumerKey(string appID, string domainName)
        {
            return string.Concat(appID, domainName.ToMD5());
        }
    }
}