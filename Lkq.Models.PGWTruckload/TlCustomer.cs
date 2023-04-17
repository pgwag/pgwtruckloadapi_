using System;
using System.Collections.Generic;
namespace Lkq.Models.PGWTruckload
{
    public partial class TlCustomer
    {
        public TlCustomer()
        {
            TlCustOrders = new HashSet<TlCustOrder>();
            TlCustPriceProtects = new HashSet<TlCustPriceProtect>();
            TlCustomerShiptoBillToNoNavigations = new HashSet<TlCustomerShipto>();
            TlCustomerShiptoCustNoNavigations = new HashSet<TlCustomerShipto>();
        }
        public long CustNo { get; set; }
        public string OldCustNo { get; set; }
        public long? MasterCustNo { get; set; }
        public string BillToOnlyInd { get; set; }
        public string ActiveInd { get; set; }
        public string CustNm { get; set; }
        public string Addr1 { get; set; }
        public string Addr2 { get; set; }
        public string Addr3 { get; set; }
        public string CityNm { get; set; }
        public string StateCd { get; set; }
        public string ZipCd { get; set; }
        public string CountryNm { get; set; }
        public string ProvinceCd { get; set; }
        public int? ArNo { get; set; }
        public string PaymtTermsCd { get; set; }
        public string ArgCustTypeCd { get; set; }
        public int? SalesRespCd { get; set; }
        public int? SalesPersonCd { get; set; }
        public string CreditMgrNm { get; set; }
        public string CreditRatingCd { get; set; }
        public string InvoiceFormatCd { get; set; }
        public string BusAnalystUserIdNo { get; set; }
        public string EmailAddr { get; set; }
        public string AltEmailAddr { get; set; }
        public string OrderTypeCd { get; set; }
        public long? FaxPhoneNo { get; set; }
        public string TestInd { get; set; }
        public string PriceCountryCd { get; set; }
        public string CurrencyCd { get; set; }
        public int? PriceNo { get; set; }
        public string RejObsInd { get; set; }
        public string InterchgInd { get; set; }
        public string PartSplitInd { get; set; }
        public DateTime? InsertDate { get; set; }
        public string UserId { get; set; }
        public DateTime? UpdateDt { get; set; }
        public string UpdateUserIdNo { get; set; }
        public string InvoiceSortCd { get; set; }
        public string CsrInits { get; set; }
        public string MexicoInd { get; set; }
        public string InforBpNo { get; set; }
        public string InforAddrNo { get; set; }
        public DateTime? LastInvoiceSysProcDt { get; set; }
        public DateTime? LastCreditSysProcDt { get; set; }
        public string Addr3Text1 { get; set; }
        public string Addr3Text2 { get; set; }
        public string Addr3Text3 { get; set; }
        public string CountryCd { get; set; }
        public string SentToOracleInd { get; set; }
        public long? PhoneNo { get; set; }
        public string AllowBackOrders { get; set; }
        public string MandatoryPoNo { get; set; }
        public string StatementFlag { get; set; }
        public string CodComment { get; set; }
        public string ServiceCharge { get; set; }
        public long? ArcashScreenOpt { get; set; }
        public int? OtherArNo { get; set; }
        public string PrintPriceAcknowledge { get; set; }
        public int? TaxRateCd { get; set; }
        public string StateForTax { get; set; }
        public long? TaxExemptCd { get; set; }
        public decimal? Commission { get; set; }
        public string TaxExemptNo { get; set; }
        public int? FreightAllowance { get; set; }
        public string AltState { get; set; }
        public decimal? Discount { get; set; }
        public int? AltTaxCd { get; set; }
        public int? AltExemptCd { get; set; }
        public int? TaxFlag { get; set; }
        public int? ExemptRateCd { get; set; }
        public string AllowSubstitutions { get; set; }
        public string NoPastDueChk { get; set; }
        public string Slc { get; set; }
        public string MandatoryNotes { get; set; }
        public string Company { get; set; }
        public int? Division { get; set; }
        public DateTime? StartDt { get; set; }
        public string PalletRounding { get; set; }
        public int? MaxPalletsQty { get; set; }
        public int? MaxWeight { get; set; }
        public int? LeadTime { get; set; }
        public string FullSteelRackInd { get; set; }
        public string RepackSteelRackInd { get; set; }
        public string Contact { get; set; }
        public long? IntlPhone { get; set; }
        public long? IntlFax { get; set; }
        public string ArgGeoZone { get; set; }
        public string ArgGeoArea { get; set; }
        public string BranchGeoArea { get; set; }
        public string CustomerType { get; set; }
        public string ShipVia { get; set; }
        public string InvoiceByPoInd { get; set; }
        public string TopsCode { get; set; }
        public long? AltPhoneNo { get; set; }
        public long? AltIntlPhone { get; set; }
        public long? AltFax { get; set; }
        public long? AltIntlFax { get; set; }
        public string AltContact { get; set; }
        public decimal? Credit_Limit { get; set; }
        public string BillingTerms { get; set; }
        public virtual ICollection<TlCustOrder> TlCustOrders { get; set; }
        public virtual ICollection<TlCustPriceProtect> TlCustPriceProtects { get; set; }
        public virtual ICollection<TlCustomerShipto> TlCustomerShiptoBillToNoNavigations { get; set; }
        public virtual ICollection<TlCustomerShipto> TlCustomerShiptoCustNoNavigations { get; set; }
    }
}
