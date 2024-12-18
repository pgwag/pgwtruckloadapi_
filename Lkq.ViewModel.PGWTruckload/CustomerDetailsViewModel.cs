using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Lkq.ViewModel.PGWTruckload
{
    public class CustomerDetailsViewModel
    {
        [JsonPropertyName("customerNumber")]
        public long CustNo { get; set; }
        private string _oldCustNo;
        [JsonPropertyName("oldCustNo")]
        public string OldCustNo { get { return _oldCustNo?.ToUpper(); } set { _oldCustNo = value?.ToUpper(); } }
        private string _custNm;
        [JsonPropertyName("customerName")]
        public string CustNm { get { return _custNm?.ToUpper(); } set { _custNm = value?.ToUpper(); } }
        private string _sic;
        [JsonPropertyName("SIC")]
        public string SIC { get { return _sic?.ToUpper(); } set { _sic = value?.ToUpper(); } }
        private string _addr1;
        [JsonPropertyName("physicalAddress")]
        public string Addr1 { get { return _addr1?.ToUpper(); } set { _addr1 = value?.ToUpper(); } }
        private string _addr2;
        [JsonPropertyName("attentionAddress")]
        public string Addr2 { get { return _addr2?.ToUpper(); } set { _addr2 = value?.ToUpper(); } }
        private string _addr3;
        [JsonPropertyName("canadianExportAddress")]
        public string Addr3 { get { return _addr3?.ToUpper(); } set { _addr3 = value?.ToUpper(); } }
        private string _activeInd;
        [JsonPropertyName("isActive")]
        public string ActiveInd { get { return _activeInd?.ToUpper(); } set { _activeInd = value?.ToUpper(); } }
        private string _provinceCd;
        [JsonPropertyName("provinceCd")]
        public string ProvinceCd { get { return _provinceCd?.ToUpper(); } set { _provinceCd = value?.ToUpper(); } }

        [JsonPropertyName("salesmanNumber")]
        public int? SalesmanNumber { get; set; }
        private string _divisionNumber;
        [JsonPropertyName("divisionNumber")]
        public string DivissionNumber { get { return _divisionNumber?.ToUpper(); } set { _divisionNumber = value?.ToUpper(); } }
        private string _companyCode;
        [JsonPropertyName("companyCode")]
        public string CompanyCode { get { return _companyCode?.ToUpper(); } set { _companyCode = value?.ToUpper(); } }
        private string _customerType;
        [JsonPropertyName("customerType")]
        public string CustomerType { get { return _customerType?.ToUpper(); } set { _customerType = value?.ToUpper(); } }
        private string _orderTypeCd;
        [JsonPropertyName("orderType")]
        public string OrderTypeCd { get { return _orderTypeCd?.ToUpper(); } set { _orderTypeCd = value?.ToUpper(); } }
        private string _terms;
        [JsonPropertyName("terms")]
        public string PartSplitInd { get { return _terms?.ToUpper(); } set { _terms = value?.ToUpper(); } }
        private string _codComment;
        [JsonPropertyName("cODComment")]
        public string CODComment { get { return _codComment?.ToUpper(); } set { _codComment = value?.ToUpper(); } }
        private string _shipVia;
        [JsonPropertyName("shipVia")]
        public string ShipVia { get { return _shipVia?.ToUpper(); } set { _shipVia = value?.ToUpper(); } }
        [JsonPropertyName("serviceCharge")]
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public bool? ServiceCharge { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public double? Commission { get; set; }
        private string _csrInits;
        public string CsrInits { get { return _csrInits?.ToUpper(); } set { _csrInits = value?.ToUpper(); } }
        [JsonPropertyName("inProcessAmount")]
        public int? InProcessAmount { get; set; }

        public bool PrintPriceOnAck { get; set; }
        [JsonPropertyName("allowBackOrders")]
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public bool? AllowBackOrders { get; set; }
        [JsonPropertyName("mandotoryPONumbers")]
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public bool? MandotoryPONumbers { get; set; }
        [JsonPropertyName("aRCashScreen")]
        public long? ARCashScreen { get; set; }
        [JsonPropertyName("routeNumber")]
        public int? RouteNumber { get; set; }
        [JsonPropertyName("stopNumber")]
        public int? StopNumber { get; set; }
        [JsonPropertyName("aRNumber")]
        public int? ArNo { get; set; }
        [JsonPropertyName("freightAllowancePercentage")]
        public double? FreightAllowancePercentage { get; set; }

        public decimal? Discount { get; set; }
        [JsonPropertyName("taxRateCode")]
        public int? TaxRateCode { get; set; }
        private string _stateFortax;
        [JsonPropertyName("stateforTax")]
        public string StateforTax { get { return _stateFortax?.ToUpper(); } set { _stateFortax = value?.ToUpper(); } }
        private string _stateForTaxCd;
        public string StateforTaxCd { get { return _stateForTaxCd?.ToUpper(); } set { _stateForTaxCd = value?.ToUpper(); } }
        private string _altStateCode;
        [JsonPropertyName("altStatecode")]
        public string AltStatecode { get { return _altStateCode?.ToUpper(); } set { _altStateCode = value?.ToUpper(); } }
        private string _altStateName;
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public string AltStateName { get { return _altStateName?.ToUpper(); } set { _altStateName = value?.ToUpper(); } }
        [JsonPropertyName("altTaxCode")]
        public int? AltTaxCode { get; set; }
        [JsonPropertyName("altExemptCode")]
        public int? AltExemptCode { get; set; }
        [JsonPropertyName("taxableFlag")]
        public int? TaxableFlag { get; set; }
        private string _taxExemptCode;
        public string TaxExemptNo { get { return _taxExemptCode?.ToUpper(); } set { _taxExemptCode = value?.ToUpper(); } }
        public int? ExemptRateCode { get; set; }
        private string _salesManName;
        [JsonPropertyName("salesmanName")]
        public string SalesmanName { get { return _salesManName?.ToUpper(); } set { _salesManName = value?.ToUpper(); } }
        [JsonPropertyName("statementFlag")]
        public bool? StatementFlag { get; set; }

        public long? TaxExemptCd { get; set; }

        //For Physical Address Types
        private string _countryNm;
        [Required]
        [JsonPropertyName("countryName")]
        public string CountryNm { get { return _countryNm?.ToUpper(); } set { _countryNm = value?.ToUpper(); } }
        private string _countryCd;
        public string CountryCd { get { return _countryCd?.ToUpper(); } set { _countryCd = value?.ToUpper(); } }
        private string _cityCd;
        public string CityCd { get { return _cityCd?.ToUpper(); } set { _cityCd = value?.ToUpper(); } }

        private string _city;
        [Required]
        [JsonPropertyName("city")]
        public string CityNm { get { return _city?.ToUpper(); } set { _city = value?.ToUpper(); } }
        private string _state;
        [Required]
        [JsonPropertyName("state")]
        public string StateCd { get { return _state?.ToUpper(); } set { _state = value?.ToUpper(); } }
        private string _stateName;
        public string StateName { get { return _stateName?.ToUpper(); } set { _stateName = value?.ToUpper(); } }
        private string _zip;
        [Required]
        [JsonPropertyName("zip")]
        public string ZipCd { get { return _zip?.ToUpper(); } set { _zip = value?.ToUpper(); } }
        private string _phoneNo;
        [Required]
        [JsonPropertyName("telephoneNumber")]
        public string PhoneNo { get { return _phoneNo?.ToUpper(); } set { _phoneNo = value?.ToUpper(); } }

        //For attention Address Types
        private string _attentionCountryName;
        [JsonPropertyName("attentioncountryName")]
        public string AttentionCountryNm { get { return _attentionCountryName?.ToUpper(); } set { _attentionCountryName = value?.ToUpper(); } }
        private string _attentionCity;
        [JsonPropertyName("attentioncity")]
        public string AttentionCityNm { get { return _attentionCity?.ToUpper(); } set { _attentionCity = value?.ToUpper(); } }
        private string _attentionState;
        [JsonPropertyName("attentionstate")]
        public string AttentionStateCd { get { return _attentionState?.ToUpper(); } set { _attentionState = value?.ToUpper(); } }
        private string _attentionZip;
        [JsonPropertyName("attentionzip")]
        public string AttentionZipCd { get { return _attentionZip?.ToUpper(); } set { _attentionZip = value?.ToUpper(); } }
        private string _attentionTelephone;
        [JsonPropertyName("attentiontelephoneNumber")]
        public string AttentionInforBpNo { get { return _attentionTelephone?.ToUpper(); } set { _attentionTelephone = value?.ToUpper(); } }

        // For Canadian Address Types
        private string _canadianCountryNm;
        [JsonPropertyName("canadianCountryName")]
        public string CanadianCountryNm { get { return _canadianCountryNm?.ToUpper(); } set { _canadianCountryNm = value?.ToUpper(); } }
        private string _canadianCity;
        [JsonPropertyName("canadianCity")]
        public string CanadianCityNm { get { return _canadianCity?.ToUpper(); } set { _canadianCity = value?.ToUpper(); } }
        private string _canadianState;
        [JsonPropertyName("canadianState")]
        public string CanadianStateCd { get { return _canadianState?.ToUpper(); } set { _canadianState = value?.ToUpper(); } }
        private string _canadianZip;
        [JsonPropertyName("canadianZip")]
        public string CanadianZipCd { get { return _canadianZip?.ToUpper(); } set { _canadianZip = value?.ToUpper(); } }
        private string _canadianPhoneNo;
        [JsonPropertyName("canadianTelephoneNumber")]
        public string CanadianInforBpNo { get { return _canadianPhoneNo?.ToUpper(); } set { _canadianPhoneNo = value?.ToUpper(); } }

        private string _startDate;
        public string StartDate { get { return _startDate?.ToUpper(); } set { _startDate = value?.ToUpper(); } }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public bool? AllowSubstitutions { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public bool? MandatoryNotes { get; set; }

        public long? OtherArNo { get; set; }
        public int? TaxFlag { get; set; }

        public decimal? CreditLimit { get; set; }
        public string BillingTerms { get { return _billingTerms?.ToUpper(); } set { _billingTerms = value?.ToUpper(); } }
        private string _billingTerms;
        private string _addr3Text1;
        public string Addr3Text1 { get { return _addr3Text1?.ToUpper(); } set { _addr3Text1 = value?.ToUpper(); } }
        private string _addr3Text2;
        public string Addr3Text2 { get { return _addr3Text2?.ToUpper(); } set { _addr3Text2 = value?.ToUpper(); } }
        private string _addr3Text3;
        public string Addr3Text3 { get { return _addr3Text3?.ToUpper(); } set { _addr3Text3 = value?.ToUpper(); } }
        public long? MasterCustNo { get; set; }

        private string _customerCategory;
        [JsonPropertyName("customerCategory")]
        public string CustomerCategory { get { return _customerCategory?.ToUpper(); } set { _customerCategory = value?.ToUpper(); } }

        public int? PrimaryLocNo { get; set; }
        public string SentToWMSInd { get; set; }
        public string LastTransactionCd { get; set; }

    }
}
