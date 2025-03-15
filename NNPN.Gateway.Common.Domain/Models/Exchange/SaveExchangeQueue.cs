using Newtonsoft.Json;
using NNPN.Gateway.Common.Domain.Commons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Exchange
{
    public class SaveExchangeQueue : SaveBookingReqBase
    {
        [JsonConverter(typeof(DateFormatConverter), "yyyy-MM-dd HH:mm")]
        public DateTime ExpiredTime { get; set; }
        public string JsonData { get; set; }
    }
}
