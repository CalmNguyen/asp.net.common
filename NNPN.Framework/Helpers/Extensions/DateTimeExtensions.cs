using System;
using System.Globalization;

namespace NNPN.Framework.Helpers.Extensions
{
    public static class DateTimeExtensions
    {
        /// <summary>
        /// Epoch represented as DateTime
        /// </summary>
        internal static readonly DateTime Epoch;

        static DateTimeExtensions()
        {
            Epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        }

        /// <summary>
        /// Converts a given <see cref="DateTime"/> to milliseconds from Epoch.
        /// </summary>
        /// <param name="dateTime">A given <see cref="DateTime"/></param>
        /// <returns>Milliseconds since Epoch</returns>
        public static long ToEpochMilliseconds(this DateTime dateTime)
        {
            return (long)dateTime.ToUniversalTime().Subtract(Epoch).TotalMilliseconds;
        }

        /// <summary>
        /// Converts a given <see cref="DateTime"/> to seconds from Epoch.
        /// </summary>
        /// <param name="dateTime">A given <see cref="DateTime"/></param>
        /// <returns>The Unix time stamp</returns>
        public static long ToEpochSeconds(this DateTime dateTime)
        {
            return dateTime.ToEpochMilliseconds() / 1000;
        }

        public const string DateShortFormat = "dd/MM/yyyy";
        public const string ServerDateFormat = "yyyy-MM-dd";
        public const string DateTimeShortFormat24 = "yyyy/MM/dd HH:mm:ss";
        public const string DateTimeShortFormatUrl = "yyyy-MM-dd_HH-mm-ss";
        public const string DateTimeShortFormat = "dd/MM/yyyy HH:mm";

        public const string ServerDateTimeFormat = "yyyy-MM-dd HH:mm";

        public static DateTime MinDateTime = new DateTime(1900, 1, 1);

        public const string StringDateTime = "ddMMyyyy HHmm";
        public const string StringDate = "ddMMyyyy";

        /// <summary>
        /// Determines whether the specified dateTimeValue is the DateTime.MinValue or SQL Date Min Value.
        /// </summary>
        /// <param name="dateTimeValue">The date time value.</param>
        /// <returns></returns>
        public static bool IsDateTimeMinValue(this DateTime dateTimeValue)
        {
            if (dateTimeValue == DateTime.MinValue || dateTimeValue == MinDateTime)
                return true;
            return false;
        }

        /// <summary>
        /// Converts a dateString to DateTime value or <see cref="LoyaltyAdminGlobal.DefaultValue.DateTimeMin"/> value if error.
        /// </summary>
        /// <param name="dateString">The date string in format [dd/MM/yyyy]</param>
        /// <returns></returns>
        public static DateTime ToDateTimeValue(this string dateString)
        {
            if (string.IsNullOrWhiteSpace(dateString) || dateString.Length != 10)
                return MinDateTime;

            try
            {
                int dd = int.Parse(dateString.Substring(0, 2));
                int mm = int.Parse(dateString.Substring(3, 2));
                int yyyy = int.Parse(dateString.Substring(6, 4));
                return new DateTime(yyyy, mm, dd);
            }
            catch (Exception)
            {
                return MinDateTime;
            }
        }

        public static DateTime StringDDMMYYYYHHMMToDateTime(this string strDateTime)
        {
            if (strDateTime.IsNotNullAndNotEmpty())
            {
                return DateTime.ParseExact(strDateTime, StringDateTime, CultureInfo.InvariantCulture);

            }
            return DateTime.Now;
        }
        public static DateTime? StringDDMMYYYYToDate(this string strDateTime)
        {
            if (strDateTime.IsNotNullAndNotEmpty())
            {
                return DateTime.ParseExact(strDateTime, StringDate, CultureInfo.InvariantCulture);

            }
            return null;
        }

        public static DateTime AddTimeToTheEndOfDay(this DateTime dateTime)
        {
            var result = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day);
            return result.AddHours(23).AddMinutes(59).AddSeconds(59);
        }

        public static DateTime AddTimeToTheStartOfDay(this DateTime dateTime)
        {
            var result = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day);
            return result;
        }

        public static string ToServerDate(this DateTime date)
        {
            return date.ToString(ServerDateFormat);
        }

        public static string ToServerDateTime(this DateTime date)
        {
            return date.ToString(DateTimeShortFormat24);
        }

        public static string ToVnShortDateString(this DateTime date)
        {
            return date.ToString(DateShortFormat);
        }

        public static string ToVnShortDateStringWithCheckNull(this DateTime date)
        {
            if (date != DateTime.MinValue && date != MinDateTime)
                return date.ToString(DateShortFormat);
            return "";
        }

        public static string ToVnShortDateTimeString(this DateTime dateTime)
        {
            return dateTime.ToString(DateTimeShortFormat);
        }

        public static string ToVnShortDateTimeUrlString(this DateTime dateTime)
        {
            return dateTime.ToString(DateTimeShortFormatUrl);
        }

        public static string ToVnShortDateTimeStringWithCheckNull(this DateTime dateTime)
        {
            if (dateTime == DateTime.MinValue || dateTime == MinDateTime)
                return "";

            return dateTime.ToString(DateTimeShortFormat);
        }

        public static string ToVnShortDateString(this DateTime? date)
        {
            if (date.HasValue && date.Value != DateTime.MinValue && date.Value != MinDateTime)
                return date.Value.ToVnShortDateString();
            return "";
        }

        public static string ToVnShortDateTimeString(this DateTime? date)
        {
            if (date.HasValue && date.Value != DateTime.MinValue && date.Value != MinDateTime)
                return date.Value.ToVnShortDateTimeString();
            return "";
        }

        public static string ToVnShortTime(this DateTime date)
        {
            return date.ToString("HH:mm");
        }

        public static string GetDayOfWeek(this DateTime date)
        {
            string str = "";

            switch (date.DayOfWeek)
            {
                case DayOfWeek.Sunday:
                    str = "Chủ nhật";
                    break;

                case DayOfWeek.Monday:
                    str = "Thứ hai";
                    break;

                case DayOfWeek.Tuesday:
                    str = "Thứ ba";
                    break;

                case DayOfWeek.Wednesday:
                    str = "Thứ tư";
                    break;

                case DayOfWeek.Thursday:
                    str = "Thứ năm";
                    break;

                case DayOfWeek.Friday:
                    str = "Thứ sáu";
                    break;

                case DayOfWeek.Saturday:
                    str = "Thứ bảy";
                    break;
            }

            return str;
        }

        public static DateTime ConvertDate(string date, string pattern)
        {
            DateTime retval = DateTime.MinValue;
            if (System.DateTime.TryParseExact(date, pattern, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out retval))
                return retval;
            return DateTime.MinValue;
        }

        public static DateTime? ParseToDateTime(this string value, string format)
        {
            string correctedValue = value;
            if (value.Length == 6 && format == "ddMMYY")
            {
                // convert "YY" to "yyyy"
                correctedValue = value.Substring(0, 4) + "20" + value.Substring(4, 2);
                format = "ddMMyyyy";
            }

            if (DateTime.TryParseExact(correctedValue, format, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime result))
            {
                return result;
            }
            else
            {
                return null;
            }
        }


        public static string TimeAgo(this DateTime dt)
        {
            TimeSpan span = DateTime.Now - dt;
            if (span.Days > 365)
            {
                int years = (span.Days / 365);
                if (span.Days % 365 != 0)
                    years += 1;
                return String.Format("khoảng {0} {1} trước", years, "năm");
            }
            if (span.Days > 30)
            {
                int months = (span.Days / 30);
                if (span.Days % 31 != 0)
                    months += 1;
                return String.Format("khoảng {0} {1} trước", months, "tháng");
            }
            if (span.Days > 0)
                return String.Format("khoảng {0} {1} trước",
                span.Days, span.Days == 1 ? "day" : "days");
            if (span.Hours > 0)
                return String.Format("khoảng {0} {1} trước", span.Hours, "giờ");
            if (span.Minutes > 0)
                return String.Format("khoảng {0} {1} trước", span.Minutes, "phút");
            if (span.Seconds > 5)
                return String.Format("khoảng {0} giây trước", span.Seconds);
            if (span.Seconds <= 5)
                return "bây giờ";
            return string.Empty;
        }

        public static bool Between(this DateTime input, DateTime date1, DateTime date2)
        {
            return (input > date1 && input < date2);
        }

        public static string GetTickNumber(this DateTime dt)
        {
            return dt.ToString("yymmddhhmmssfff");
        }

        public static string ToString_yyyy_mm_dd(this DateTime? value)
        {
            if (value == null) return string.Empty;
            return value.Value.ToString("yyyy-MM-dd");
        }

        public static string ToString_yyyy_mm_dd(this DateTime value)
        {
            if (value.Year == 0001) return string.Empty;
            return value.ToString("yyyy-MM-dd");
        }

        public static string ToServerDatetime(this DateTime? dateTime)
        {
            if (dateTime.HasValue && dateTime.Value != DateTime.MinValue && dateTime.Value != MinDateTime)
                return dateTime.Value.ToString(ServerDateTimeFormat);
            return "";
        }

        public static string ToServerDatetime(this DateTime dateTime)
        {
            if (dateTime != DateTime.MinValue && dateTime != MinDateTime)
                return dateTime.ToString(ServerDateTimeFormat);
            return "";
        }
        public static string MinuteToDurationString(this int minNumber)
        {
            var result = "";
            if (minNumber > 0)
            {
                var h = (int)minNumber / 60;
                var m = 0;
                if ((h * 60) < minNumber)
                    m = minNumber - (h * 60);
                if (m > 0)
                    result = $"{h}h {m}m";
                else
                    result = $"{h}h";
            }
            return result;
        }
        public static string SecondToDurationString(this int minNumber)
        {
            var result = "";
            if (minNumber > 0)
            {
                var h = (int)minNumber / 60;
                var m = 0;
                if ((h * 60) < minNumber)
                    m = minNumber - (h * 60);
                if (m > 0)
                    result = $"{h}h {m}m";
                else
                    result = $"{h}h";
            }
            return result;
        }
        public static int calStopTimeDurationByMinute(this DateTime time1, DateTime time2)
        {
            if (time2 <= time1)
                return 0;
            return (time2 - time1).TotalMinutes.ToInt32();
        }
    }
}