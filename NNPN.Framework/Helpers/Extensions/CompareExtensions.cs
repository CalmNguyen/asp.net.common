namespace NNPN.Framework.Helpers.Extensions
{
    public static class CompareExtensions
    {
        public static bool GreaterThan(this int value, int compareValue)
        {
            return value > compareValue;
        }

        public static bool GreaterThanOrEqualTo(this int value, int compareValue)
        {
            return value >= compareValue;
        }

        public static bool LessThan(this int value, int compareValue)
        {
            return value > compareValue;
        }

        public static bool LessThanOrEqualTo(this int value, int compareValue)
        {
            return value <= compareValue;
        }
    }
}