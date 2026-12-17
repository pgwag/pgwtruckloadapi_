using System;
using System.Text.Json.Serialization;

namespace Lkq.ViewModel.PGWTruckload
{
    public class OrderDetailViewModel
    {
        public string OrderNo { get; set; }
        public DateTime? OrderDt { get; set; }
        public long? ShipToNo { get; set; }
        public DateTime? RequestedDt { get; set; }
        public string AllowBackOrders { get { return _AllowBackOrders?.ToUpper(); } set { _AllowBackOrders = value?.ToUpper(); } }
        public string ShipToAddr1 { get { return _shipToAddr1?.ToUpper(); } set { _shipToAddr1 = value?.ToUpper(); } }
        public string ShipToAddr2{ get { return _shipToAddr2?.ToUpper(); } set { _shipToAddr2 = value?.ToUpper(); } }
        public string ShipToCityNm { get { return _ShipToCityNm?.ToUpper(); } set { _ShipToCityNm = value?.ToUpper(); } }
        public string ShipToStateCd { get { return _ShipToStateCd?.ToUpper(); } set { _ShipToStateCd = value?.ToUpper(); } }
        public string StateName { get { return _StateName?.ToUpper(); } set { _StateName = value?.ToUpper(); } }
        public string ShipToCountryCd { get { return _ShipToCountryCd?.ToUpper(); } set { _ShipToCountryCd = value?.ToUpper(); } }
        public string ShipToCountryNm { get { return _ShipToCountryNm?.ToUpper(); } set { _ShipToCountryNm = value?.ToUpper(); } }
        public string ShipToZipCd { get { return _ShipToZipCd?.ToUpper(); } set { _ShipToZipCd = value?.ToUpper(); } }
        public string RoutingDesc { get { return _RoutingDesc?.ToUpper(); } set { _RoutingDesc = value?.ToUpper(); } }
        public string OrderStatusCd { get { return _OrderStatusCd?.ToUpper(); } set { _OrderStatusCd = value?.ToUpper(); } }
        public string CustPoNo { get { return _CustPoNo?.ToUpper(); } set { _CustPoNo = value?.ToUpper(); } }
        public string PriceTypeCd { get { return _PriceTypeCd?.ToUpper(); } set { _PriceTypeCd = value?.ToUpper(); } }
        public string PaymtTermsCd { get { return _PaymtTermsCd?.ToUpper(); } set { _PaymtTermsCd = value?.ToUpper(); } }
        public decimal? TermsDiscPct { get; set; }
        public byte? AddOn1Cd { get; set; }
        public byte? AddOn2Cd { get; set; }
        public byte? AddOn3Cd { get; set; }
        public string OrderTypeCd { get { return _OrderTypeCd?.ToUpper(); } set { _OrderTypeCd = value?.ToUpper(); } }
        public string OrderSourceCode { get { return _OrderSourceCode?.ToUpper(); } set { _OrderSourceCode = value?.ToUpper(); } }
        public string ProgramID { get { return _ProgramID?.ToUpper(); } set { _ProgramID = value?.ToUpper(); } }
        public byte? LeadTimeDays { get; set; }
        public int? ArNo { get; set; }
        public string FullSteelRackInd { get { return _FullSteelRackInd?.ToUpper(); } set { _FullSteelRackInd = value?.ToUpper(); } }
        public string DestCd { get { return _DestCd?.ToUpper(); } set { _DestCd = value?.ToUpper(); } }
        public string CustDestCd { get { return _custDestCd?.ToUpper(); } set { _custDestCd = value?.ToUpper(); } }
        public string ProgramOrderId { get { return _ProgramOrderId?.ToUpper(); } set { _ProgramOrderId = value?.ToUpper(); } }
        public string CreditMemoCd { get { return _CreditMemoCd?.ToUpper(); } set { _CreditMemoCd = value?.ToUpper(); } }
        public string PhoneNo { get { return _PhoneNo?.ToUpper(); } set { _PhoneNo = value?.ToUpper(); } }
        public int? TaxCode { get; set; }
        public long CustNo { get; set; }
        public decimal? Discount { get; set; }
        // Alt contact details
        public string AltContact { get { return _AltContact?.ToUpper(); } set { _AltContact = value?.ToUpper(); } }
        public string AltEmailAddr { get { return _AltEmailAddr?.ToUpper(); } set { _AltEmailAddr = value?.ToUpper(); } }
        public string AltFax { get { return _AltFax?.ToUpper(); } set { _AltFax = value?.ToUpper(); } }
        public string AltIntlFax { get { return _AltIntlFax?.ToUpper(); } set { _AltIntlFax = value?.ToUpper(); } }
        public string AltIntlPhone { get { return _AltIntlPhone?.ToUpper(); } set { _AltIntlPhone = value?.ToUpper(); } }
        public string AltPhoneNo { get { return _AltPhoneNo?.ToUpper(); } set { _AltPhoneNo = value?.ToUpper(); } }

        //Export      
        public string ExportShipToCityNm { get { return _ExportShipToCityNm?.ToUpper(); } set { _ExportShipToCityNm = value?.ToUpper(); } }
        public string ExportShipToStateCd { get { return _ExportShipToStateCd?.ToUpper(); } set { _ExportShipToStateCd = value?.ToUpper(); } }
        public string ExportShipToCountryCd { get { return _ExportShipToCountryCd?.ToUpper(); } set { _ExportShipToCountryCd = value?.ToUpper(); } }
        public string ExportShipToCountryNm { get { return _ExportShipToCountryNm?.ToUpper(); } set { _ExportShipToCountryNm = value?.ToUpper(); } }

        public string ContainerType { get { return _ContainerType?.ToUpper(); } set { _ContainerType = value?.ToUpper(); } }
        public string FreightPayment { get { return _FreightPayment?.ToUpper(); } set { _FreightPayment = value?.ToUpper(); } }
        public string IntIncoterm { get { return _IntIncoterm?.ToUpper(); } set { _IntIncoterm = value?.ToUpper(); } }
        public string IntIncotermDescription { get { return _IntIncotermDescription?.ToUpper(); } set { _IntIncotermDescription = value?.ToUpper(); } }
        public string FinalIncoterm { get { return _FinalIncoterm?.ToUpper(); } set { _FinalIncoterm = value?.ToUpper(); } }
        public string FinalIncotermDescription { get { return _FinalIncotermDescription?.ToUpper(); } set { _FinalIncotermDescription = value?.ToUpper(); } }
        public string SoldToCountry { get { return _SoldToCountry?.ToUpper(); } set { _SoldToCountry = value?.ToUpper(); } }
        public string SoldToState { get { return _SoldToState?.ToUpper(); } set { _SoldToState = value?.ToUpper(); } }
        public string SoldToCity { get { return _SoldToCity?.ToUpper(); } set { _SoldToCity = value?.ToUpper(); } }
        public string SoldToZip { get { return _SoldToZip?.ToUpper(); } set { _SoldToZip = value?.ToUpper(); } }
        public string SoldToTelephoneNumber { get { return _SoldToTelephoneNumber?.ToUpper(); } set { _SoldToTelephoneNumber = value?.ToUpper(); } }
        public string SoldToFaxNumber { get { return _SoldToFaxNumber?.ToUpper(); } set { _SoldToFaxNumber = value?.ToUpper(); } }
        public string SoldToEmail { get { return _SoldToEmail?.ToUpper(); } set { _SoldToEmail = value?.ToUpper(); } }
        public string SoldToAddress1 { get { return _SoldToAddress1?.ToUpper(); } set { _SoldToAddress1 = value?.ToUpper(); } }
        public string SoldToAddress2 { get { return _SoldToAddress2?.ToUpper(); } set { _SoldToAddress2 = value?.ToUpper(); } }
        public string ConsigneeCountry { get { return _ConsigneeCountry?.ToUpper(); } set { _ConsigneeCountry = value?.ToUpper(); } }
        public string ConsigneeState { get { return _ConsigneeState?.ToUpper(); } set { _ConsigneeState = value?.ToUpper(); } }
        public string ConsigneeCity { get { return _ConsigneeCity?.ToUpper(); } set { _ConsigneeCity = value?.ToUpper(); } }
        public string ConsigneeZip { get { return _ConsigneeZip?.ToUpper(); } set { _ConsigneeZip = value?.ToUpper(); } }
        public string ConsigneeTelephoneNumber { get { return _ConsigneeTelephoneNumber?.ToUpper(); } set { _ConsigneeTelephoneNumber = value?.ToUpper(); } }
        public string ConsigneeFaxNumber { get { return _ConsigneeFaxNumber?.ToUpper(); } set { _ConsigneeFaxNumber = value?.ToUpper(); } }
        public string ConsigneeEmail { get { return _ConsigneeEmail?.ToUpper(); } set { _ConsigneeEmail = value?.ToUpper(); } }
        public string ConsigneeAddress1 { get { return _ConsigneeAddress1?.ToUpper(); } set { _ConsigneeAddress1 = value?.ToUpper(); } }
        public string ConsigneeAddress2 { get { return _ConsigneeAddress2?.ToUpper(); } set { _ConsigneeAddress2 = value?.ToUpper(); } }
        public string NotifyFirstCountry { get { return _NotifyFirstCountry?.ToUpper(); } set { _NotifyFirstCountry = value?.ToUpper(); } }
        public string NotifyFirstState { get { return _NotifyFirstState?.ToUpper(); } set { _NotifyFirstState = value?.ToUpper(); } }
        public string NotifyFirstCity { get { return _NotifyFirstCity?.ToUpper(); } set { _NotifyFirstCity = value?.ToUpper(); } }
        public string NotifyFirstZip { get { return _NotifyFirstZip?.ToUpper(); } set { _NotifyFirstZip = value?.ToUpper(); } }
        public string NotifyFirstTelephoneNumber { get { return _NotifyFirstTelephoneNumber?.ToUpper(); } set { _NotifyFirstTelephoneNumber = value?.ToUpper(); } }
        public string NotifyFirstFaxNumber { get { return _NotifyFirstFaxNumber?.ToUpper(); } set { _NotifyFirstFaxNumber = value?.ToUpper(); } }
        public string NotifyFirstEmail { get { return _NotifyFirstEmail?.ToUpper(); } set { _NotifyFirstEmail = value?.ToUpper(); } }
        public string NotifyFirstAddress1 { get { return _NotifyFirstAddress1?.ToUpper(); } set { _NotifyFirstAddress1 = value?.ToUpper(); } }
        public string NotifyFirstAddress2 { get { return _NotifyFirstAddress2?.ToUpper(); } set { _NotifyFirstAddress2 = value?.ToUpper(); } }
        public string NotifySecondCountry { get { return _NotifySecondCountry?.ToUpper(); } set { _NotifySecondCountry = value?.ToUpper(); } }
        public string NotifySecondState { get { return _NotifySecondState?.ToUpper(); } set { _NotifySecondState = value?.ToUpper(); } }
        public string NotifySecondCity { get { return _NotifySecondCity?.ToUpper(); } set { _NotifySecondCity = value?.ToUpper(); } }
        public string NotifySecondZip { get { return _NotifySecondZip?.ToUpper(); } set { _NotifySecondZip = value?.ToUpper(); } }
        public string NotifySecondTelephoneNumber { get { return _NotifySecondTelephoneNumber?.ToUpper(); } set { _NotifySecondTelephoneNumber = value?.ToUpper(); } }
        public string NotifySecondFaxNumber { get { return _NotifySecondFaxNumber?.ToUpper(); } set { _NotifySecondFaxNumber = value?.ToUpper(); } }
        public string NotifySecondEmail { get { return _NotifySecondEmail?.ToUpper(); } set { _NotifySecondEmail = value?.ToUpper(); } }
        public string NotifySecondAddress1 { get { return _NotifySecondAddress1?.ToUpper(); } set { _NotifySecondAddress1 = value?.ToUpper(); } }
        public string NotifySecondAddress2 { get { return _NotifySecondAddress2?.ToUpper(); } set { _NotifySecondAddress2 = value?.ToUpper(); } }
        public string ShippingContainerMarking1 { get { return _ShippingContainerMarking1?.ToUpper(); } set { _ShippingContainerMarking1 = value?.ToUpper(); } }
        public string ShippingContainerMarking2 { get { return _ShippingContainerMarking2?.ToUpper(); } set { _ShippingContainerMarking2 = value?.ToUpper(); } }
        public string ShippingContainerMarking3 { get { return _ShippingContainerMarking3?.ToUpper(); } set { _ShippingContainerMarking3 = value?.ToUpper(); } }
        public string ShippingContainerMarking4 { get { return _ShippingContainerMarking4?.ToUpper(); } set { _ShippingContainerMarking4 = value?.ToUpper(); } }
        public string ShippingContainerMarking5 { get { return _ShippingContainerMarking5?.ToUpper(); } set { _ShippingContainerMarking5 = value?.ToUpper(); } }

        //Customer Profile

        [JsonPropertyName("CSR")]
        public string CsrInits { get { return _CsrInits?.ToUpper(); } set { _CsrInits = value?.ToUpper(); } }
        public string Contact { get { return _Contact?.ToUpper(); } set { _Contact = value?.ToUpper(); } }
        public string EmailAddr { get { return _EmailAddr?.ToUpper(); } set { _EmailAddr = value?.ToUpper(); } }

        [JsonPropertyName("primaryPhone")]
        public string InforBpNo { get; set; }  // This refers to Phone no in the UI
        [JsonPropertyName("primaryFax")]
        public long? FaxPhoneNo { get; set; }
        [JsonPropertyName("primaryIntlPhone")]
        public long? IntlPhone { get; set; }
        [JsonPropertyName("primaryIntlFax")]
        public long? IntlFax { get; set; }
        public string ArgGeoZone { get { return _ArgGeoZone?.ToUpper(); } set { _ArgGeoZone = value?.ToUpper(); } }
        public string ArgGeoArea { get { return _ArgGeoArea?.ToUpper(); } set { _ArgGeoArea = value?.ToUpper(); } }
        public string BranchGeoZone { get { return _BranchGeoZone?.ToUpper(); } set { _BranchGeoZone = value?.ToUpper(); } }
        public string BranchGeoArea { get { return _BranchGeoArea?.ToUpper(); } set { _BranchGeoArea = value?.ToUpper(); } }
        public string InvoiceFormatCd { get { return _InvoiceFormatCd?.ToUpper(); } set { _InvoiceFormatCd = value?.ToUpper(); } }
        public string CreditRatingCd { get { return _CreditRatingCd?.ToUpper(); } set { _CreditRatingCd = value?.ToUpper(); } }
        public string CreditMgrNm { get { return _CreditMgrNm?.ToUpper(); } set { _CreditMgrNm = value?.ToUpper(); } }
        public string BillingTerms { get { return _BillingTerms?.ToUpper(); } set { _BillingTerms = value?.ToUpper(); } }
        public string TopsCode { get { return _TopsCode?.ToUpper(); } set { _TopsCode = value?.ToUpper(); } }
        public string CreditMemoReasonCd { get { return _CreditMemoReasonCd?.ToUpper(); } set { _CreditMemoReasonCd = value?.ToUpper(); } }
        public DateTime? ShipDt { get; set; }
        public DateTime? InvoiceDt { get; set; }
        public string shipToCustNm { get { return _shipTOCustNm?.ToUpper(); } set { _shipTOCustNm = value?.ToUpper(); } }
        public string CreditDebitInd { get { return _creditDebitInd?.ToUpper(); } set { _creditDebitInd = value?.ToUpper(); } }
        private string _creditDebitInd;

        public string InvoiceSpclCmnts { get { return _invoiceSpclCmnts?.ToUpper(); } set { _invoiceSpclCmnts = value?.ToUpper(); } }
        private string _invoiceSpclCmnts;


        private string _shipTOCustNm;
        private string _AllowBackOrders;
        private string _shipToAddr1;
        private string _shipToAddr2;
        private string _ShipToCityNm;
        private string _ShipToStateCd;
        private string _StateName;
        private string _ShipToCountryCd;
        private string _ShipToCountryNm;
        private string _ShipToZipCd;
        private string _RoutingDesc;
        private string _OrderStatusCd;
        private string _CustPoNo;
        private string _PriceTypeCd;
        private string _PaymtTermsCd;
        private string _CreditMemoReasonCd;


        private string _OrderTypeCd;
        private string _OrderSourceCode;
        private string _ProgramID;

        private string _FullSteelRackInd;
        private string _DestCd;
        private string _custDestCd;
        private string _ProgramOrderId;
        private string _CreditMemoCd;
        private string _PhoneNo;


        // Alt contact details
        private string _AltContact;
        private string _AltEmailAddr;
        private string _AltFax;
        private string _AltIntlFax;
        private string _AltIntlPhone;
        private string _AltPhoneNo;

        //Export      
        private string _ExportShipToCityNm;
        private string _ExportShipToStateCd;
        private string _ExportShipToCountryCd;
        private string _ExportShipToCountryNm;

        private string _ContainerType;
        private string _FreightPayment;
        private string _IntIncoterm;
        private string _IntIncotermDescription;
        private string _FinalIncoterm;
        private string _FinalIncotermDescription;
        private string _SoldToCountry;
        private string _SoldToState;
        private string _SoldToCity;
        private string _SoldToZip;
        private string _SoldToTelephoneNumber;
        private string _SoldToFaxNumber;
        private string _SoldToEmail;
        private string _SoldToAddress1;
        private string _SoldToAddress2;
        private string _ConsigneeCountry;
        private string _ConsigneeState;
        private string _ConsigneeCity;
        private string _ConsigneeZip;
        private string _ConsigneeTelephoneNumber;
        private string _ConsigneeFaxNumber;
        private string _ConsigneeEmail;
        private string _ConsigneeAddress1;
        private string _ConsigneeAddress2;
        private string _NotifyFirstCountry;
        private string _NotifyFirstState;
        private string _NotifyFirstCity;
        private string _NotifyFirstZip;
        private string _NotifyFirstTelephoneNumber;
        private string _NotifyFirstFaxNumber;
        private string _NotifyFirstEmail;
        private string _NotifyFirstAddress1;
        private string _NotifyFirstAddress2;
        private string _NotifySecondCountry;
        private string _NotifySecondState;
        private string _NotifySecondCity;
        private string _NotifySecondZip;
        private string _NotifySecondTelephoneNumber;
        private string _NotifySecondFaxNumber;
        private string _NotifySecondEmail;
        private string _NotifySecondAddress1;
        private string _NotifySecondAddress2;
        private string _ShippingContainerMarking1;
        private string _ShippingContainerMarking2;
        private string _ShippingContainerMarking3;
        private string _ShippingContainerMarking4;
        private string _ShippingContainerMarking5;

        //Customer Profile


        private string _CsrInits;
        private string _Contact;
        private string _EmailAddr;


        private string _InforBpNo;  // This refers to Phone no in the UI

        private string _ArgGeoZone;
        private string _ArgGeoArea;
        private string _BranchGeoZone;
        private string _BranchGeoArea;
        private string _InvoiceFormatCd;
        private string _CreditRatingCd;
        private string _CreditMgrNm;
        private string _BillingTerms;
        private string _TopsCode;


        public OrderExportProfileViewModel custOrderProfile { get; set; }

        public OrderDetailViewModel()
        {
            this.custOrderProfile = new OrderExportProfileViewModel();
        }


    }
}
