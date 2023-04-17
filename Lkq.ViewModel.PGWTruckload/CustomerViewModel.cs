using System;
using System.Text.Json.Serialization;

namespace Lkq.ViewModel.PGWTruckload
{
    public class CustomerViewModel
    {
        public long CustNo { get; set; }
        public string OldCustNo { get { return _oldCustNo?.ToUpper(); } set { _oldCustNo = value?.ToUpper(); } }
        private string _oldCustNo;
        public long? MasterCustNo { get; set; }
        public string BillToOnlyInd { get { return _billToOnlyInd?.ToUpper(); } set { _billToOnlyInd = value?.ToUpper(); } }
        private string _billToOnlyInd;
        public string ActiveInd { get { return _activeInd?.ToUpper(); } set { _activeInd = value?.ToUpper(); } }
        private string _activeInd;
        public string CustNm { get { return _custNm?.ToUpper(); } set { _custNm = value?.ToUpper(); } }
        private string _custNm;
        public string Addr1 { get { return _addr1?.ToUpper(); } set { _addr1 = value?.ToUpper(); } }
        private string _addr1;
        public string Addr2 { get { return _addr2?.ToUpper(); } set { _addr2 = value?.ToUpper(); } }
        private string _addr2;
        public string Addr3 { get { return _addr3?.ToUpper(); } set { _addr3 = value?.ToUpper(); } }
        private string _addr3;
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
        public int? ArNo { get; set; }
        private string _paymnetTermsCd;
        public string PaymtTermsCd { get { return _paymnetTermsCd?.ToUpper(); } set { _paymnetTermsCd = value?.ToUpper(); } }
        private string _argCustTypeCd;
        public string ArgCustTypeCd { get { return _argCustTypeCd?.ToUpper(); } set { _argCustTypeCd = value?.ToUpper(); } }
        public int? SalesRespCd { get; set; }
        public int? SalesPersonCd { get; set; }        
        private string _creditRatingCd;
        public string CreditRatingCd { get { return _creditRatingCd?.ToUpper(); } set { _creditRatingCd = value?.ToUpper(); } }
        private string _invoiceFormatCd;
        public string InvoiceFormatCd { get { return _invoiceFormatCd?.ToUpper(); } set { _invoiceFormatCd = value?.ToUpper(); } }
        private string _busAnalystUserIdNo;
        public string BusAnalystUserIdNo { get { return _busAnalystUserIdNo?.ToUpper(); } set { _busAnalystUserIdNo = value?.ToUpper(); } }
        private string _emailAddr;
        public string EmailAddr { get { return _emailAddr?.ToUpper(); } set { _emailAddr = value?.ToUpper(); } }
        private string _altEmailAddr;
        public string AltEmailAddr { get { return _altEmailAddr?.ToUpper(); } set { _altEmailAddr = value?.ToUpper(); } }
        private string _orderTypeCd;
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public string? OrderTypeCd { get { return _orderTypeCd?.ToUpper(); } set { _orderTypeCd = value?.ToUpper(); } }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public long? FaxPhoneNo { get; set; }
        private string _testInd;
        public string TestInd { get { return _testInd?.ToUpper(); } set { _testInd = value?.ToUpper(); } }
        private string _priceCountryCd;
        public string PriceCountryCd { get { return _priceCountryCd?.ToUpper(); } set { _priceCountryCd = value?.ToUpper(); } }
        private string _currencyCd;
        public string CurrencyCd { get { return _currencyCd?.ToUpper(); } set { _currencyCd = value?.ToUpper(); } }
        public int? PriceNo { get; set; }
        private string _rejObsInd;
        public string RejObsInd { get { return _rejObsInd?.ToUpper(); } set { _rejObsInd = value?.ToUpper(); } }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public bool? InterchgInd { get; set; }
        private string _partSplitInd;
        public string PartSplitInd { get { return _partSplitInd?.ToUpper(); } set { _partSplitInd = value?.ToUpper(); } }
        public DateTime? InsertDt { get; set; }
        private string _userIdNo;
        public string UserIdNo { get { return _userIdNo?.ToUpper(); } set { _userIdNo = value?.ToUpper(); } }
        public DateTime? UpdateDt { get; set; }
        private string _updateUserIdNo;
        public string UpdateUserIdNo { get { return _updateUserIdNo?.ToUpper(); } set { _updateUserIdNo = value?.ToUpper(); } }
        private string _incvoiceSortCd;
        public string InvoiceSortCd { get { return _incvoiceSortCd?.ToUpper(); } set { _incvoiceSortCd = value?.ToUpper(); } }
        private string _csrInits;
        public string CsrInits { get { return _csrInits?.ToUpper(); } set { _csrInits = value?.ToUpper(); } }
        private string _mexicoInd;
        public string MexicoInd { get { return _mexicoInd?.ToUpper(); } set { _mexicoInd = value?.ToUpper(); } }
        private string _inforBpsNo;
        public string InforBpNo { get { return _inforBpsNo?.ToUpper(); } set { _inforBpsNo = value?.ToUpper(); } }
        private string _inforAddrNo;
        public string InforAddrNo { get { return _inforAddrNo?.ToUpper(); } set { _inforAddrNo = value?.ToUpper(); } }
        public DateTime? LastInvoiceSysProcDt { get; set; }
        public DateTime? LastCreditSysProcDt { get; set; }
        private string _addr3Text1;
        public string Addr3Text1 { get { return _addr3Text1?.ToUpper(); } set { _addr3Text1 = value?.ToUpper(); } }
        private string _addr3Text2;
        public string Addr3Text2 { get { return _addr3Text2?.ToUpper(); } set { _addr3Text2 = value?.ToUpper(); } }
        private string _addr3Text3;
        public string Addr3Text3 { get { return _addr3Text3?.ToUpper(); } set { _addr3Text3 = value?.ToUpper(); } }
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
        private string _codComment;
        public string CodComment { get { return _codComment?.ToUpper(); } set { _codComment = value?.ToUpper(); } }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public bool? ServiceCharge { get; set; }
        public long? ArcashScreenOpt { get; set; }
        public long? OtherArNo { get; set; }
        public bool PrintPriceAcknowledge { get; set; }
        public int? TaxRateCd { get; set; }
        private string _stateForTax;
        public string StateForTax { get { return _stateForTax?.ToUpper(); } set { _stateForTax = value?.ToUpper(); } }
        public long? TaxExemptCd { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public decimal? Commission { get; set; }
        private string _taxExemptNo;
        public string TaxExemptNo { get { return _taxExemptNo?.ToUpper(); } set { _taxExemptNo = value?.ToUpper(); } }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public int? FreightAllowance { get; set; }
        private string _altState;
        // [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public string AltState { get { return _altState?.ToUpper(); } set { _altState = value?.ToUpper(); } }
        public decimal? Discount { get; set; }
        public int? AltTaxCd { get; set; }
        public int? AltExemptCd { get; set; }
        public int? TaxFlag { get; set; }
        public int ExemptRateCd { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public bool? AllowSubstitutions { get; set; }
        private string _noPastDueCheck;
        public string NoPastDueChk { get { return _noPastDueCheck?.ToUpper(); } set { _noPastDueCheck = value?.ToUpper(); } }
        public bool Slc { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public bool? MandatoryNotes { get; set; }
        private string _mandatoryNotes;
        public string Company { get { return _mandatoryNotes?.ToUpper(); } set { _mandatoryNotes = value?.ToUpper(); } }
        public int? Division { get; set; }
        public DateTime? StartDt { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public bool? PalletRounding { get; set; }
        public long? MaxPalletsQty { get; set; }
        public long? MaxWeight { get; set; }
        public int? LeadTime { get; set; }
        private string _fullSteelRackInd;
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public string FullSteelRackInd { get { return _fullSteelRackInd?.ToUpper(); } set { _fullSteelRackInd = value?.ToUpper(); } }
        private string _repackSteelInd;
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public string RepackSteelRackInd { get { return _repackSteelInd?.ToUpper(); } set { _repackSteelInd = value?.ToUpper(); } }
        private string _contact;
        public string Contact { get { return _contact?.ToUpper(); } set { _contact = value?.ToUpper(); } }
        public long? IntlPhone { get; set; }
        public long? IntlFax { get; set; }
        private string _argGeoZone;
        public string ArgGeoZone { get { return _argGeoZone?.ToUpper(); } set { _argGeoZone = value?.ToUpper(); } }
        private string _argGeoArea;
        public string ArgGeoArea { get { return _argGeoArea?.ToUpper(); } set { _argGeoArea = value?.ToUpper(); } }
        private string _branchGeoArea;
        public string BranchGeoArea { get { return _branchGeoArea?.ToUpper(); } set { _branchGeoArea = value?.ToUpper(); } }
        private string _customerType;
        public string CustomerType { get { return _customerType?.ToUpper(); } set { _customerType = value?.ToUpper(); } }
        private string _canadianCountryNm;
        public string CanadianCountryNm { get { return _canadianCountryNm?.ToUpper(); } set { _canadianCountryNm = value?.ToUpper(); } }
        private string _canadianCityNm;
        public string CanadianCityNm { get { return _canadianCityNm?.ToUpper(); } set { _canadianCityNm = value?.ToUpper(); } }
        private string _canadianStateCd;
        public string CanadianStateCd { get { return _canadianStateCd?.ToUpper(); } set { _canadianStateCd = value?.ToUpper(); } }
        private string _shipVia;
        public string ShipVia { get { return _shipVia?.ToUpper(); } set { _shipVia = value?.ToUpper(); } }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public bool? InvoiceByPo { get; set; }
        private string _topsCode;
        public string TopsCode { get { return _topsCode?.ToUpper(); } set { _topsCode = value?.ToUpper(); } }       

        
        

        public CustomerProfileViewModel customerProfile { get; set; }

        public CustomerViewModel()
        {
            this.customerProfile = new CustomerProfileViewModel();
        }

    }
    public class UpdateResponse
    {
        private string _type;
        public string Type { get { return _type?.ToUpper(); } set { _type = value?.ToUpper(); } }
        private string _message;
        public string Message { get { return _message?.ToUpper(); } set { _message = value?.ToUpper(); } }
    }
}