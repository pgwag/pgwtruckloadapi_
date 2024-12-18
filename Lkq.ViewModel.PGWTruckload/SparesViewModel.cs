using System.Text.Json.Serialization;

namespace Lkq.ViewModel.PGWTruckload
{
    public class SparesViewModel
    {
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public string OrderTypeCd { get { return _orderTypeCd?.ToUpper(); } set { _orderTypeCd = value?.ToUpper(); } }
        private string _orderTypeCd;
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public bool? PalletRoundingInd { get; set; }
        public int? MaxPalletsQty { get; set; }
        public int? MaxWeight { get; set; }
        public int? LeadTmCd { get; set; }
        public string LeadTmName { get { return _leadTimeNm?.ToUpper(); } set { _leadTimeNm = value?.ToUpper(); } }
        private string _leadTimeNm;
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        [JsonPropertyName("fullsteelrepack")]
        public string FullSteelRackInd { get { return _fullstellpackind?.ToUpper(); } set { _fullstellpackind = value?.ToUpper(); } }
        private string _fullstellpackind;
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public bool? InterchgInd { get; set; }
        public string BusAnalystUserIdNo { get { return _businessanalystUserId?.ToUpper(); } set { _businessanalystUserId = value?.ToUpper(); } }
        private string _businessanalystUserId;
        public string BillToNo { get { return _billToNo?.ToUpper(); } set { _billToNo = value?.ToUpper(); } }
        private string _billToNo;

        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public bool? InvoiceByPO { get; set; }

        private string _customerCategory;       
        public string CustomerCategory { get { return _customerCategory?.ToUpper(); } set { _customerCategory = value?.ToUpper(); } }
    }
}
