using System.ComponentModel;

namespace NNPN.Gateway.Common.Domain.Enums
{
    public enum ItineraryType
    {
        [Description("ONEWAY")]
        OW = 1,
        [Description("ROUNDTRIP")]
        RT = 2,
        [Description("MULTITRIP")]
        MT = 3
    }
}
