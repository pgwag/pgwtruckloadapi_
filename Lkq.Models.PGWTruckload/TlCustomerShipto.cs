using System;



namespace Lkq.Models.PGWTruckload
{
    public partial class TlCustomerShipto
    {
        public long ShipToNo { get; set; }
        public long CustNo { get; set; }
        public string OldShipToNo { get; set; }
        public long? BillToNo { get; set; }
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
        public string TaxExemptInd { get; set; }
        public int? SalesPersonCd { get; set; }
        public string InvoiceFormatCd { get; set; }
        public string EmailAddr { get; set; }
        public string AltContact { get; set; }
        public long? AltIntlPhone { get; set; }
        public long? AltPhoneNo { get; set; }
        public long? AltIntlFax { get; set; }
        public long? AltFax { get; set; }
        public string AltEmailAddr { get; set; }
        public string PalletRoundingInd { get; set; }
        public string FullSteelRackInd { get; set; }
        public string RepackSteelRackInd { get; set; }
        public string InterchgInd { get; set; }
        public int? MaxPalletQty { get; set; }
        public int? MaxWgtQty { get; set; }
        public int? LeadTmCd { get; set; }
        public string InvoiceByPoInd { get; set; }
        public long? FaxPhoneNo { get; set; }
        public string TestInd { get; set; }
        public int? CustFtpEdiId { get; set; }
        public int? CustStoreNo { get; set; }
        public string FctryDirectDescription { get; set; }
        public DateTime? InsertDate { get; set; }
        public string UserId { get; set; }
        public DateTime? UpdateDt { get; set; }
        public string UpdateUserIdNo { get; set; }
        public string CsrInits { get; set; }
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
        public long? ArCashScreenOpt { get; set; }
        public long? OtherArNo { get; set; }
        public string PrintPriceAcknowledge { get; set; }
        public int? TaxRateCd { get; set; }
        public string StateForTax { get; set; }
        public long? TaxExemptCd { get; set; }
        public decimal? Commission { get; set; }
        public string TaxExemptNo { get; set; }
        public int? FreightAllowance { get; set; }
        public string AlternateState { get; set; }
        public decimal? DiscountPer { get; set; }
        public int? AltTaxCd { get; set; }
        public int? AltExemptCd { get; set; }
        public int? TaxFlag { get; set; }
        public int? ExemptRateCd { get; set; }
        public string AllowSubstitutions { get; set; }
        public string NoPastDueChk { get; set; }
        public string SLC { get; set; }
        public string BusAnalystUserIdNo { get; set; }
        public string MandatoryNotes { get; set; }
        public string Contact { get; set; }
        public long? IntlPhone { get; set; }
        public long? IntlFax { get; set; }
        public string ArgGeoZone { get; set; }
        public string ArgGeoArea { get; set; }        
        public string BranchGeoArea { get; set; }
        public string CreditRating { get; set; }
        public string CustomerType { get; set; }
        public int? salesRespCd { get; set; }
        public string Company { get; set; }
        public int? Division { get; set; }
        public string shipVia { get; set; }
        public string OrderTypeCd { get; set; }
        public string BillToOnlyInd { get; set; }
        public string TopsCode { get; set; }
        public string CustomerCategory { get; set; }
        public string SentToWMSInd { get; set; }
        public int PrimaryLocNo { get; set; }
        public string LastTransactionCd { get; set; }
        public virtual TlCustomer BillToNoNavigation { get; set; }
        public virtual TlCustomer CustNoNavigation { get; set; }

    }
}
