using Newtonsoft.Json;

namespace NNPN.Framework.Helpers.Extensions
{
    public static class JsonExtensions
    {
        /// <summary>
        /// Parse string to JSON
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="str">The string.</param>
        /// <returns></returns>
        /// <author>Nguyen Tuan Anh</author>
        /// <param name=""></param>
        /// <created>12/08/2014 2:31 PM</created>
        public static T FromJSON<T>(this string str)
        {
            return JsonConvert.DeserializeObject<T>(str);
        }

        /// <summary>
        /// Parse object To Json
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        /// <author>Nguyen Tuan Anh</author>
        /// <param name=""></param>
        /// <created>12/08/2014 2:32 PM</created>
        public static string ToJSON(this object obj)
        {
            return JsonConvert.SerializeObject(obj);
        }
    }
}