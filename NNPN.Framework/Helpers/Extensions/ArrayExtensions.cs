using System;

namespace NNPN.Framework.Helpers.Extensions
{
    public static class ArrayExtensions
    {
        public static bool IsNotNullOrEmpty(this Array array)
        {
            return array != null && array.Length > 0;
        }
    }
}