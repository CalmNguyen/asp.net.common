using NNPN.Gateway.Common.Domain.Models.AirFlightInfo;

namespace NNPN.Gateway.Common.Domain.Models.Flight
{
    public class GetFlightDetailResponse
    {
        public List<FlightInfoCustom> Flights { get; set; }
    }
}
