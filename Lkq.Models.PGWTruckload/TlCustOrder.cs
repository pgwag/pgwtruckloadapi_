using System;
using System.Collections.Generic;

namespace Lkq.Models.PGWTruckload
{
    /// <summary>
    ///
    /// </summary>
    public partial class TlCustOrder
    {
        public TlCustOrder()
        {
            TlCustOrderCmnts = new HashSet<TlCustOrderCmnt>();
            TlCustOrderParts = new HashSet<TlCustOrderPart>();
            //TlSpclOrderPrices = new HashSet<TlSpclOrderPrice>();
        }

        public string OrderNo { get; set; }
        public int? OrderPrimeNo { get; set; }
        public byte? OrderSubNo { get; set; }
        public int? OrigOrderNo { get; set; }
        public long? PreInvoiceNo { get; set; }
        public long? InvoiceNo { get; set; }
        public string InvoiceHoldInd { get; set; }
        public string CreditMemoCd { get; set; }
        public string CreditMemoReasonCd { get; set; }
        public string EstimateInd { get; set; }
        public decimal? EstimatedPackers { get; set; }
        public bool? HoldCd { get; set; }
        public string CustPoNo { get; set; }
        public string RequestNo { get; set; }
        public int? LoadNo { get; set; }
        public string ExportIntNo { get; set; }
        public int? ArNo { get; set; }
        public long? CustNo { get; set; }
        public int? BillToNo { get; set; }
        public long? ShipToNo { get; set; }
        public string OldCustNo { get; set; }
        public string OldBillToNo { get; set; }
        public string OldShipToNo { get; set; }
        public int? ArCustNo { get; set; }
        public int? LocNo { get; set; }
        public DateTime? OrderDt { get; set; }
        public DateTime? ShipDt { get; set; }
        public DateTime? InvoiceDt { get; set; }
        public DateTime? UsePriceDt { get; set; }
        public string PriceTypeCd { get; set; }
        public string OrderTypeCd { get; set; }
        public string OrderSourceCd { get; set; }
        public string OrderStatusCd { get; set; }
        public string DirectShipCd { get; set; }
        public string LockOrderCd { get; set; }
        public string PaymtTermsCd { get; set; }
        public decimal? PaymtTermsPct { get; set; }
        public string PaymtTermsDesc { get; set; }
        public string InterIncoTermsCd { get; set; }
        public string InterIncoTermsDesc { get; set; }
        public string FinalIncoTermsCd { get; set; }
        public string FinalIncoTermsDesc { get; set; }
        public string ContainerText1 { get; set; }
        public string ContainerText2 { get; set; }
        public string ContainerText3 { get; set; }
        public string ContainerText4 { get; set; }
        public string ContainerText5 { get; set; }
        public string RetPalletCd { get; set; }
        public string ContainerTypeCd { get; set; }
        public int? LeadTimeDays { get; set; }
        public int? OrderPalletQty { get; set; }
        public string RoutingDesc { get; set; }
        public decimal? FreightAmt { get; set; }
        public string FreightTypeCd { get; set; }
        public string BillOfLadingNo { get; set; }
        public decimal? MiscChgAmt { get; set; }
        public byte? AddOn1Cd { get; set; }
        public decimal? AddOn1Amt { get; set; }
        public byte? AddOn2Cd { get; set; }
        public decimal? AddOn2Amt { get; set; }
        public byte? AddOn3Cd { get; set; }
        public decimal? AddOn3Amt { get; set; }
        public string OrderTakenByNm { get; set; }
        public string UserId { get; set; }
        public string SoldToCustNm { get; set; }
        public string SoldToAddr1 { get; set; }
        public string SoldToAddr2 { get; set; }
        public string SoldToAddr3 { get; set; }
        public string SoldToCityNm { get; set; }
        public string SoldToStateCd { get; set; }
        public string SoldToProvinceCd { get; set; }
        public string SoldToCountryCd { get; set; }
        public string SoldToZipCd { get; set; }
        public string RemitToNm { get; set; }
        public string RemitToAddr1 { get; set; }
        public string RemitToAddr2 { get; set; }
        public string RemitToCityNm { get; set; }
        public string RemitToStateCd { get; set; }
        public string RemitToCountryCd { get; set; }
        public string RemitToZipCd { get; set; }
        public string ShipToCustNm { get; set; }
        public string ShipToAddr1 { get; set; }
        public string ShipToAddr2 { get; set; }
        public string ShipToAddr3 { get; set; }
        public string ShipToCityNm { get; set; }
        public string ShipToStateCd { get; set; }
        public string ShipToCountryCd { get; set; }
        public string ShipToZipCd { get; set; }
        public string ShipToProvinceCd { get; set; }
        public string PricedInd { get; set; }
        public string SpclPriceInd { get; set; }
        public DateTime? LastPricedDt { get; set; }
        public decimal? SalesTaxPct { get; set; }
        public decimal? SalesTaxAmt { get; set; }
        public decimal? GstTaxPct { get; set; }
        public decimal? GstTaxAmt { get; set; }
        public string PstOnGstInd { get; set; }
        public decimal? FreightSurchargeAmt { get; set; }
        public string CurrencyCd { get; set; }
        public decimal? ExchangeRt { get; set; }
        public decimal? TermsDiscPct { get; set; }
        public string ExpressInvoiceInd { get; set; }
        public DateTime? ReceivedDt { get; set; }
        public int? AgilityPoNo { get; set; }
        public DateTime? LastPrintDt { get; set; }
        public string LastPrintErrorInd { get; set; }
        public string LastPrintErrorText { get; set; }
        public DateTime? InvoicePrintDt { get; set; }
        public DateTime? CancelDt { get; set; }
        public string InvoicedInd { get; set; }
        public DateTime? ShipProcDt { get; set; }
        public DateTime? SysProcDt { get; set; }
        public string BatchProcessInd { get; set; }
        public DateTime? InvoicePdfCreateDt { get; set; }
        public string InvoicePdfFileNm { get; set; }
        public DateTime? InvoicePdfProcDt { get; set; }
        public DateTime? InsertDt { get; set; }
        public DateTime? LastLoadDt { get; set; }
        public string OrigCreditMemoCd { get; set; }
        public decimal? TransChgAmt { get; set; }
        public decimal? TransChgUnitAmt { get; set; }
        public int? AcctDt { get; set; }
        public int? ShipAcctDt { get; set; }
        public decimal? InlandFreightAmt { get; set; }
        public short? WinsOrderPalletQty { get; set; }
        public DateTime? RevealPdfCreateDt { get; set; }
        public string RevealPdfFileNm { get; set; }
        public decimal? RepackHandlingFeeAmt { get; set; }
        public string DestCd { get; set; }
        public string CustDestCd { get; set; }
        public string ProgramId { get; set; }
        public string ProgramOrderId { get; set; }
        public decimal? DelSurchTaxAmt { get; set; }
        public decimal? DelSurchGstAmt { get; set; }
        public decimal? RepackTaxAmt { get; set; }
        public decimal? RepackGstAmt { get; set; }
        public decimal? TariffChgAmt { get; set; }
        public decimal? ContainerChgAmt { get; set; }
        public decimal? ContainerTaxAmt { get; set; }
        public decimal? ContainerGstAmt { get; set; }
        public int? OrderWgt { get; set; }
        
        public DateTime? RequestedDt { get; set; }
        public DateTime? ScheduleTime { get; set; }
        public DateTime? DeliveryDt { get; set; }
        public DateTime? ScheduleDt { get; set; }
        public int? LoadSequence { get; set; }
        public string AllowBackOrders { get; set; }
        public string AimIncompleteFlag { get; set; }
        public int? SalesPersonCd { get; set; }
        public string PhoneNo { get; set; }
        public decimal? Discount { get; set; }
        public string FullSteelRackInd { get; set; }
        public string AimbocsProcessing { get; set; }
        public long? TaxCd { get; set; }
        public string PadId { get; set; }
        /// <summary>
        /// Record update user Id
        /// </summary>
        public string UpdateUserId { get; set; }
        /// <summary>
        /// Record updated date
        /// </summary>
        public DateTime? UpdateDate { get; set; }
        public string CarrierServiceLevel { get; set; }
        public string ProNumber { get; set; }
        public string CarrierCode { get; set; }
        public string CarrierScac { get; set; }
        public string SealNumber { get; set; }
        public string OrderPriorityInd { get; set; }
        public string ExactQtyInd { get; set; }

        public string WmsOrderStatusCd { get; set; }
        public string EosSourceFileName { get; set; }
        public string OrderInformation { get; set; }
        public string InvoicePdfTemplateCd { get; set; }
        //public decimal? Estimated_packers { get; set; }
        public virtual TlCustomer CustNoNavigation { get; set; }
        public virtual ICollection<TlCustOrderCmnt> TlCustOrderCmnts { get; set; }
        public virtual ICollection<TlCustOrderPart> TlCustOrderParts { get; set; }
    }
}