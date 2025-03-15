using System;

namespace NNPN.Framework.Helpers.Extensions
{
    public static class NumberExtensions
    {
        public static int ToInt32(this object obj)
        {
            int retVal = 0;

            try
            {
                retVal = Convert.ToInt32(obj);
            }
            catch
            {
                retVal = 0;
            }

            return retVal;
        }

        public static double ToDouble(this object obj)
        {
            double retVal = 0;

            try
            {
                retVal = Convert.ToDouble(obj);
            }
            catch
            {
                retVal = 0;
            }

            return retVal;
        }

        public static long ToInt64(this object obj)
        {
            long retVal = 0;

            try
            {
                retVal = Convert.ToInt64(obj);
            }
            catch
            {
                retVal = 0;
            }

            return retVal;
        }

        public static string ToPercent(this double dec)
        {
            if (dec > 0)
            {
                return string.Concat(dec, " %");
            }
            else
            {
                return string.Empty;
            }
        }

        public static string ToPercentDiscount(this decimal? dec, bool isNgungBan = false)
        {
            if (dec.HasValue && !isNgungBan)
            {
                var result = Math.Round(dec.Value);
                if (result > 0)
                {
                    return string.Concat((double)dec, " %");
                }
            }
            return string.Empty;
        }

        public static string ToPercentDiscountStopBuy(this decimal dec, decimal isNgungBan = 0)
        {
            if (dec > 0 && isNgungBan == 0)
            {
                var result = Math.Round(dec);
                if (result > 0)
                {
                    return string.Concat("-" + (double)dec, "%");
                }
            }
            return string.Empty;
        }

        public static string ToPercent(this decimal dec)
        {
            return string.Concat(dec, " %");
        }

        public static string ToPriceVnByPercent(this decimal dec, double per, bool isNgungBan = false)
        {
            if (per > 0 && !isNgungBan)
            {
                return dec.ToPriceVn();
            }
            else
            {
                return string.Empty;
            }
        }

        public static string ToPriceVnByDiscount(this decimal dec, decimal per, decimal isNgungBan = 0)
        {
            if (per > 0 && isNgungBan == 0)
            {
                return dec.ToPriceVn();
            }
            else
            {
                return string.Empty;
            }
        }

        public static string ToPriceVn(this decimal value, bool isContact = false, bool isHaveVND = true)
        {
            if (value > 0)
            {
                string result = StringExtensions.ConvertToVietnameseDecimalNumberFormat(value.ToString());
                return result.IsNotNullOrEmpty() ? string.Concat(result, "đ") : "";
            }
            else
            {
                return !isContact ? (isHaveVND ? string.Empty : "0") : "Giá liên hệ";
            }
        }

        public static string ToNumberVn(this decimal dec)
        {
            string result = StringExtensions.ConvertToVietnameseDecimalNumberFormat(dec.ToString());
            return result != string.Empty ? result : "0";
        }

        public static string ToNumberVn(this int dec)
        {
            return ToNumberVn((decimal)dec);
        }
    }
}