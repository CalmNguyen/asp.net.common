using System.Collections;
using System.Collections.Generic;

namespace NNPN.Framework.Helpers
{
    public static class ListHelpers
    {
        public static bool IsList<T>(T o)
        {
            if (o == null) return false;
            return o is IList && o.GetType().IsGenericType && o.GetType().GetGenericTypeDefinition().IsAssignableFrom(typeof(List<>));
        }
    }
}