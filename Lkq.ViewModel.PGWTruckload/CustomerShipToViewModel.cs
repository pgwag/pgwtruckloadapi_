using System;
using System.Text.Json.Serialization;

namespace Lkq.ViewModel.PGWTruckload
{
    public class CustomerShipToViewModel
    {
        public CustomerShipToViewModel()
        {
            // this.customerProfile = new CustomerProfileViewModel();
        }

        public long ShipToNo { get; set; }
        public long CustNo { get; set; }
        private string _oldshiptono;
        public string OldShipToNo { get { return _oldshiptono?.ToUpper(); } set { _oldshiptono = value?.ToUpper(); } }
        public long? BillToNo { get; set; }
        private string _activeInd;
        public string ActiveInd { get { return _activeInd?.ToUpper(); } set { _activeInd = value?.ToUpper(); } }
        private string _custNm;
        public string CustNm { get { return _custNm?.ToUpper(); } set { _custNm = value?.ToUpper(); } }
        private string _addr1;
        public string Addr1 { get { return _addr1?.ToUpper(); } set { _addr1 = value?.ToUpper(); } }
        private string _addr2;
        public string Addr2 { get { return _addr2?.ToUpper(); } set { _addr2 = value?.ToUpper(); } }
        private string _addr3;
        public string Addr3 { get { return _addr3?.ToUpper(); } set { _addr3 = value?.ToUpper(); } }
        private string _cityNm;
        public string CityNm { get { return _cityNm?.ToUpper(); } set { _cityNm = value?.ToUpper(); } }
        private string _stateCd;
        public string StateCd { get { return _stateCd?.ToUpper(); } set { _stateCd = value?.ToUpper(); } }
        private string _zipCd;
        public string ZipCd { get { return _zipCd?.ToUpper(); } set { _zipCd = value?.ToUpper(); } }
        private string _countryNm;
        public string CountryNm { get { return _countryNm?.ToUpper(); } set { _countryNm = value?.ToUpper(); } }
        private string _provinceCd;
        public string ProvinceCd { get { return _provinceCd?.ToUpper(); } set { _provinceCd = value?.ToUpper(); } }
        public long? TaxExemptCd { get; set; }
        private string _taxexemptind;
        public string TaxExemptInd { get { return _taxexemptind?.ToUpper(); } set { _taxexemptind = value?.ToUpper(); } }
        public int? SalesPersonCd { get; set; }
        private string _invoiceFormatCd;
        public string InvoiceFormatCd { get { return _invoiceFormatCd?.ToUpper(); } set { _invoiceFormatCd = value?.ToUpper(); } }
        private string _emailAddr;
        public string EmailAddr { get { return _emailAddr?.ToUpper(); } set { _emailAddr = value?.ToUpper(); } }
        private string _altEmailAddr;
        public string AltEmailAddr { get { return _altEmailAddr?.ToUpper(); } set { _altEmailAddr = value?.ToUpper(); } }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public bool? PalletRoundingInd { get; set; }
        private string _fullSteelRackInd;
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public string FullSteelRackInd { get { return _fullSteelRackInd?.ToUpper(); } set { _fullSteelRackInd = value?.ToUpper(); } }
        private string _repackSteelInd;
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public string RepackSteelRackInd { get { return _repackSteelInd?.ToUpper(); } set { _repackSteelInd = value?.ToUpper(); } }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public bool? InterchgInd { get; set; }
        public int? MaxPalletQty { get; set; }
        public int? MaxWgtQty { get; set; }
        public int? LeadTmCd { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public bool? InvoiceByPo { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public long? FaxPhoneNo { get; set; }
        private string _testINd;
        public string TestInd { get { return _testINd?.ToUpper(); } set { _testINd = value?.ToUpper(); } }
        private string _custFtpEdiId;
        public string CustFtpEdiId { get { return _custFtpEdiId?.ToUpper(); } set { _custFtpEdiId = value?.ToUpper(); } }
        private string _custStoreNo;
        public string CustStoreNo { get { return _custStoreNo?.ToUpper(); } set { _custStoreNo = value?.ToUpper(); } }
        private string _factoryDirectDescription;
        public string FctryDirectDescription { get { return _factoryDirectDescription?.ToUpper(); } set { _factoryDirectDescription = value?.ToUpper(); } }
        public DateTime? InsertDt { get; set; }
        private string _userIdNo;
        public string UserIdNo { get { return _userIdNo?.ToUpper(); } set { _userIdNo = value?.ToUpper(); } }
        public DateTime? UpdateDt { get; set; }
        private string _updateUserIdNo;
        public string UpdateUserIdNo { get { return _updateUserIdNo?.ToUpper(); } set { _updateUserIdNo = value?.ToUpper(); } }
        private string _csrINits;
        public string CsrInits { get { return _csrINits?.ToUpper(); } set { _csrINits = value?.ToUpper(); } }
        private string _inforBpNo;
        public string InforBpNo { get { return _inforBpNo?.ToUpper(); } set { _inforBpNo = value?.ToUpper(); } }
        private string _inforAddrNo;
        public string InforAddrNo { get { return _inforAddrNo?.ToUpper(); } set { _inforAddrNo = value?.ToUpper(); } }
        public DateTime? LastInvoiceSysProcDt { get; set; }
        public DateTime? LastCreditSysProcDt { get; set; }
        private string _addr3Text1;
        public string Addr3Text1 { get { return _addr3Text1?.ToUpper(); } set { _addr3Text1 = value?.ToUpper(); } }
        private string _addr3text2;
        public string Addr3Text2 { get { return _addr3text2?.ToUpper(); } set { _addr3text2 = value?.ToUpper(); } }
        private string _addr3Text2;
        public string Addr3Text3 { get { return _addr3Text2?.ToUpper(); } set { _addr3Text2 = value?.ToUpper(); } }
        private string _countryCd;
        public string CountryCd { get { return _countryCd?.ToUpper(); } set { _countryCd = value?.ToUpper(); } }
        private string _sentToOracleInd;
        public string SentToOracleInd { get { return _sentToOracleInd?.ToUpper(); } set { _sentToOracleInd = value?.ToUpper(); } }
        public long? PhoneNo { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public bool? AllowBackOrders { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public bool? MandatoryPoNo { get; set; }
        public bool StatementFlag { get; set; }
        private string _codeComment;
        public string CodComment { get { return _codeComment?.ToUpper(); } set { _codeComment = value?.ToUpper(); } }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public bool ServiceCharge { get; set; }
        public long? ArCashScreenOpt { get; set; }
        public long? OtherArNo { get; set; }
        public bool PrintPriceAcknowledge { get; set; }
        public int? TaxRateCd { get; set; }
        private string _stateForTax;
        public string StateForTax { get { return _stateForTax?.ToUpper(); } set { _stateForTax = value?.ToUpper(); } }
     
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public decimal? Commission { get; set; }
        private string _taxExemptNo;
        public string TaxExemptNo { get { return _taxExemptNo?.ToUpper(); } set { _taxExemptNo = value?.ToUpper(); } }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public int? FreightAllowance { get; set; }
        private string _altState;
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public string AlternateState { get { return _altState?.ToUpper(); } set { _altState = value?.ToUpper(); } }
        public decimal? DiscountPer { get; set; }
        public int? AltTaxCd { get; set; }
        public int? AltExemptCd { get; set; }
        public int? TaxFlag { get; set; }
        private string _exemptRateCd;
        public string ExemptRateCd { get { return _exemptRateCd?.ToUpper(); } set { _exemptRateCd = value?.ToUpper(); } }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public bool? AllowSubstitutions { get; set; }
        private string _noPastDueCheck;
        public string NoPastDueChk { get { return _noPastDueCheck?.ToUpper(); } set { _noPastDueCheck = value?.ToUpper(); } }
        public bool SLC { get; set; }
        private string _businessAnalystUserId;
        public string BusAnalystUserIdNo { get { return _businessAnalystUserId?.ToUpper(); } set { _businessAnalystUserId = value?.ToUpper(); } }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public bool? MandatoryNotes { get; set; }
        private string _contact;
        public string Contact { get { return _contact?.ToUpper(); } set { _contact = value?.ToUpper(); } }
        public long? IntlPhone { get; set; }
        public long? IntlFax { get; set; }
        private string _argGeoZone;
        public string ArgGeoZone { get { return _argGeoZone?.ToUpper(); } set { _argGeoZone = value?.ToUpper(); } }
        private string _argGeoArea;
        public string ArgGeoArea { get { return _argGeoArea?.ToUpper(); } set { _argGeoArea = value?.ToUpper(); } }
        private string _invoicingFormat;
        public string InvoicingFormat { get { return _invoicingFormat?.ToUpper(); } set { _invoicingFormat = value?.ToUpper(); } }
        private string _branchgeoArea;
        public string BranchGeoArea { get { return _branchgeoArea?.ToUpper(); } set { _branchgeoArea = value?.ToUpper(); } }
        private string _creditRating;
        public string CreditRating { get { return _creditRating?.ToUpper(); } set { _creditRating = value?.ToUpper(); } }
        private string _customerType;
        public string CustomerType { get { return _customerType?.ToUpper(); } set { _customerType = value?.ToUpper(); } }

        public int? salesRespCd { get; set; }
        private string _company;
        public string Company { get { return _company?.ToUpper(); } set { _company = value?.ToUpper(); } }
        public int? Division { get; set; }
        private string _shipVia;
        public string shipVia { get { return _shipVia?.ToUpper(); } set { _shipVia = value?.ToUpper(); } }
        private string _orderTypeCd;
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public string? OrderTypeCd { get { return _orderTypeCd?.ToUpper(); } set { _orderTypeCd = value?.ToUpper(); } }
        public bool BillToOnlyInd { get; set; }

        private string _customerCategory;        
        public string CustomerCategory { get { return _customerCategory?.ToUpper(); } set { _customerCategory = value?.ToUpper(); } }

        public int PrimaryLocNo { get; set; }
        public string? SentToWMSInd { get; set; }
        public string LastTransactionCd { get; set; }

        public CustomerProfileViewModel customerProfile { get; set; }

        //public virtual TlCustomer CustNoNavigation { get; set; }
        //public virtual TlCustomerExport TlCustomerExport { get; set; }
    }
}
