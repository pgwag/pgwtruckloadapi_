using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Lkq.ViewModel.PGWTruckload
{
    public class OrderHistoryViewModel
    {
        [JsonPropertyName("OrderNumber")]
        public string ORDERNO { get; set; }
        [JsonPropertyName("OrderedDate")]
        public DateTime? ORDERDT { get; set; }
        [JsonPropertyName("PONo")]
        public string CUSTPONO { get { return _custPoNo?.ToUpper(); } set { _custPoNo = value?.ToUpper(); } }
        private string _custPoNo;
        [JsonPropertyName("Status")]
        public string ORDERSTATUSCD { get { return _orderstatusCd?.ToUpper(); } set { _orderstatusCd = value?.ToUpper(); } }
        private string _orderstatusCd;
        //[JsonPropertyName("Keyword")]
        public string OLDSHIPTONO { get { return _oldShipTONo?.ToUpper(); } set { _oldShipTONo = value?.ToUpper(); } }
        private string _oldShipTONo;
        [JsonPropertyName("City")]
        public string SHIPTOCITYNM { get { return _shipToCityNm?.ToUpper(); } set { _shipToCityNm = value?.ToUpper(); } }
        private string _shipToCityNm;
        [JsonPropertyName("Pallet")]
        public int? ORDERPALLETQTY { get; set; }
        [JsonPropertyName("CustomerName")]
        public string SHIPTOCUSTNM { get { return _shiptoCustName?.ToUpper(); } set { _shiptoCustName = value?.ToUpper(); } }
        private string _shiptoCustName;
        [JsonPropertyName("InvoiceDate")]
        public DateTime? INVOICEDT { get; set; }
        [JsonPropertyName("InvoiceNumber")]
        public long? INVOICENO { get; set; }
        public List<string> ORDERINFO { get; set; }
        public int? ORDERQTY { get; set; }
        public int? ORIGORDERQTY { get; set; }

    }
}
