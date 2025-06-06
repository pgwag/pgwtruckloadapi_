using System;
using System.Text.Json.Serialization;

namespace Lkq.ViewModel.PGWTruckload
{
    public class OrderDetailsViewModel
    {
        public string OrderNo { get; set; }
        public string OrderStatusCd { get { return _orderstatusCd?.ToUpper(); } set { _orderstatusCd = value?.ToUpper(); } }
        private string _orderstatusCd;
        private string _orderStatusCd;
        public DateTime? OrderDt { get; set; }
        public string CustPoNo { get { return _custPoNo?.ToUpper(); } set { _custPoNo = value?.ToUpper(); } }
        private string _custPoNo;
        public string CreditMemoCd { get { return _creditMemoCd?.ToUpper(); } set { _creditMemoCd = value?.ToUpper(); } }
        private string _creditMemoCd;
        
        public string ShipToCityNm { get { return _shipToCityNm?.ToUpper(); } set { _shipToCityNm = value?.ToUpper(); } }
        private string _shipToCityNm;
        public int? OrderPalletQty { get; set; }
        public string ShipToAddr1 { get { return _shipTOAddr1?.ToUpper(); } set { _shipTOAddr1 = value?.ToUpper(); } }
        private string _shipTOAddr1;
        public string ShipToAddr2 { get { return _shipToAddr2?.ToUpper(); } set { _shipToAddr2 = value?.ToUpper(); } }
        private string _shipToAddr2;
        public string ShipToAddr3 { get { return _shipTOAddr3?.ToUpper(); } set { _shipTOAddr3 = value?.ToUpper(); } }
        private string _shipTOAddr3;
        public string ShipToCountryCd { get { return _shipToCountryCd?.ToUpper(); } set { _shipToCountryCd = value?.ToUpper(); } }
        private string _shipToCountryCd;
        public string ShipToCountryNm { get { return _shipToCountryNm?.ToUpper(); } set { _shipToCountryNm = value?.ToUpper(); } }
        private string _shipToCountryNm;
        public string ShipToStateCd { get { return _shipToStateCd?.ToUpper(); } set { _shipToStateCd = value?.ToUpper(); } }
        private string _shipToStateCd;
        public string StateName { get { return _stateName?.ToUpper(); } set { _stateName = value?.ToUpper(); } }
        private string _stateName;
        public string ShipToZipCd { get { return _ShipTOZipCd?.ToUpper(); } set { _ShipTOZipCd = value?.ToUpper(); } }
        private string _ShipTOZipCd;
        public string RoutingDesc { get { return _routingDesc?.ToUpper(); } set { _routingDesc = value?.ToUpper(); } }
        private string _routingDesc;
        public DateTime? RequestedDt { get; set; }
        public long? PhoneNo { get; set; }
        public string AllowBackOrders { get { return _allowBackOrders?.ToUpper(); } set { _allowBackOrders = value?.ToUpper(); } }
        private string _allowBackOrders;
        public string SalesmanNm { get { return _salesManName?.ToUpper(); } set { _salesManName = value?.ToUpper(); } }
        private string _salesManName;
        public int? TaxCd { get; set; }
        [JsonPropertyName("CustDisPer")]
        public decimal? Discount { get; set; }
        public string PriceTypeCd { get { return _priceTypeCd?.ToUpper(); } set { _priceTypeCd = value?.ToUpper(); } }
        private string _priceTypeCd;
        public int? AddOn1Cd { get; set; }
        public int? AddOn2Cd { get; set; }
        public int? AddOn3Cd { get; set; }
        public string OrderTypeCd { get { return _orderTypeCd?.ToUpper(); } set { _orderTypeCd = value?.ToUpper(); } }
        private string _orderTypeCd;
        public string DestCd { get { return _destCd?.ToUpper(); } set { _destCd = value?.ToUpper(); } }
        private string _destCd;
        public string CustDestCd { get { return _custDestCd?.ToUpper(); } set { _custDestCd = value?.ToUpper(); } }
        private string _custDestCd;
        public string ProgramId { get { return _programId?.ToUpper(); } set { _programId = value?.ToUpper(); } }
        private string _programId;
        public string ProgramOrderId { get { return _programOrderId?.ToUpper(); } set { _programOrderId = value?.ToUpper(); } }
        private string _programOrderId;
        public DateTime? InvoiceDt { get; set; }
        public long? InvoiceNo { get; set; }
        public DateTime? ShipDt { get; set; }
        public string FullSteelRackInd { get { return _fullSteelRackInd?.ToUpper(); } set { _fullSteelRackInd = value?.ToUpper(); } }
        private string _fullSteelRackInd;
        // Alt contact details
        public string AltContact { get { return _altContact?.ToUpper(); } set { _altContact = value?.ToUpper(); } }
        private string _altContact;
        public string AltEmailAddr { get { return _altEmailAddr?.ToUpper(); } set { _altEmailAddr = value?.ToUpper(); } }
        private string _altEmailAddr;
        public string AltFax { get { return _altFax?.ToUpper(); } set { _altFax = value?.ToUpper(); } }
        private string _altFax;
        public string AltIntlFax { get { return _altIntlFax?.ToUpper(); } set { _altIntlFax = value?.ToUpper(); } }
        private string _altIntlFax;
        public string AltIntlPhone { get { return _altIntlPhone?.ToUpper(); } set { _altIntlPhone = value?.ToUpper(); } }
        private string _altIntlPhone;
        public string AltPhoneNo { get { return _altPhoneNo?.ToUpper(); } set { _altPhoneNo = value?.ToUpper(); } }
        private string _altPhoneNo;
        public string CreditMemoReasonCd { get { return _creditMemoReasonCd?.ToUpper(); } set { _creditMemoReasonCd = value?.ToUpper(); } }
        private string _creditMemoReasonCd;
        public string CreditDebitInd { get { return _creditDebitInd?.ToUpper(); } set { _creditDebitInd = value?.ToUpper(); } }
        private string _creditDebitInd;

        private string _custNm;
        public string CustNm { get { return _custNm?.ToUpper(); } set { _custNm = value?.ToUpper(); } }
        public string CreditMemoReasonDesc { get { return _creditMemoReasonDesc?.ToUpper(); } set { _creditMemoReasonDesc = value?.ToUpper(); } }
        private string _creditMemoReasonDesc;

        public string EosSourceFileName { get; set; }
    }
}
