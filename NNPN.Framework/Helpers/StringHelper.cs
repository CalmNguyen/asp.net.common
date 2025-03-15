using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace NNPN.Framework.Helpers
{
    public static class StringHelper
    {
        public const string DateVietNameseFormat = "dd/MM/yyyy";
        public const string DatetimeAllServer = "yyyy/MM/dd";
        public const string DatetimeFullServer = "yyyy/MM/dd HH:mm";
        public const string EXCEL_EXTEND = ".xlsx";
        public const int EXCEL_TITLE_FONT_SIZE = 14; // Size font title
        public const string DateTimeFormat = "dd/MM/yyyy HH:mm:ss";
        public const string DateTimeNoSecondFormat = "dd/MM/yyyy HH:mm";
        public const string DateTimeShortFormat = "dd/MM/yyyy";
        public const string ExcelDateTimeFormat = "dd/MM/yyyy HH:mm:ss";

        /// <summary>
        /// Convert list object into xml string
        /// </summary>
        /// <typeparam name="T">Object type</typeparam>
        /// <param name="obj">Object data</param>
        /// <returns></returns>
        public static string ObjectToXML<T>(List<T> obj)// where T : new()
        {
            XmlSerializer xsSubmit = new XmlSerializer(typeof(List<T>));

            XmlDocument doc = new XmlDocument();

            System.IO.StringWriter sww = new System.IO.StringWriter();
            XmlWriter writer = XmlWriter.Create(sww);
            xsSubmit.Serialize(writer, obj);
            var xml = sww.ToString(); // Your xml
            return xml;
        }

        public static string RemoveSpace(string title)
        {
            Regex rgx = new Regex("[^a-zA-Z0-9 ]");
            title = rgx.Replace(title, "");

            title = title.ToLower().Trim();
            title = title.Replace(" ", "-");
            return title;
        }
    }
}                                                     
