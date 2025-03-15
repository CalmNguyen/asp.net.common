namespace NNPN.Framework.Models
{
    public class BaseListModel
    {
        public string SearchText { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}