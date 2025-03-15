using NNPN.Framework.Helpers;
using NNPN.Framework.Helpers.Extensions;
using NNPN.Framework.Logging.Helpers;
using System;
using System.IO;
using System.Text;
using System.Xml;

namespace NNPN.Framework.Logging
{
    public enum SystemLogSource
    {
        SystemRuntime = 0,
        DatabaseConnection = 1,
        RedisCaching = 2,
        SerializeObject = 3,
        ApiClient = 4,
        ApiListener = 5,
        CachingService = 6,
        Presentation = 7,
        Other = 8
    }

    public sealed partial class LoggingManager
    {
        #region Constants

        private const string XML_ERRORLOG = "errorlog";

        private const string XML_EXCEPTION = "exception";

        private const string XML_EXCEPTION_TIME = "time";

        private const string XML_EXCEPTION_DESCRIPTION = "description";

        private const string XML_EXCEPTION_METHOD = "method";

        private const string XML_EXCEPTION_HELPLINK = "helplink";

        private const string XML_EXCEPTION_TRACE = "trace";

        #endregion Constants

        #region Settings

        private bool IsEnableWriteLog = false;
        private string dateFormatLogFile = "yyyy_MM_dd_hh_tt";
        private const string logPath = "LoggingSync";


        private string SystemLogPath
        {
            get
            {
                return LoggingHelpers.GetAppSetting("Enow.LogSystem.Path");
            }
        }


        #endregion Settings

        #region System IO

        private string GetPrefixPath(SystemLogSource source)
        {
            string subpath;
            switch (source)
            {
                case SystemLogSource.SystemRuntime:
                    subpath = "SystemRuntime";
                    break;

                case SystemLogSource.DatabaseConnection:
                    subpath = "DatabaseConnection";
                    break;

                case SystemLogSource.RedisCaching:
                    subpath = "RedisCaching";
                    break;

                case SystemLogSource.SerializeObject:
                    subpath = "SerializeObject";
                    break;

                case SystemLogSource.ApiClient:
                    subpath = "ApiClient";
                    break;

                case SystemLogSource.ApiListener:
                    subpath = "ApiListener";
                    break;

                case SystemLogSource.Presentation:
                    subpath = "Presentation";
                    break;

                default:
                    if (source.ToString().ToLowerInvariant().Contains("api"))
                    {
                        subpath = source.ToString();
                    }
                    else
                    {
                        subpath = "Other";
                    }
                    break;
            }
            return string.Concat(subpath, "Error_");
        }

        private void CreateDirectory(string path)
        {
            if (!Directory.Exists((path)))
            {
                Directory.CreateDirectory((path));
            }
        }

        private void CreateLogFile(string FileLog)
        {
            if (!File.Exists(FileLog))
            {
                using (XmlWriter xmlWriter = new XmlTextWriter(FileLog, Encoding.UTF8))
                {
                    xmlWriter.WriteStartDocument(true);
                    xmlWriter.WriteElementString(XML_ERRORLOG, "");
                }
            }
        }

        #endregion System IO

        #region Constructor

        public LoggingManager()
        {
            var systemLogEnable = LoggingHelpers.GetAppSetting("Enow.LogSystem.IsLogFile");
            if (systemLogEnable != null)
            {
                IsEnableWriteLog = systemLogEnable.ToLower().Equals("1");
            }
        }

        #endregion Constructor

        #region Write Exception To XML

        public bool WriteLogToXmlByException(System.Exception e, string apiName)
        {
            bool IsWritten = true;
            if (!IsEnableWriteLog) { return IsWritten; }
            string subpath = apiName.Replace(" ", "");
            return WriteLogToFile(e, subpath);
        }

        public bool WriteLogToXmlByException(System.Exception e, SystemLogSource source)
        {
            bool IsWritten = true;
            if (!IsEnableWriteLog) { return IsWritten; }
            string subpath = GetPrefixPath(source);
            return WriteLogToFile(e, subpath);
        }

        private bool WriteLogToFile(System.Exception e, string subpath)
        {
            bool IsWritten = true;

            try
            {
                string FileLog;
                string strOriginal = null;
                CreateDirectory(SystemLogPath);

                FileLog = (SystemLogPath + subpath + "LogException-" + DateTime.Now.ToString(dateFormatLogFile) + ".log");

                CreateLogFile(FileLog);

                XmlTextReader xmlReader = new XmlTextReader(FileLog);
                xmlReader.WhitespaceHandling = WhitespaceHandling.None;
                //Moves the reader to the root element.
                // skip <?xml version="1.0" ...
                xmlReader.MoveToContent();
                strOriginal = xmlReader.ReadInnerXml();
                xmlReader.Close();
                // write new document
                using (XmlTextWriter xmlWriter = new XmlTextWriter(FileLog, System.Text.Encoding.UTF8))
                {
                    xmlWriter.WriteStartDocument();
                    xmlWriter.WriteStartElement(XML_ERRORLOG);
                    // write original content
                    xmlWriter.WriteRaw(strOriginal);

                    WriteException(e, xmlWriter);
                    xmlWriter.WriteEndElement();
                }
            }
            catch
            {
                IsWritten = false;
            }

            return IsWritten;
        }

        private void WriteException(Exception e, XmlWriter xmlWriter)
        {
            if (!IsEnableWriteLog) { return; }

            xmlWriter.WriteStartElement(XML_EXCEPTION);
            xmlWriter.WriteElementString(XML_EXCEPTION_TIME, System.DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt"));
            // write the description of exeption
            xmlWriter.WriteElementString(XML_EXCEPTION_DESCRIPTION, e.Message);
            // method where exception was thrown
            if (e.TargetSite != null)
                xmlWriter.WriteElementString(XML_EXCEPTION_METHOD, e.TargetSite.ToString());
            // help link
            if (e.HelpLink != null)
                xmlWriter.WriteElementString(XML_EXCEPTION_HELPLINK, e.HelpLink);
            // call stack trace
            xmlWriter.WriteStartElement(XML_EXCEPTION_TRACE);
            xmlWriter.WriteString(e.StackTrace);
            xmlWriter.WriteEndElement();
        }

        #endregion Write Exception To XML
    }
}