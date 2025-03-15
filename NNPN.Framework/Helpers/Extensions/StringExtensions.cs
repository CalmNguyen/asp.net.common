using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace NNPN.Framework.Helpers.Extensions
{
    public static class StringExtensions
    {
        public static byte[] ToBytes(this string value, string code = "UTF8") {
            if (code == "UTF8") return Encoding.UTF8.GetBytes(value);

            return Encoding.Default.GetBytes(value);
        }
        public static string ToUrl(this string urlSend)
        {
            string saltUrl = "Puni";
            return string.Concat(urlSend, saltUrl).ToMD5();
        }

        public static string ToMD5(this string input)
        {
            try
            {
                var hash = new StringBuilder();
                var md5provider = new MD5CryptoServiceProvider();
                byte[] bytes = md5provider.ComputeHash(new UTF8Encoding().GetBytes(input));

                for (int i = 0; i < bytes.Length; i++)
                {
                    hash.Append(bytes[i].ToString("x2"));
                }
                return hash.ToString();
            }
            catch
            {
                return input;
            }
        }

        public static bool IsNullOrEmpty(this string strInput)
        {
            return string.IsNullOrEmpty(strInput);
        }
        public static string NullIsEmpty(this string str)
        {
            return str == null ? string.Empty : str;
        }


        public static bool IsNotNullOrEmpty(this string input)
        {
            return !string.IsNullOrEmpty(input);
        }

        public static string SplitUpperCaseToString(this string source)
        {
            return source == null
                ? null
                : string.Join(" ", source.SplitUpperCase());
        }

        public static string[] SplitUpperCase(this string source)
        {
            if (source == null)
                return new string[] { }; //Return empty array.

            if (source.Length == 0)
                return new[] { string.Empty };

            var words = new StringCollection();
            int wordStartIndex = 0;

            char[] letters = source.ToCharArray();
            char previousChar = char.MinValue;
            // Skip the first letter. we don't care what case it is.
            for (int i = 1; i < letters.Length; i++)
            {
                if (char.IsUpper(letters[i]) && !char.IsWhiteSpace(previousChar))
                {
                    //Grab everything before the current index.
                    words.Add(new String(letters, wordStartIndex, i - wordStartIndex));
                    wordStartIndex = i;
                }
                previousChar = letters[i];
            }
            //We need to have the last word.
            words.Add(new String(letters, wordStartIndex, letters.Length - wordStartIndex));

            //Copy to a string array.
            var wordArray = new string[words.Count];
            words.CopyTo(wordArray, 0);
            return wordArray;
        }

        public static string TruncateAtWord(this string input, int length)
        {
            if (input == null || input.Length < length)
                return input;
            int iNextSpace = input.LastIndexOf(" ", length);
            return string.Format("{0}...", input.Substring(0, (iNextSpace > 0) ? iNextSpace : length).Trim());
        }

        public static string TruncateString(this string content, int length)
        {
            if (content.Length == 0 || content.Length <= length)
                return content;

            int countCharacter = 0;
            var result = new StringBuilder();
            foreach (char c in content)
            {
                if (countCharacter <= length || (countCharacter > length && c.ToString(CultureInfo.InvariantCulture).Trim() != string.Empty))
                    result.Append(c);
                countCharacter++;

                if (countCharacter > length && c.ToString().Trim() == string.Empty)
                    break;
            }

            return result.Append("...").ToString();
        }

        public static int TryParseToInt(this string str)
        {
            int output = 0;
            if (!string.IsNullOrEmpty(str))
                int.TryParse(str, out output);
            return output;
        }

        public static decimal TryParseToDecimal(this string str)
        {
            decimal output = 0;
            if (!string.IsNullOrEmpty(str))
                decimal.TryParse(str, out output);
            return output;
        }

        /// <summary>
        /// Call function format vietnamese number
        /// </summary>
        /// <param name="inputValue"></param>
        /// <returns></returns>
        public static string ToNumberFormat(this string inputValue)
        {
            string result = ConvertToVietnameseDecimalNumberFormat(inputValue);
            return result != string.Empty ? result : "0";
        }

        /// <summary>
        /// Format number with split charactor for UI
        /// </summary>
        /// <param name="inputValue">1234/ 1234.55</param>
        /// <returns>1,234/ 1,235 </returns>
        public static string ConvertToVietnameseDecimalNumberFormat(string inputValue)
        {
            try
            {
                //string ret = String.Format("{0:#,##0.##}", Convert.ToDecimal(inputValue));
                string ret = String.Format(CultureInfo.InvariantCulture, "{0:#,##0.##}", Convert.ToDecimal(inputValue));
                ret = ret.Replace('.', '/');
                ret = ret.Replace(',', '.');
                ret = ret.Replace('/', ',');
                return ret;
            }
            catch
            {
                return "0";
            }
        }

        public static bool IsContainSqlInjection(this string textInput)
        {
            bool isSQLInjection = false;
            //string[] sqlCheckList = {"--",";--",";","/*","*/","@@","@","char","nchar","varchar","nvarchar","alter","begin","cast","union","order",
            string[] sqlCheckList = {"--",";--",";","/*","*/","@@","@","char","nchar","varchar","nvarchar","union",
                                    "create","cursor","declare","delete","drop","end","exec","execute","fetch","insert","kill","select","sys",
                                    "sysobjects","syscolumns","table","update","information_schema"};
            string checkString = textInput.Replace("'", "''");
            for (int i = 0; i <= sqlCheckList.Length - 1; i++)
            {
                if ((checkString.IndexOf(sqlCheckList[i], StringComparison.OrdinalIgnoreCase) >= 0))
                {
                    isSQLInjection = true;
                }
            }
            return isSQLInjection;
        }

        public static bool IsContainHTMLTags(this string textInput)
        {
            if (!textInput.IsNullOrEmpty())
            {
                return Regex.IsMatch(textInput, "<(.|\n)*?>");
            }
            else
            {
                return true;
            }
        }

        public static string ToShorten(this string textInput)
        {
            string shortenName = "";

            if (!string.IsNullOrEmpty(textInput))
            {
                textInput.Split(' ').ToList().ForEach(i =>
                {
                    if (i != i.ToUpper())
                    {
                        shortenName += i[0];
                    }
                    else
                    {
                        shortenName += i;
                    }
                });

                return shortenName;
            }
            else
            {
                return "";
            }
        }

        public static string ToConditionUpper(this string source, bool isUpper)
        {
            return isUpper && !string.IsNullOrEmpty(source) ? source.ToUpper() : source;
        }

        public static string ReportAllProperties<T>(this T instance) where T : class
        {
            try
            {
                if (instance == null)
                    return string.Empty;

                var strListType = typeof(List<string>);
                var strArrType = typeof(string[]);

                var arrayTypes = new[] { strListType, strArrType };
                var handledTypes = new[] { typeof(bool), typeof(Int32), typeof(String), typeof(DateTime), typeof(double), typeof(decimal), strListType, strArrType };

                var validProperties = instance.GetType()
                                              .GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                                              .Where(prop => handledTypes.Contains(prop.PropertyType))
                                              .Where(prop => prop.GetValue(instance, null) != null)
                                              .ToList();

                var format = string.Format("{{0,-{0}}} : {{1}}", validProperties.Max(prp => prp.Name.Length));

                return string.Join(
                         Environment.NewLine,
                         validProperties.Select(prop => string.Format(format,
                                                                      prop.Name,
                                                                      (arrayTypes.Contains(prop.PropertyType) ? string.Join(", ", (IEnumerable<string>)prop.GetValue(instance, null))
                                                                                                              : prop.GetValue(instance, null)))));
            }
            catch
            {
                return string.Empty;
            }
        }

        public static bool EqualsIgnoreCase(this string value1, string value2)
        {
            return value1.Equals(value2, StringComparison.OrdinalIgnoreCase);
        }

        //public static string GetDomain(this string domain)
        //{
        //    int stop = domain.IndexOf("\\");
        //    return (stop > -1) ? domain.Substring(0, stop) : string.Empty;
        //}

        //public static string GetLogin(this string domain)
        //{
        //    int stop = domain.IndexOf("\\");
        //    return (stop > -1) ? domain.Substring(stop + 1, domain.Length - stop - 1) : string.Empty;
        //}

        private static string[] AllowedHTMLTags = new string[]
        {
            "a",
            "b",
            "u",
            "i",
            "strong",
            "p",
            "span",
            "br",
            "ul",
            "ol",
            "li",
        };

        public static string RemoveUnwantedTags(this string data, string[] allowedHTMLTags = null)
        {
            if (string.IsNullOrEmpty(data))
                return data;

            if (allowedHTMLTags == null)
                allowedHTMLTags = AllowedHTMLTags;

            string allowedTags = string.Join("|", allowedHTMLTags);
            string pattern = "<(" + allowedTags + ")";

            Regex regex = new Regex(pattern);
            data = regex.Replace(data, "[$1");

            pattern = "<([^ /]{1})";
            regex = new Regex(pattern);
            data = regex.Replace(data, "< $1");

            pattern = "\\[(" + allowedTags + ")";
            regex = new Regex(pattern);
            data = regex.Replace(data, "<$1");

            return data;
        }

        public static string EncodeHtmlTags(this string str)
        {
            str = str.Replace("<", "&lt;");
            str = str.Replace(">", "&gt;");
            return str;
        }

        public static string DecodeHtmlTags(this string str)
        {
            str = str.Replace("&lt;", "<");
            str = str.Replace("&gt;", ">");
            return str;
        }

        public static string RemoveHtmlTags(this string content)
        {
            if (content == null)
            {
                return null;
            }
            content = new Regex("<(.+?)>").Replace(content, "");
            content = content.Replace("&nbsp;", " ");
            return content;
        }

        public static string RemoveNATags(this string content)
        {
            if (content == null)
            {
                return string.Empty;
            }
            return content.Replace("N/A", "");
        }

        public static string ToKoDau(this string content)
        {
            if (content == null)
            {
                return string.Empty;
            }
            return content.ReplaceSpecialToPlain(true);
        }

        public static string ConvertToUrl(this string s)
        {
            return s.ToKoDau().Replace(" ", "-");
        }

        public static string ConvertToNonUnicode(this string s)
        {
            string stFormD = s.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();
            for (int ich = 0; ich < stFormD.Length; ich++)
            {
                System.Globalization.UnicodeCategory uc = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(stFormD[ich]);
                if (uc != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(stFormD[ich]);
                }
            }
            sb = sb.Replace('Đ', 'D');
            sb = sb.Replace('đ', 'd');
            return (sb.ToString().Normalize(NormalizationForm.FormD));
        }

        public static string ReplaceSpecialToPlain(this string unicodeText, bool removeChar = false)
        {
            if (string.IsNullOrEmpty(unicodeText)) return string.Empty;

            int _length = unicodeText.Length;

            StringBuilder _sb = new StringBuilder(_length);

            for (int i = 0; i < _length; i++)
            {
                char _char = unicodeText[i];

                #region Chars

                switch (_char)
                {
                    case 'đ':
                        _sb.Append('d');
                        break;

                    case 'Đ':
                        _sb.Append('D');
                        break;

                    case 'à':
                    case 'á':
                    case 'ạ':
                    case 'ả':
                    case 'ã':
                    case 'ă':
                    case 'ằ':
                    case 'ắ':
                    case 'ẳ':
                    case 'ặ':
                    case 'ẵ':
                    case 'â':
                    case 'ầ':
                    case 'ấ':
                    case 'ẩ':
                    case 'ẫ':
                    case 'ậ':
                        _sb.Append('a');
                        break;

                    case 'À':
                    case 'Á':
                    case 'Ạ':
                    case 'Ả':
                    case 'Ã':
                    case 'Ă':
                    case 'Ằ':
                    case 'Ắ':
                    case 'Ẳ':
                    case 'Ặ':
                    case 'Ẵ':
                    case 'Â':
                    case 'Ầ':
                    case 'Ấ':
                    case 'Ẩ':
                    case 'Ẫ':
                    case 'Ậ':
                        _sb.Append('A');
                        break;

                    case 'è':
                    case 'é':
                    case 'ẹ':
                    case 'ẻ':
                    case 'ẽ':
                    case 'ê':
                    case 'ề':
                    case 'ế':
                    case 'ể':
                    case 'ệ':
                    case 'ễ':
                        _sb.Append('e');
                        break;

                    case 'È':
                    case 'É':
                    case 'Ẹ':
                    case 'Ẻ':
                    case 'Ẽ':
                    case 'Ê':
                    case 'Ề':
                    case 'Ế':
                    case 'Ể':
                    case 'Ệ':
                    case 'Ễ':
                        _sb.Append('E');
                        break;

                    case 'ò':
                    case 'ó':
                    case 'ọ':
                    case 'ỏ':
                    case 'õ':
                    case 'ơ':
                    case 'ờ':
                    case 'ớ':
                    case 'ở':
                    case 'ợ':
                    case 'ỡ':
                    case 'ô':
                    case 'ồ':
                    case 'ố':
                    case 'ổ':
                    case 'ộ':
                    case 'ỗ':
                        _sb.Append('o');
                        break;

                    case 'Ò':
                    case 'Ó':
                    case 'Ọ':
                    case 'Ỏ':
                    case 'Õ':
                    case 'Ơ':
                    case 'Ờ':
                    case 'Ớ':
                    case 'Ở':
                    case 'Ợ':
                    case 'Ỡ':
                    case 'Ô':
                    case 'Ồ':
                    case 'Ố':
                    case 'Ổ':
                    case 'Ộ':
                    case 'Ỗ':
                        _sb.Append('O');
                        break;

                    case 'ù':
                    case 'ú':
                    case 'ụ':
                    case 'ủ':
                    case 'ũ':
                    case 'ư':
                    case 'ừ':
                    case 'ứ':
                    case 'ử':
                    case 'ự':
                    case 'ữ':
                        _sb.Append('u');
                        break;

                    case 'Ù':
                    case 'Ú':
                    case 'Ụ':
                    case 'Ủ':
                    case 'Ũ':
                    case 'Ư':
                    case 'Ừ':
                    case 'Ứ':
                    case 'Ử':
                    case 'Ự':
                    case 'Ữ':
                        _sb.Append('U');
                        break;

                    case 'ỳ':
                    case 'ý':
                    case 'ỵ':
                    case 'ỷ':
                    case 'ỹ':
                        _sb.Append('y');
                        break;

                    case 'Ỳ':
                    case 'Ý':
                    case 'Ỵ':
                    case 'Ỷ':
                    case 'Ỹ':
                        _sb.Append('Y');
                        break;

                    case 'ì':
                    case 'í':
                    case 'ị':
                    case 'ỉ':
                    case 'ĩ':
                        _sb.Append('i');
                        break;

                    case 'Ì':
                    case 'Í':
                    case 'Ị':
                    case 'Ỉ':
                    case 'Ĩ':
                        _sb.Append('I');
                        break;

                    default:
                        _sb.Append(_char);
                        break;
                }

                #endregion Chars
            }

            if (removeChar)
            {
                _sb.Replace("&", " ");
                _sb.Replace("  ", " ");
                _sb.Replace("  ", " ");
                _sb.Replace("+", "-");
                _sb.Replace("/", "-");
                _sb.Replace(":", "-");
                _sb.Replace("?", String.Empty);
                _sb.Replace(",", String.Empty);
                _sb.Replace(".", String.Empty);
                _sb.Replace("\"", String.Empty);
                _sb.Replace("*", String.Empty);
                _sb.Replace("%", String.Empty);
                _sb.Replace(">", String.Empty);
                _sb.Replace("<", String.Empty);
                _sb.Replace("`", String.Empty);
                _sb.Replace("|", String.Empty);
                _sb.Replace("'", String.Empty);
                _sb.Replace("#", String.Empty);
                _sb.Replace("”", String.Empty);
                _sb.Replace("“", String.Empty);
                _sb.Replace(")", String.Empty);
                _sb.Replace("(", String.Empty);
                _sb.Replace("}", String.Empty);
                _sb.Replace("{", String.Empty);
            }

            return RemoveExtraHyphen(_sb.ToString());
        }

        public static string UnicodeToPlain(this string unicodeText, bool removeChar = false)
        {
            if (string.IsNullOrEmpty(unicodeText)) return string.Empty;

            int _length = unicodeText.Length;

            StringBuilder _sb = new StringBuilder(_length);

            for (int i = 0; i < _length; i++)
            {
                char _char = unicodeText[i];

                #region Chars

                switch (_char)
                {
                    case 'đ':
                        _sb.Append('d');
                        break;

                    case 'Đ':
                        _sb.Append('D');
                        break;

                    case 'à':
                    case 'á':
                    case 'ạ':
                    case 'ả':
                    case 'ã':
                    case 'ă':
                    case 'ằ':
                    case 'ắ':
                    case 'ẳ':
                    case 'ặ':
                    case 'ẵ':
                    case 'â':
                    case 'ầ':
                    case 'ấ':
                    case 'ẩ':
                    case 'ẫ':
                    case 'ậ':
                        _sb.Append('a');
                        break;

                    case 'À':
                    case 'Á':
                    case 'Ạ':
                    case 'Ả':
                    case 'Ã':
                    case 'Ă':
                    case 'Ằ':
                    case 'Ắ':
                    case 'Ẳ':
                    case 'Ặ':
                    case 'Ẵ':
                    case 'Â':
                    case 'Ầ':
                    case 'Ấ':
                    case 'Ẩ':
                    case 'Ẫ':
                    case 'Ậ':
                        _sb.Append('A');
                        break;

                    case 'è':
                    case 'é':
                    case 'ẹ':
                    case 'ẻ':
                    case 'ẽ':
                    case 'ê':
                    case 'ề':
                    case 'ế':
                    case 'ể':
                    case 'ệ':
                    case 'ễ':
                        _sb.Append('e');
                        break;

                    case 'È':
                    case 'É':
                    case 'Ẹ':
                    case 'Ẻ':
                    case 'Ẽ':
                    case 'Ê':
                    case 'Ề':
                    case 'Ế':
                    case 'Ể':
                    case 'Ệ':
                    case 'Ễ':
                        _sb.Append('E');
                        break;

                    case 'ò':
                    case 'ó':
                    case 'ọ':
                    case 'ỏ':
                    case 'õ':
                    case 'ơ':
                    case 'ờ':
                    case 'ớ':
                    case 'ở':
                    case 'ợ':
                    case 'ỡ':
                    case 'ô':
                    case 'ồ':
                    case 'ố':
                    case 'ổ':
                    case 'ộ':
                    case 'ỗ':
                        _sb.Append('o');
                        break;

                    case 'Ò':
                    case 'Ó':
                    case 'Ọ':
                    case 'Ỏ':
                    case 'Õ':
                    case 'Ơ':
                    case 'Ờ':
                    case 'Ớ':
                    case 'Ở':
                    case 'Ợ':
                    case 'Ỡ':
                    case 'Ô':
                    case 'Ồ':
                    case 'Ố':
                    case 'Ổ':
                    case 'Ộ':
                    case 'Ỗ':
                        _sb.Append('O');
                        break;

                    case 'ù':
                    case 'ú':
                    case 'ụ':
                    case 'ủ':
                    case 'ũ':
                    case 'ư':
                    case 'ừ':
                    case 'ứ':
                    case 'ử':
                    case 'ự':
                    case 'ữ':
                        _sb.Append('u');
                        break;

                    case 'Ù':
                    case 'Ú':
                    case 'Ụ':
                    case 'Ủ':
                    case 'Ũ':
                    case 'Ư':
                    case 'Ừ':
                    case 'Ứ':
                    case 'Ử':
                    case 'Ự':
                    case 'Ữ':
                        _sb.Append('U');
                        break;

                    case 'ỳ':
                    case 'ý':
                    case 'ỵ':
                    case 'ỷ':
                    case 'ỹ':
                        _sb.Append('y');
                        break;

                    case 'Ỳ':
                    case 'Ý':
                    case 'Ỵ':
                    case 'Ỷ':
                    case 'Ỹ':
                        _sb.Append('Y');
                        break;

                    case 'ì':
                    case 'í':
                    case 'ị':
                    case 'ỉ':
                    case 'ĩ':
                        _sb.Append('i');
                        break;

                    case 'Ì':
                    case 'Í':
                    case 'Ị':
                    case 'Ỉ':
                    case 'Ĩ':
                        _sb.Append('I');
                        break;

                    default:
                        _sb.Append(_char);
                        break;
                }

                #endregion Chars
            }

            if (removeChar)
            {
                _sb.Replace("&", " ");
                _sb.Replace(" ", "-");
                _sb.Replace("+", "-");
                _sb.Replace("/", "-");
                _sb.Replace(":", "-");
                _sb.Replace("?", String.Empty);
                _sb.Replace(",", String.Empty);
                _sb.Replace(".", String.Empty);
                _sb.Replace("\"", String.Empty);
                _sb.Replace("*", String.Empty);
                _sb.Replace("%", String.Empty);
                _sb.Replace(">", String.Empty);
                _sb.Replace("<", String.Empty);
                _sb.Replace("`", String.Empty);
                _sb.Replace("|", String.Empty);
                _sb.Replace("'", String.Empty);
                _sb.Replace("#", String.Empty);
                _sb.Replace("”", String.Empty);
                _sb.Replace("“", String.Empty);
                _sb.Replace(")", String.Empty);
                _sb.Replace("(", String.Empty);
                _sb.Replace("}", String.Empty);
                _sb.Replace("{", String.Empty);
            }

            return RemoveExtraHyphen(_sb.ToString());
        }

        private static string RemoveExtraHyphen(string text)
        {
            const string replace = "--";
            if (text.Contains(replace))
            {
                text = text.Replace(replace, "-");
                return RemoveExtraHyphen(text);
            }

            return text;
        }

        public static string FileGetValidFileName(string fileName)
        {
            fileName = ConvertToUnSign(fileName);

            foreach (var c in ".,#*<>:\"\\/|?!@$%^&()")
            {
                fileName = fileName.Replace(c.ToString(), "");
            }

            return fileName;
        }

        public static string ConvertToUnSign(string s)
        {
            string stFormD = s.Normalize(NormalizationForm.FormD);

            StringBuilder sb = new StringBuilder();
            for (int ich = 0; ich < stFormD.Length; ich++)
            {
                System.Globalization.UnicodeCategory uc = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(stFormD[ich]);
                if (uc != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(stFormD[ich]);
                }
            }
            sb = sb.Replace('Đ', 'D');
            sb = sb.Replace('đ', 'd');
            return (sb.ToString().Normalize(NormalizationForm.FormD));
        }

        public static string ToPhoneNumber(this string phone, string format = "")
        {
            return Regex.Replace(phone, @"(\d{4})(\d{3})(\d{3})", $"$1{format}$2{format}$3");
        }
    }
}