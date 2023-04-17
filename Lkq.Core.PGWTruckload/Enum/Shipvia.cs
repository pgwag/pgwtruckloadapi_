using System.Text.Json.Serialization;

namespace Lkq.Core.PGWTruckload.Enum
{
    public enum Shipvia
    {
        [JsonPropertyName("Truck Load")]
        TruckLoad,
        [JsonPropertyName("Customer Pickup")]
        CustomerPickup,
        [JsonPropertyName("Ocean Freight")]
        OceanFreight,
        [JsonPropertyName("Air Freight")]
        AirFreight,
        [JsonPropertyName("LTL")]
        LTL,
    }
}
