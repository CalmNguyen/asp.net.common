using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Flight
{
    public class SearchFlightRequest : SaveBookingReqBase
    {
        public List<SearchSegment> Segments { get; set; }
        public List<SearchPassenger> PassengerRequired { get; set; }
        public string Cabin { get; set; }
        public string PromoCode { get; set; }
        /// <summary>
        /// ItineraryType
        /// </summary>
        public int Itinerary { get; set; }
        public bool International { get; set; }
        public string Currency { get; set; }
    }
    public class SearchSegment
    {
        public DateTime FlightDate { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
    }
    public class SearchPassenger
    {
        public int PassengerTypeId { get; set; }
        public int SeatsRequired { get; set; }
    }
}
