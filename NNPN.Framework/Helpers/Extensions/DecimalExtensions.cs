namespace NNPN.Framework.Helpers.Extensions
{
    public static class DecimalExtensions
    {

        public static string FormatCurrency(this decimal value)
        {
            return value.ToString("#,##0") + "đ";
        }
    }
}
