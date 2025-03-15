using System;
using System.Collections.Generic;
using System.Dynamic;

namespace NNPN.Framework.Helpers.Extensions
{
    public static class ObjectExtensions
    {
        public static bool IsNotNull(this object value)
        {
            return value != null;
        }

        public static bool IsNull(this object value)
        {
            return value == null;
        }

        public static bool NotEquals(this object value, object compareValue)
        {
            return !value.Equals(compareValue);
        }

        public static string NullToString(this object value)
        {
            return value.IsNull() ? string.Empty : value.ToString();
        }

        public static string NullToStringTrim(this object value)
        {
            return NullToString(value).Trim();
        }

        /// <summary>
        /// Nhân đôi đối tượng
        /// </summary>
        /// <typeparam name="T">kiểu dữ liệu của đối tượng cần nhân đôi</typeparam>
        /// <param name="obj">đối tượng cần nhân đôi</param>
        /// <returns>đối tượng mới</returns>
        public static T Clone<T>(this T obj)
        {
            Type dataType = obj.GetType();
            T newObj = (T)Activator.CreateInstance(typeof(T));

            foreach (var propInfo in dataType.GetProperties())
            {
                var value = propInfo.GetValue(obj, null);
                propInfo.SetValue(newObj, value);
            }

            return newObj;
        }

        public static string ValueToString(this object obj)
        {
            var props = obj.GetType().GetProperties();
            string str = "";
            foreach (var p in props)
            {
                str += p.Name + ": " + p.GetValue(obj, null) + ", ";
            }
            return str;
        }

        public static object ToLowerProperties(this object obj)
        {
            Type dataType = obj.GetType();

            var newObj = new ExpandoObject() as IDictionary<string, Object>;

            foreach (var propInfo in dataType.GetProperties())
            {
                var value = propInfo.GetValue(obj, null);
                newObj.Add(propInfo.Name.ToLower(), value);
            }

            return newObj;
        }

        public static string ToString_ShortDate(this object value)
        {
            string result = string.Empty;

            if (value == null)
            {
                return result;
            }

            DateTime ret = new DateTime();

            bool tryParse = DateTime.TryParse(value.ToStringEx(), out ret);
            if (tryParse)
            {
                result = ret.ToString_yyyy_mm_dd();
            }

            return result;
        }

        public static string ToStringEx(this object value)
        {
            if (value == null) return string.Empty;
            return value.ToString();
        }
    }
}