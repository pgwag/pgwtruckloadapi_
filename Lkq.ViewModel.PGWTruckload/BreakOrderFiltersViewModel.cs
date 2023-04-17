using System.Text.Json.Serialization;

namespace Lkq.ViewModel.PGWTruckload
{
    public class BreakOrderFiltersViewModel
    {
        private string _order_No;
        [JsonPropertyName("orderNum")]
        public string order_No { get { return _order_No?.ToUpper(); } set { _order_No = value?.ToUpper(); } }
        private string _order_StatusCd;
        [JsonPropertyName("status")]
        public string order_StatusCd { get { return _order_StatusCd?.ToUpper(); } set { _order_StatusCd = value?.ToUpper(); } }
        private string _order_Dt;
        [JsonPropertyName("orderedDt")]
        public string order_Dt { get { return _order_Dt?.ToUpper(); } set { _order_Dt = value?.ToUpper(); } }
        private string _cust_PoNo;
        [JsonPropertyName("poNo")]
        public string cust_PoNo { get { return _cust_PoNo?.ToUpper(); } set { _cust_PoNo = value?.ToUpper(); } }
        [JsonPropertyName("custNum")]
        public long? cust_No { get; set; }
        [JsonPropertyName("loadNum")]
        public int? load_No { get; set; }
        private string _old_ShipToNo;
        [JsonPropertyName("shipTokeyword")]
        public string old_ShipToNo { get { return _old_ShipToNo?.ToUpper(); } set { _old_ShipToNo = value?.ToUpper(); } }
        private string _shipTo_CityNm;
        [JsonPropertyName("city")]
        public string shipTo_CityNm { get { return _shipTo_CityNm?.ToUpper(); } set { _shipTo_CityNm = value?.ToUpper(); } }
        [JsonPropertyName("maxWgt")]
        public int? load_MaxWgt { get; set; }
        [JsonPropertyName("maxPallets")]
        public int? load_MaxPallets { get; set; }
        private string _old_CustNo;
        [JsonPropertyName("Keyword")]
        public string Old_CustNo { get { return _old_CustNo?.ToUpper(); } set { _old_CustNo = value?.ToUpper(); } }
    }
}
