using NNPN.Gateway.Common.Domain.Models.Booking;
using NNPN.Gateway.Common.Domain.Models.FareInfo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Flight
{
    public class SearchFlightChangeRequest : SaveBookingReqBase
    {
        public List<SearchSegment>? Segments { get; set; }
        public List<BookingFlight>? Flights { get; set; }
        public List<SearchPassenger> PassengerRequired { get; set; }

    }
}
