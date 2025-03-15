using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Framework.Logging.Entities
{
    public class LogData
    {
        public string ModuleName { get; set; }

        public LogSeverity Severity { get; set; }

        public string Message { get; set; }

        public string SysMessage { get; set; }

        public string UserId { get; set; }

        public string UserName { get; set; }

        public string Exception { get; set; }

        public DateTime LogDate { get; set; }

        public String SeverityString
        {
            get { return Severity.ToString("G"); }
        }
    }
}
