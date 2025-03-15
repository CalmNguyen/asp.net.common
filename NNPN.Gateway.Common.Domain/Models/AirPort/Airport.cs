namespace NNPN.Gateway.Common.Domain.Models.AirPort
{
    public class Airport
    {
        public string AirPortCode { get; set; }
        public string AirPortName { get; set; }
        public string AirPortNameEn { get; set; }
        public string CityName { get; set; }
        public string CityNameEn { get; set; }
        public string PostalCode { get; set; }
        public string Prefix { get; set; }
        public string RegionCode { get; set; }
        public string Region { get; set; }
        public string RegionEn { get; set; }
        public bool International { get; set; }
        public int GeoCountryId { get; set; }
        public string GeoCountryCode { get; set; }
        public string GeoCountryName { get; set; }
        public bool IsTopSearch { get; set; }
    }
}
