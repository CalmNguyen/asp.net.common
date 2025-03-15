using NNPN.Framework.Enums;
using NNPN.Framework.Helpers.Extensions;

namespace NNPN.Framework.Helpers
{
    public static class ListExtensions
    {
        /// <summary>
        /// Change position index1 and index2 in List
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list">The list.</param>
        /// <param name="index1">The index1.</param>
        /// <param name="index2">The index2.</param>
        /// <returns></returns>
        /// <author>phuoclam</author>
        /// <created>27/11/2015 8:46 AM</created>
        public static List<T> Swap<T>(this List<T> list, int index1, int index2)
        {
            T temp = list[index1];

            list[index1] = list[index2];

            list[index2] = temp;

            return list;
        }

        public static List<T> ReAddFirst<T>(this List<T> list, T value)
        {
            if (list == null)
                throw new Exception(EnumList.ListIsNullOrEmpty.GetDescription());

            list.Remove(value);

            list.Add(0, value);

            return list;
        }

        /// <summary>
        /// Adds the specified list.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list">The list.</param>
        /// <param name="position">The position.</param>
        /// <param name="value">The value.</param>
        /// <returns></returns>
        /// <author>phuoclam</author>
        /// <created>27/11/2015 9:03 AM</created>
        /// <exception cref="System.Exception">
        /// </exception>
        public static List<T> Add<T>(this List<T> list, int position, T value)
        {
            if (list == null)
                throw new Exception(EnumList.ListIsNullOrEmpty.GetDescription());

            if (position > list.Count)
                throw new Exception(EnumList.IndexOutOfRange.GetDescription());

            list.Insert(position, value);

            return list;
        }

        public static List<T> AddFirst<T>(this List<T> list, T value)
        {
            if (list == null)
                throw new Exception(EnumList.ListIsNullOrEmpty.GetDescription());

            list.Insert(0, value);

            return list;
        }

        /// <summary>
        /// Join list to T
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <param name="dilim"></param>
        /// <returns></returns>
        public static string Join<T>(this List<T> list, string dilim)
        {
            var returnObject = string.Join<T>(dilim, list);

            return returnObject;
        }

        /// <summary>
        /// Check list is not null and count > 0
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <returns></returns>
        public static bool IsTrue<T>(this List<T> list)
        {
            return (list != null && list.Count > 0);
        }

        /// <summary>
        /// Remove lasted item in List
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <returns></returns>
        public static List<T> RemoveLasted<T>(this List<T> list)
        {
            if (!list.IsTrue())
                throw new Exception(EnumList.ListIsNullOrEmpty.GetDescription());
            else
                list.RemoveAt((list.Count - 1));

            return list;
        }

        /// <summary>
        /// Remove first item in List
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <returns></returns>
        public static List<T> RemoveFist<T>(this List<T> list)
        {
            if (!list.IsTrue())
                throw new Exception(EnumList.ListIsNullOrEmpty.GetDescription());
            else
                list.RemoveAt(0);

            return list;
        }

        /// <summary>
        /// Join two list
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="fistList"></param>
        /// <param name="secondList"></param>
        /// <returns></returns>
        public static List<T> JoinWith<T>(this List<T> fistList, List<T> secondList)
        {
            List<T> newList = fistList.Concat(secondList).ToList();

            return newList;
        }

        /// <summary>
        /// Gets the top.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list">The list.</param>
        /// <param name="top">The top.</param>
        /// <returns></returns>
        /// <author>phuoclam</author>
        /// <created>27/11/2015 9:29 AM</created>
        /// <exception cref="System.Exception"></exception>
        public static List<T> Top<T>(this List<T> list, int top)
        {
            if (list == null)
                throw new Exception(EnumList.ListIsNullOrEmpty.GetDescription());

            return list.Take(top).ToList<T>();
        }

        public static List<T> Top<T>(this List<T> list, decimal top)
        {
            if (list == null)
                throw new Exception(EnumList.ListIsNullOrEmpty.GetDescription());

            return list.Take((int)top).ToList<T>();
        }
    }
}