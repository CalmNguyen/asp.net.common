using System;
using System.Text;

namespace NNPN.Framework.Helpers
{
    public sealed partial class StringHelpers
    {
        public const string DatePickerFormat = "dd-MM-yyyy";

        public const string DateShortFormat = "dd/MM/yyyy";

        public const string EnglishDateShortFormat = "MM/dd/yyyy";

        public const string DateTimeFormat = "dd/MM/yyyy HH:mm:ss";

        public const string DateTimeShortFormat = "dd/MM/yyyy hh:mm:ss tt";

        public const string DateTimeNoSecondFormat = "dd/MM/yyyy HH:mm";

        public const string ServerAllDateFormat = "yyyy/MM/dd";

        public const string ExcelTextFormat = @"\@";

        public const string ExcelDateTimeFormat = @"dd\/mm\/yyyy\ hh\:mm\:ss\ AM\/PM";

        public const string ExcelDateFormat = @"dd\/mm\/yyyy";

        public const string ExcelNumberFormat = @"\#\,\###";

        public const string Page = "p";

        public const string uniChars = "àáảãạâầấẩẫậăằắẳẵặèéẻẽẹêềếểễệđìíỉĩịòóỏõọôồốổỗộơờớởỡợùúủũụưừứửữựỳýỷỹỵÀÁẢÃẠÂẦẤẨẪẬĂẰẮẲẴẶÈÉẺẼẸÊỀẾỂỄỆĐÌÍỈĨỊÒÓỎÕỌÔỒỐỔỖỘƠỜỚỞỠỢÙÚỦŨỤƯỪỨỬỮỰỲÝỶỸỴÂĂĐÔƠƯ";

        public const string KoDauChars = "aaaaaaaaaaaaaaaaaeeeeeeeeeeediiiiiooooooooooooooooouuuuuuuuuuuyyyyyaaaaaaaaaaaaaaaaaeeeeeeeeeeediiiooooooooooooooooooouuuuuuuuuuuyyyyyaadoou";

        public static string UnicodeToKoDau(string s)
        {
            string retVal = String.Empty;
            int pos;
            for (int i = 0; i < s.Length; i++)
            {
                pos = uniChars.IndexOf(s[i].ToString());
                if (pos >= 0)
                    retVal += KoDauChars[pos];
                else
                    retVal += s[i];
            }
            return retVal;
        }

        public static string UnicodeToKoDauAndGach(string s)
        {
            if (string.IsNullOrEmpty(s))
                return string.Empty;
            string retVal = String.Empty;
            int pos;

            for (int i = 0; i < s.Length; i++)
            {
                pos = uniChars.IndexOf(s[i].ToString());
                if (pos >= 0)
                    retVal += KoDauChars[pos];
                else
                    retVal += s[i];
            }
            String temp = retVal;
            for (int i = 0; i < retVal.Length; i++)
            {
                pos = Convert.ToInt32(retVal[i]);
                if (!((pos >= 97 && pos <= 122) || (pos >= 65 && pos <= 90) || (pos >= 48 && pos <= 57) || pos == 32))
                    temp = temp.Replace(retVal[i].ToString(), string.Empty);
            }
            temp = temp.Replace(" ", "-");
            while (temp.EndsWith("-"))
                temp = temp.Substring(0, temp.Length - 1);

            while (temp.IndexOf("--") >= 0)
                temp = temp.Replace("--", "-");

            retVal = temp;

            return retVal.ToLower();
        }

        public static string ConvertVNtoEN(string searchtext)
        {
            if (string.IsNullOrEmpty(searchtext))
            {
                return searchtext;
            }

            const string TextToFind = "áàảãạâấầẩẫậăắằẳẵặđéèẻẽẹêếềểễệíìỉĩịóòỏõọôốồổỗộơớờởỡợúùủũụưứừửữựýỳỷỹỵÁÀẢÃẠÂẤẦẨẪẬĂẮẰẲẴẶĐÉÈẺẼẸÊẾỀỂỄỆÍÌỈĨỊÓÒỎÕỌÔỐỒỔỖỘƠỚỜỞỠỢÚÙỦŨỤƯỨỪỬỮỰÝỲỶỸỴ";
            const string TextToReplace = "aaaaaaaaaaaaaaaaadeeeeeeeeeeeiiiiiooooooooooooooooouuuuuuuuuuuyyyyyAAAAAAAAAAAAAAAAADEEEEEEEEEEEIIIIIOOOOOOOOOOOOOOOOOUUUUUUUUUUUYYYYY";

            int index = -1;
            while ((index = searchtext.IndexOfAny(TextToFind.ToCharArray())) != -1)
            {
                int index2 = TextToFind.IndexOf(searchtext[index]);
                searchtext = searchtext.Replace(searchtext[index], TextToReplace[index2]);
            }

            return searchtext;
        }

        /// <summary>
        /// Replace special char to empty. Include (',~,@,#,%,$,^,&,*,;,',\,|)
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string ReplaceSpecChar(string value)
        {
            var data = new object[] { "'", "~", "@", "#", "$", "%", "^", "&", "*", ";", "/", "\\", "|" };

            foreach (var item in data)
            {
                if (value.IndexOf(item.ToString()) > -1)
                {
                    value = value.Replace(item.ToString(), "");
                }
            }

            return value;
        }

        /// <summary>
        /// Replace special char to empty. Include (',~,@,#,%,$,^,&,*,;,',\,|)
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string ReplaceSpecCharSearch(string value)
        {
            var data = new object[] { "~", "@", "#", "$", "%", "^", "&", "*", ";", "/", "\\", "|", "-", "_", "+" };

            foreach (var item in data)
            {
                if (value.IndexOf(item.ToString()) > -1)
                {
                    value = value.Replace(item.ToString(), " ");
                }
            }

            return value;
        }

        /// <summary>
        /// Xóa kí tự đặc biệt khi tạo tài khoản
        /// </summary>
        /// <param name="username">The username.</param>
        /// <returns></returns>
        /// <created>12/4/2014 2:58 PM</created>
        public static string ReplaceStringUserName(string username)
        {
            return ConvertVNtoEN(ReplaceSpecChar(username)).ToLower();
        }

        /// <summary>
        /// Replace special char to empty by acsii regex
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string RemoveSpecialCharacters(string str)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in str)
            {
                if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == ' ')
                {
                    sb.Append(c);
                }
            }
            return sb.ToString().Trim();
        }

        /// <summary>
        /// Remove html tag from string
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public static string removeHTMLTag(string values)
        {
            values = System.Text.RegularExpressions.Regex.Replace(values, "<.*?>", string.Empty);
            return values;
        }

        /// <summary>
        /// Check string contain html tag
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public static bool hasHtmlTag(string values)
        {
            return new System.Text.RegularExpressions.Regex("<.*?>").IsMatch(values);
        }

        public static string CreateRandomPassword(int passwordLength)
        {
            string allowedChars = "abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNOPQRSTUVWXYZ0123456789!@$?_-";
            char[] chars = new char[passwordLength];
            Random rd = new Random();

            for (int i = 0; i < passwordLength; i++)
            {
                chars[i] = allowedChars[rd.Next(0, allowedChars.Length)];
            }

            return new string(chars);
        }

        public static string TruncateAtWord(string input, int length)
        {
            if (input == null || input.Length < length)
                return input;
            int iNextSpace = input.LastIndexOf(" ", length);
            return string.Format("{0}...", input.Substring(0, (iNextSpace > 0) ? iNextSpace : length).Trim());
        }

        /// <summary>
        /// Replace cac ki tu dac biet
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static string ReplaceDangerousFileName(string fileName)
        {
            return fileName.Replace("&", "")
                .Replace("?", "")
                .Replace("*", "")
                .Replace("$", "")
                .Replace("!", "")
                .Replace("\r", "")
                .Replace("\n", "")
                .Replace("%", "")
                .Replace("!", "")
                .Replace("../", "")
                .Replace("..\\", "")
                .Replace("..", "");
        }
    }
}