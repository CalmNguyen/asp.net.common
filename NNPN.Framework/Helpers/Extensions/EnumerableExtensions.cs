using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NNPN.Framework.Helpers.Extensions
{
    public static class EnumerableExtensions
    {
        public static IEnumerable<T> Replace<T>(this IEnumerable<T> collection, T source, T replacement) where T : class
        {
            var collectionWithout = collection;
            if (source != null)
            {
                collectionWithout = collectionWithout.Except(new[] { source });
            }
            return collectionWithout.Union(new[] { replacement });
        }

        public static bool IsNotNullAndNotEmpty<T>(this IEnumerable<T> value)
        {
            return value != null && value.Any();
        }

        public static bool IsNullOrEmpty<T>(this IEnumerable<T> value)
        {
            return !value.IsNotNullAndNotEmpty();
        }

        public static int IndexOfPlus<T>(this List<T> value, T item)
        {
            return value.IndexOf(item) + 1;
        }

        public static IEnumerable<IEnumerable<T>> TakeChunks<T>(this IEnumerable<T> source, int size)
        {
            var list = new List<T>(size);
            foreach (T item in source)
            {
                list.Add(item);
                if (list.Count == size)
                {
                    List<T> chunk = list;
                    list = new List<T>(size);
                    yield return chunk;
                }
            }

            if (list.Count > 0)
            {
                yield return list;
            }
        }

        public static string JoinToString<T>(List<T> list)
        {
            if (list == null || list.Count == 0)
                return string.Empty;

            string result = list.Aggregate(string.Empty, (current, item) => current + string.Concat("-", item.ToString()));
            if (result.Length > 0)
                result = result.Remove(0, 1);
            return result;
        }

        public static IEnumerable<T> Traverse<T>(this IEnumerable<T> items, Func<T, IEnumerable<T>> childSelector)
        {
            var stack = new Stack<T>(items);
            while (stack != null && stack.Any())
            {
                var next = stack.Pop();
                yield return next;
                if (childSelector(next) != null)
                {
                    foreach (var child in childSelector(next))
                        stack.Push(child);
                }
            }
        }

        public static Task<List<T>> ToListAsync<T>(this IQueryable<T> list)
        {
            return Task.Run(() => list.ToList());
        }

        public static IEnumerable<TResult> SortBy<TResult, TKey>(this IEnumerable<TResult> sortItems,
                                                 IEnumerable<TKey> sortKeys,
                                                 Func<TResult, TKey> matchFunc)
        {
            return sortKeys.Join(sortItems,
                                 k => k,
                                 matchFunc,
                                 (k, i) => i);
        }

        public static IEnumerable<TSource> DistinctBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
        {
            HashSet<TKey> seenKeys = new HashSet<TKey>();
            foreach (TSource element in source)
            {
                if (seenKeys.Add(keySelector(element)))
                {
                    yield return element;
                }
            }
        }
    }
}