using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lkq.ViewModel.PGWTruckload
{
    public class OrderAltHeaderViewModel
    {
        public int OrderNo { get; set; }
        public string OrderTypeCd { get { return _orderTypeCd?.ToUpper(); } set { _orderTypeCd = value?.ToUpper(); } }
        private string _orderTypeCd;
        public string OrderSourceCd { get { return _orderSourceCd?.ToUpper(); } set { _orderSourceCd = value?.ToUpper(); } }
        private string _orderSourceCd;
        public DateTime? OrderDt { get; set; }       
        public DateTime? ShipDt { get; set; }
        public string OldShipToNo { get { return _oldShipToNo?.ToUpper(); } set { _oldShipToNo = value?.ToUpper(); } }
        private string _oldShipToNo;
        public string ShipToCustNm { get { return _shipTOCustNm?.ToUpper(); } set { _shipTOCustNm = value?.ToUpper(); } }
        private string _shipTOCustNm;

        public string CustomerName { get { return _customerName?.ToUpper(); } set { _customerName = value?.ToUpper(); } }
        private string _customerName;
        public string ProgramId { get { return _programId?.ToUpper(); } set { _programId = value?.ToUpper(); } }
        private string _programId;
        public string ProgramOrderId { get { return _programOrderId?.ToUpper(); } set { _programOrderId = value?.ToUpper(); } }
        private string _programOrderId;
        public string PaymtTermsCd { get { return _paymntTermsCd?.ToUpper(); } set { _paymntTermsCd = value?.ToUpper(); } }
        private string _paymntTermsCd;
        public int? LeadTimeDays { get; set; }
        public long? OtherARNo { get; set; }
        public int? orderPalletQty { get; set; }
        [NotMapped]
        public string CustomerType { get { return _customerType?.ToUpper(); } set { _customerType = value?.ToUpper(); } }
        private string _customerType;
        public string FullSteelRackInd { get { return _fullSteelRackInd?.ToUpper(); } set { _fullSteelRackInd = value?.ToUpper(); } }
        private string _fullSteelRackInd;
        public string CustDestCd { get { return _custDestCd?.ToUpper(); } set { _custDestCd = value?.ToUpper(); } }
        private string _custDestCd;
        public string DestCd { get { return _destCd?.ToUpper(); } set { _destCd = value?.ToUpper(); } }
        private string _destCd;
        public long? InvoiceNo { get; set; }

        public long? PreInvoiceNo { get; set; }
        public int LoadNo { get; set; }
        public string ActiveInd { get { return _activeInd?.ToUpper(); } set { _activeInd = value?.ToUpper(); } }
        private string _activeInd;
        public long? ShipToNo { get; set; }
        public long? CustNo { get; set; }
        public string CreditMemoCd { get { return _creditMemoCd?.ToUpper(); } set { _creditMemoCd = value?.ToUpper(); } }
        private string _creditMemoCd;
        public DateTime? InvoiceDt { get; set; }
        public int? ORDER_WGT { get; set; }
        public string OrderStatusCd { get { return _orderStatusCd?.ToUpper(); } set { _orderStatusCd = value?.ToUpper(); } }
        private string _orderStatusCd;
        public string ShipToCityNm { get { return _shipToCityNm?.ToUpper(); } set { _shipToCityNm = value?.ToUpper(); } }
        private string _shipToCityNm;
        public string ShipToStateCd { get { return _shipToStateCd?.ToUpper(); } set { _shipToStateCd = value?.ToUpper(); } }
        private string _shipToStateCd;
        public string ShipToCountryCd { get { return _shipTOCountryCd?.ToUpper(); } set { _shipTOCountryCd = value?.ToUpper(); } }
        private string _shipTOCountryCd;
        public string ShipToAddr1 { get { return _shipToAddr1?.ToUpper(); } set { _shipToAddr1 = value?.ToUpper(); } }
        private string _shipToAddr1;
        public string ShipToAddr2 { get { return _shiptToAddr2?.ToUpper(); } set { _shiptToAddr2 = value?.ToUpper(); } }
        private string _shiptToAddr2;
        public string ShipToAddr3 { get { return _shipToAddr3?.ToUpper(); } set { _shipToAddr3 = value?.ToUpper(); } }
        private string _shipToAddr3;
        public string CountryNm { get { return _countryNm?.ToUpper(); } set { _countryNm = value?.ToUpper(); } }
        private string _countryNm;
        public string ShipToZipCd { get { return _shipToZipCd?.ToUpper(); } set { _shipToZipCd = value?.ToUpper(); } }
        private string _shipToZipCd;
        public long? PhoneNo { get; set; }
        public string AllowBackOrders { get { return _allowBackOrders?.ToUpper(); } set { _allowBackOrders = value?.ToUpper(); } }
        private string _allowBackOrders;
        public int? SalesPersonCd { get; set; }
        public string RoutingDesc { get { return _routingDesc?.ToUpper(); } set { _routingDesc = value?.ToUpper(); } }
        private string _routingDesc;
        public string CustPoNo { get { return _CustPoNo?.ToUpper(); } set { _CustPoNo = value?.ToUpper(); } }
        private string _CustPoNo;
        public DateTime? RequestedDt { get; set; }
        public string PriceTypeCd { get { return _priceTypeCd?.ToUpper(); } set { _priceTypeCd = value?.ToUpper(); } }
        private string _priceTypeCd;
        public decimal? Discount { get; set; }
        public long? TaxCd { get; set; }
        public byte? AddOn1Cd { get; set; }
        public byte? AddOn2Cd { get; set; }
        public byte? AddOn3Cd { get; set; }
        //Added new
        public long? BillToNo { get; set; }
        public string OldBillToNo { get { return _oldBillToNo?.ToUpper(); } set { _oldBillToNo = value?.ToUpper(); } }
        private string _oldBillToNo;
        public string TopsCode { get { return _topsCode?.ToUpper(); } set { _topsCode = value?.ToUpper(); } }
        private string _topsCode;
        public int? ArNo { get; set; }
        public string OldCustNo { get { return _oldCustNo?.ToUpper(); } set { _oldCustNo = value?.ToUpper(); } }
        private string _oldCustNo;
        public int? LocNo { get; set; }
        public int? ArCustNo { get; set; }
        public string InvoicedInd { get { return _invoiceInd?.ToUpper(); } set { _invoiceInd = value?.ToUpper(); } }
        private string _invoiceInd;
        public string InvoiceHoldInd { get { return _invoiceHoldInd?.ToUpper(); } set { _invoiceHoldInd = value?.ToUpper(); } }
        private string _invoiceHoldInd;
        public bool? HoldCd { get; set; }
        public DateTime? InvoicePdfCreateDt { get; set; }
        public string InvoicePdfFileNm { get { return _invoicePdfFileNm?.ToUpper(); } set { _invoicePdfFileNm = value?.ToUpper(); } }
        private string _invoicePdfFileNm;
        public DateTime? InvoicePdfProcDt { get; set; }
        public DateTime? InvoicePrintDt { get; set; }
        public decimal? GstTaxAmount { get; set; }
        public decimal? GstTaxPct { get; set; }
        public decimal? ContainerChgAmount { get; set; }
        public decimal? FrieghtAmount { get; set; }
        public decimal? FrieghtSurChargeAmount { get; set; }
        public decimal? RepackHandlingFeeAmount { get; set; }
        public decimal? SalesTaxAmount { get; set; }
        public decimal? TariffChargeAmount { get; set; }
        public decimal? TransChargeAmount { get; set; }
        public decimal? TransChargeUnitAmount { get; set; }
        public string? CreditDebitInd { get; set; }
        public string CreditMemoReasonCd { get { return _creditMemoReasonCd?.ToUpper(); } set { _creditMemoReasonCd = value?.ToUpper(); } }
        private string _creditMemoReasonCd;

        public string? EosSourceFileName { get; set; }
        public string InvoiceSpclCmnts { get { return _invoiceSpclCmnts?.ToUpper(); } set { _invoiceSpclCmnts = value?.ToUpper(); } }
        private string _invoiceSpclCmnts;


    }
}
