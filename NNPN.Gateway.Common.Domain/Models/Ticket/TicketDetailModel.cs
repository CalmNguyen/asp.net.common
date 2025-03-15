using Newtonsoft.Json;
using NNPN.Gateway.Common.Domain.Commons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Ticket
{
    public class TicketDetailModel
    {
        public int PersonOrgId { get; set; }
        public string TicketNumber { get; set; }

        [JsonConverter(typeof(DateFormatConverter), "yyyy-MM-dd HH:mm")]
        public DateTime? IssueDate { get; set; }

        public DateTime? OriginalTicketIssueDate { get; set; }
        public string EndorsementAndRestrictions { get; set; }
        public string FareString { get; set; }
        public string TicketingOfficeCode { get; set; }
        public string CouponDetails { get; set; }
        public string AgencyLocation { get; set; }
        public string AgentSine { get; set; }
        public int TicketStatus { get; set; }
    }
}