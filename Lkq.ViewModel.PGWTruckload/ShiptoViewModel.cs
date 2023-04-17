using System;
using System.Text.Json.Serialization;

namespace Lkq.ViewModel.PGWTruckload
{
    public class ShiptoViewModel
    {
        [JsonPropertyName("shipToNumber")]
        public long ShipToNo { get; set; }
        [JsonPropertyName("customerNumber")]
        public int CustNo { get; set; }
        [JsonPropertyName("keyword")]
        public string OldCustNo { get { return _oldCustNm?.ToUpper(); } set { _oldCustNm = value?.ToUpper(); } }
        private string _oldCustNm;
        [JsonPropertyName("customerName")]
        public string CustNm { get { return _custNm?.ToUpper(); } set { _custNm = value?.ToUpper(); } }
        private string _custNm;
        [JsonPropertyName("customerType")]
        public string Custtype { get { return _custType?.ToUpper(); } set { _custType = value?.ToUpper(); } }
        private string _custType;
        [JsonPropertyName("SIC")]
        public string SIC { get { return _sic?.ToUpper(); } set { _sic = value?.ToUpper(); } }
        private string _sic;
        [JsonPropertyName("countryName")]
        public string CountryNm { get { return _country?.ToUpper(); } set { _country = value?.ToUpper(); } }
        private string _country;
        [JsonPropertyName("city")]
        public string CityNm { get { return _city?.ToUpper(); } set { _city = value?.ToUpper(); } }
        private string _city;
        [JsonPropertyName("state")]
        public string StateCd { get { return _state?.ToUpper(); } set { _state = value?.ToUpper(); } }
        private string _state;
        [JsonPropertyName("zip")]
        public string ZipCd { get { return _zipCd?.ToUpper(); } set { _zipCd = value?.ToUpper(); } }
        private string _zipCd;
        [JsonPropertyName("telephoneNumber")]
        public string InforBpNo { get { return _inforBpNo?.ToUpper(); } set { _inforBpNo = value?.ToUpper(); } }
        private string _inforBpNo;
        [JsonPropertyName("salesmanNumber")]
        public string SalesmanNumber { get { return _salesManNumber?.ToUpper(); } set { _salesManNumber = value?.ToUpper(); } }
        private string _salesManNumber;
        [JsonPropertyName("divisionNumber")]
        public string DivissionNumber { get { return _divisionNumber?.ToUpper(); } set { _divisionNumber = value?.ToUpper(); } }
        private string _divisionNumber;
        [JsonPropertyName("companyCode")]
        public string CompanyCode { get { return _companyCode?.ToUpper(); } set { _companyCode = value?.ToUpper(); } }
        private string _companyCode;
        [JsonPropertyName("terms")]
        public string PartSplitInd { get { return _partSplitInd?.ToUpper(); } set { _partSplitInd = value?.ToUpper(); } }
        private string _partSplitInd;
        [JsonPropertyName("cODComment")]
        public string CODComment { get { return _codComment?.ToUpper(); } set { _codComment = value?.ToUpper(); } }
        private string _codComment;
        [JsonPropertyName("shipVia")]
        public string ShipVia { get { return _shipVia?.ToUpper(); } set { _shipVia = value?.ToUpper(); } }
        private string _shipVia;
        [JsonPropertyName("serviceCharge")]
        public bool ServiceCharge { get; set; }
        [JsonPropertyName("inProcessAmount")]
        public int? InProcessAmount { get; set; }
        [JsonPropertyName("startDate")]
        public DateTime? Startdate { get; set; }
        [JsonPropertyName("mandotoryPONumbers")]
        public bool? MandotoryPONumbers { get; set; }
        [JsonPropertyName("commission")]
        public double? Commission { get; set; }
        [JsonPropertyName("creditLimit")]
        public bool? CreditLimit { get; set; }
        [JsonPropertyName("printPriceOnAck")]
        public bool PrintPriceOnAck { get; set; }
        [JsonPropertyName("allowBackOrders")]
        public bool? AllowBackOrders { get; set; }
        [JsonPropertyName("discountPercentage")]
        public double? DiscountPercentage { get; set; }
        [JsonPropertyName("freightAllowancePercentage")]
        public double? FreightAllowancePercentage { get; set; }
        [JsonPropertyName("otherARNumber")]
        public long? OtherArNo { get; set; }

        [JsonPropertyName("taxRateCode")]
        public int? TaxRateCode { get; set; }
        [JsonPropertyName("stateforTax")]
        public string StateforTax { get { return _stateForTax?.ToUpper(); } set { _stateForTax = value?.ToUpper(); } }
        private string _stateForTax;
        [JsonPropertyName("altStatecode")]
        public string AltStatecode { get { return _altStateCode?.ToUpper(); } set { _altStateCode = value?.ToUpper(); } }
        private string _altStateCode;
        [JsonPropertyName("altTaxCode")]
        public int? AltTaxCode { get; set; }
        [JsonPropertyName("altExemptCode")]
        public int? AltExemptCode { get; set; }
        [JsonPropertyName("taxableFlag")]
        public int? TaxableFlag { get; set; }
        [JsonPropertyName("exemptRateCode")]
        public int? ExemptRateCode { get; set; }

        [JsonPropertyName("allowSubstitutions")]
        public bool AllowSubstitutions { get; set; }
        [JsonPropertyName("noPastDueCheck")]
        public int NoPastDueCheck { get; set; }
        [JsonPropertyName("SLC")]
        public bool SLC { get; set; }
        [JsonPropertyName("faxNumber")]
        public long? FaxNumber { get; set; }
        [JsonPropertyName("mandotoryNotes")]
        public bool MandotoryNotes { get; set; }

        [JsonPropertyName("orderTypeCd")]
        public string OrderTypeCd { get { return _orderTypeCd?.ToUpper(); } set { _orderTypeCd = value?.ToUpper(); } }
        private string _orderTypeCd;
        [JsonPropertyName("palletRoundingInd")]
        public bool PalletRoundingInd { get; set; }
        [JsonPropertyName("maxPalletQty")]
        public int? MaxPalletQty { get; set; }
        [JsonPropertyName("maxWgtQty")]
        public int? MaxWgtQty { get; set; }
        [JsonPropertyName("leadTmCd")]
        public short LeadTmCd { get; set; }
        [JsonPropertyName("fullSteelRackInd")]
        public string FullSteelRackInd { get { return _fullsteelRackInd?.ToUpper(); } set { _fullsteelRackInd = value?.ToUpper(); } }
        private string _fullsteelRackInd;
        [JsonPropertyName("interchgInd")]
        public bool InterchgInd { get; set; }
        [JsonPropertyName("busAnalystUserIdNo")]
        public string BusAnalystUserIdNo { get { return _businessAnalystUserIdNo?.ToUpper(); } set { _businessAnalystUserIdNo = value?.ToUpper(); } }
        private string _businessAnalystUserIdNo;
        [JsonPropertyName("billToNo")]
        public string BillToNo { get { return _billToNo?.ToUpper(); } set { _billToNo = value?.ToUpper(); } }
        private string _billToNo;
        [JsonPropertyName("invoiceByPO")]
        public bool InvoiceByPO { get; set; }

        //For attention Address Types

        [JsonPropertyName("attentioncountryName")]
        public string AttentionCountryNm { get { return _attentionCountryNm?.ToUpper(); } set { _attentionCountryNm = value?.ToUpper(); } }
        private string _attentionCountryNm;

        [JsonPropertyName("attentioncity")]
        public string AttentionCityNm { get { return _attentionCityNm?.ToUpper(); } set { _attentionCityNm = value?.ToUpper(); } }
        private string _attentionCityNm;

        [JsonPropertyName("attentionstate")]
        public string AttentionStateCd { get { return _attentionStateCd?.ToUpper(); } set { _attentionStateCd = value?.ToUpper(); } }
        private string _attentionStateCd;

        [JsonPropertyName("attentionzip")]
        public string AttentionZipCd { get { return _attentionZipCd?.ToUpper(); } set { _attentionZipCd = value?.ToUpper(); } }
        private string _attentionZipCd;

        [JsonPropertyName("attentiontelephoneNumber")]
        public string AttentionInforBpNo { get { return _attentionInforBpNo?.ToUpper(); } set { _attentionInforBpNo = value?.ToUpper(); } }
        private string _attentionInforBpNo;

        // For Canadian Address Types

        [JsonPropertyName("canadianCountryName")]
        public string CanadianCountryNm { get { return _canadianCountryNm?.ToUpper(); } set { _canadianCountryNm = value?.ToUpper(); } }
        private string _canadianCountryNm;

        [JsonPropertyName("canadianCity")]
        public string CanadianCityNm { get { return _canadianCitynm?.ToUpper(); } set { _canadianCitynm = value?.ToUpper(); } }
        private string _canadianCitynm;

        [JsonPropertyName("canadianState")]
        public string CanadianStateCd { get { return _canadianState?.ToUpper(); } set { _canadianState = value?.ToUpper(); } }
        private string _canadianState;

        [JsonPropertyName("canadianZip")]
        public string CanadianZipCd { get { return _canadianZipCd?.ToUpper(); } set { _canadianZipCd = value?.ToUpper(); } }
        private string _canadianZipCd;

        [JsonPropertyName("canadianTelephoneNumber")]
        public string CanadianInforBpNo { get { return _canadianinfoBPNo?.ToUpper(); } set { _canadianinfoBPNo = value?.ToUpper(); } }
        private string _canadianinfoBPNo;

    }
}
