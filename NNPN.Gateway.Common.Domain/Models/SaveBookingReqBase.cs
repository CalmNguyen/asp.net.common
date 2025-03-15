using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models
{
    public class SaveBookingReqBase : SaveReqBase
    {
        /// <summary>
        /// Optional incase Request Unique Item.
        /// Contain Key or Code string which Id by Int can NOT behavior
        /// </summary>
        public string? TrackId { get; set; }

        /// <summary>
        /// Required for 
        /// </summary>
        public string? CarrierCode { get; set; }
        public string? SystemCode { get; set; }
        public string? BookingCode { get; set; }
        public int CentralId { get; set; } = 1;

        public bool IsForceProcess { get; set; } = false;
    }
}
