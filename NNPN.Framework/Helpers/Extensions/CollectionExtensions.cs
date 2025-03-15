namespace NNPN.Framework.Helpers.Extensions
{
    public static class CollectionExtensions
    {
        // Extension method for `In`
        public static bool In<T>(this T value, params T[] list)
        {
            return list.Contains(value);
        }

        // Extension method for `NotIn`
        public static bool NotIn<T>(this T value, params T[] list)
        {
            return !list.Contains(value);
        }
    }
}
