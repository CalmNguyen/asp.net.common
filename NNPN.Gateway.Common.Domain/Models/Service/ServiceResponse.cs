using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Service
{
    public class ServiceResponse
    {
        public string SessionData { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public DateTime FlightDate { get; set; }
        public string SesionKey { get; set; }
        public List<ServiceItem> ListService { get; set; }
    }
    public class ServiceItem
    {
        public string? Key { get; set; }
        public string? SystemCode { get; set; }
        public string? CarrierCode { get; set; }
        public int PersonOrgId { get; set; }
        public string? PersonOrgIdConfirmed { get; set; }
        public int ServiceId { get; set; }
        public string? ServiceCode { get; set; }
        public string? ServiceName { get; set; }
        public string? ServiceDescription { get; set; }
        public string? ReasonForIssuance { get; set; }
        public string? GroupCode { get; set; }
        public decimal ServiceAmount { get; set; }
        public decimal ServiceVATAmount { get; set; }
        public decimal ServiceTotalAmount
        {
            get { return ServiceAmount + ServiceVATAmount; }
        }
        public int CategoryId { get; set; }
        public string CurrencyCode { get; set; }
        public string? Unit { get; set; }
        public bool Refundable { get; set; }
        public int CutoffHours { get; set; }
        public int FlightId { get; set; }
        public string? FlightData {  get; set; }
        public int SegmentId { get; set; }
        public string? SegmentCode { get; set; }
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public int BaggageNumber { get; set; }
        public DateTime DepartureDate { get; set; }
        public int ServiceType { get; set; }
        public int PassengerTypeId { get; set; }
        public int PassengerIdx { get; set; }
    }
}
