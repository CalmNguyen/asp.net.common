using NNPN.Gateway.Common.Domain.Models.FareInfo;
using NNPN.Gateway.Common.Domain.Models.Flight;

namespace NNPN.Gateway.Common.Domain.Models.Booking
{
    public class BookingVerifyData
    {
        public FarePricing FareInfo { get; set; }
        public List<BookingCustomer> CustomerInfos { get; set; }
        public List<FlightResponse> Flights { get; set; }
    }
}
