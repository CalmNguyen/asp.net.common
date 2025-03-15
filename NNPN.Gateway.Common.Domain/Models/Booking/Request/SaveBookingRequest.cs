using Newtonsoft.Json;
using NNPN.Gateway.Common.Domain.Commons;
using NNPN.Gateway.Common.Domain.Enums;
using NNPN.Gateway.Common.Domain.Models.FareInfo;
using NNPN.Gateway.Common.Domain.Models.Ticket;

namespace NNPN.Gateway.Common.Domain.Models.Booking
{
    public class SaveBookingRequest : SaveBookingReqBase
    {
        public int OrderId { get; set; }
        public DateTime BookingDate { get; set; }

        [JsonConverter(typeof(DateFormatConverter), "yyyy-MM-dd HH:mm")]
        public DateTime? BookingExpired { get; set; }

        [JsonConverter(typeof(DateFormatConverter), "yyyy-MM-dd HH:mm")]
        public DateTime? TimePurchase { get; set; }

        #region Contant account info in Fare

        public string ContactName { get; set; }
        public string ContactPhone { get; set; }
        public string ContactEmail { get; set; }
        public string ContactAddress { get; set; }

        #endregion Contant account info in Fare

        public string PNRChild { get; set; }
        public BookingStatus BookingStatusId { get; set; } = BookingStatus.Reservation;
        public int ItineraryId { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal UnPaidAmount { get; set; }
        public string Note { get; set; }
        public int LogicalReplaceId { get; set; } //for change
        public int PartnerId { get; set; }
        public decimal DisplayFeeAmount { get; set; }
        public decimal RefundFeeAmount { get; set; }
        public List<BookingCustomer> Customers { get; set; }
        public List<BookingFlight> Flights { get; set; }
        public List<BookingFlightDetail> FlightDetails { get; set; }
        public List<FareInfoModel> FareInfos { get; set; }

        //public List<BookingCustomerFareModel> CustomerFares { get; set; }
        public List<BookingServiceModel> Services { get; set; }

        public List<BookingSeatModel> Seats { get; set; }

        //public List<BookingFlightCustomerModel> CustomerFlights { get; set; }
        public List<TicketDetailModel> TicketDetails { get; set; }

        public HistoryActionType HistoryLogType { get; set; } = HistoryActionType.ChangeOtherInfo;
        public string HistoryLogContent { get; set; }
        public bool IsPaid { get; set; }

        /// <summary>
        /// Only for Amadeus System
        /// </summary>
        public string BookingCodeNDC { get; set; }
    }
}