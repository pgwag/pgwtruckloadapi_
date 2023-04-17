using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Lkq.ViewModel.PGWTruckload
{
    public class BreakOrdersViewModel
    {

        [JsonPropertyName("orderNo")]
        public string ORDERNO { get; set; }
        private string _orderStatusCd;
        [JsonPropertyName("orderStatusCd")]
        public string ORDERSTATUSCD { get { return _orderStatusCd?.ToUpper(); } set { _orderStatusCd = value?.ToUpper(); } }
        [JsonPropertyName("orderDt")]
        public string ORDERDT { get; set; }
        private string _custPoNo;
        [JsonPropertyName("custPoNo")]
        public string CUSTPONO { get { return _custPoNo?.ToUpper(); } set { _custPoNo = value?.ToUpper(); } }
        [JsonPropertyName("custNo")]
        public long? CUSTNO { get; set; }
        private string _oldCustNo;
        [JsonPropertyName("Keyword")]
        public string OLDCUSTNO { get { return _oldCustNo?.ToUpper(); } set { _oldCustNo = value?.ToUpper(); } }
        public int? LOADNO { get; set; }
        private string _oldShipToNo;
        [JsonPropertyName("ShipToKeyword")]
        public string OLDSHIPTONO { get { return _oldShipToNo?.ToUpper(); } set { _oldShipToNo = value?.ToUpper(); } }
        private string _shipToCityName;
        [JsonPropertyName("shipToCity")]
        public string SHIPTOCITYNM { get { return _shipToCityName?.ToUpper(); } set { _shipToCityName = value?.ToUpper(); } }
        [JsonPropertyName("MaxWt")]
        public int? LOADMAXWGT { get; set; }
        [JsonPropertyName("MaxPallet")]
        public int? LOADMAXPALLETS { get; set; }

        public List<string> ORDERINFO { get; set; }
        private string _aimbocsProcessing;
        public string AimbocsProcessing { get { return _aimbocsProcessing?.ToUpper(); } set { _aimbocsProcessing = value?.ToUpper(); } }
    }
}
