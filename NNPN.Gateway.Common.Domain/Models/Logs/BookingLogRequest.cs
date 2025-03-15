using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Logs
{
    public class BookingLogRequest : SaveBookingReqBase
    {
        public string TokenKey { get; set; }
        public string RequestAction { get; set; }
        public string RequestActionUrl { get; set; }
        public string RequestServiceUrl { get; set; }
        public string RequestXML { get; set; }
        public string ResponseXML { get; set; }
        public int ResponseCode { get; set; }
        public TimeSpan ResponseDuration { get; set; }
        public string ErrorMessage { get; set; }
        public string ErrorCode { get; set; }
    }
}
