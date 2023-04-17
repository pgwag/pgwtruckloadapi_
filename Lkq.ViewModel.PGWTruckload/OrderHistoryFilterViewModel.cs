using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Lkq.ViewModel.PGWTruckload
{
    public class OrderHistoryFilterViewModel
    {
        [StringLength(6)]
        [JsonPropertyName("OrderNumber")]
        public string order_No { get; set; }
        [JsonPropertyName("OrderedDate")]
        public string order_Dt { get { return _orderDt?.ToUpper(); } set { _orderDt = value?.ToUpper(); } }
        private string _orderDt;
        [MinLength(3)]
        [JsonPropertyName("PONo")]
        public string cust_PONo { get { return _cust_PoNo?.ToUpper(); } set { _cust_PoNo = value?.ToUpper(); } }
        private string _cust_PoNo;
        [MinLength(3)]
        [JsonPropertyName("Keyword")]
        public string cust_Keyword { get { return _custKeyword?.ToUpper(); } set { _custKeyword = value?.ToUpper(); } }
        private string _custKeyword;
        [MinLength(3)]
        [JsonPropertyName("City")]
        public string city { get { return _city?.ToUpper(); } set { _city = value?.ToUpper(); } }
        private string _city;
        [JsonPropertyName("Pallet")]
        public int? pallet { get; set; }
        [MinLength(3)]
        [JsonPropertyName("CustomerName")]
        public string custName { get { return _custName?.ToUpper(); } set { _custName = value?.ToUpper(); } }
        private string _custName;
        [JsonPropertyName("InvoiceDate")]
        public string invoice_Dt { get { return _invoiceDt?.ToUpper(); } set { _invoiceDt = value?.ToUpper(); } }
        private string _invoiceDt;
        [JsonPropertyName("InvoiceNumber")]
        public long? invoice_No { get; set; }
        public string orderStatus { get { return _orderstatusCd?.ToUpper(); } set { _orderstatusCd = value?.ToUpper(); } }
        private string _orderstatusCd;
        public int? orderQty { get; set; }
        public int? origOrderQty { get; set; }
    }
}
