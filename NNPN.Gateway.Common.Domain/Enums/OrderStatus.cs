namespace NNPN.Gateway.Common.Domain.Enums
{
    public enum OrderStatus
    {
        Create = 100,
        Paid = 200,
        IssueTicket = 210,
        Processing = 300,
        Void = 400,
        Expire = 500,
        Cancel = 600,
        Error = 700,
        CreateAndIssueTicket = 800
    }
}
