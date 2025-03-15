namespace NNPN.Gateway.Common.Domain.Models.Booking
{
    public class SplitTicketRequest : SaveReqBase
    {        
        public List<SplitTicketPassenger> SplitPassengers { get; set; }
        public int PartnerId { get; set; }
        public string IPAddress { get; set; }
    }

    public class SplitTicketPassenger
    {
        public string PersonOrgId { get; set; }
    }
}
