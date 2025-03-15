using NNPN.Gateway.Common.Domain.Models.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.SeatMap
{
    public class SeatMapResponse
    {
        public DateTime DepartureDate { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string Operating { get; set; }
        public string SystemCode { get; set; }
        public string CarrierCode { get; set; }
        public string FlightNumber { get; set; }
        public int FlightId { get; set; }
        public List<CabinItemResponse> ListCabin { get; set; }

    }

    public class CabinItemResponse
    {
        public string CabinName { get; set; }
        public string ClassLocation { get; set; }
        public string AirlineDescription { get; set; }
        public List<CabinRowItem> ListRow { get; set; }
    }

    public class CabinRowItem
    {
        public int RowNumber { get; set; }
        public List<SeatItem> ListSeat { get; set; }
    }

    public class SeatItem
    {
        public string ColumnCode { get; set; }
        public int ColumnIndex { get; set; }
        public string Currency { get; set; }
        public bool Enabled { get; set; }
        public string Key { get; set; }
        public List<string> Limitations { get; set; }
        public string Location { get; set; }
        public decimal Price { get; set; }
        public int RowNumber { get; set; }
        public string SeatNumber { get; set; }
        public string SeatCode { get; set; }
        public string SeatName { get; set; }
        public string SeatType { get; set; }
        public bool IsAssign { get; set; }
        public decimal Tax { get; set; }
        public int FlightId { get; set; }
        public string FlightData { get; set; }
        public int SegmentId { get; set; }
        public string SeatSession { get; set; }
        public ServiceItem SeatService { get; set; }
    }
}
