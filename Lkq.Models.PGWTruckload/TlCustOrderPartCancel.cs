using System;

namespace Lkq.Models.PGWTruckload

{

    public partial class TlCustOrderPartCancel
    {

        //public int? PartCancelId { get; set; }
        public string OrderNo { get; set; }
        public short LineNo { get; set; }
        public byte? ExtraLineNo { get; set; }
        public string PartNo { get; set; }
        public string ArgPartNo { get; set; }
        public string TrademarkCd { get; set; }
        public string CommentInd { get; set; }
        public int? PartUidNo { get; set; }
        public string PartDesc { get; set; }
        public string OrigPartNo { get; set; }
        public string OrigSubPartNo { get; set; }
        public string OrigInterchgPartNo { get; set; }
        public string PartNoFlag { get; set; }
        public string CustPartNo { get; set; }
        public string ItemPoNo { get; set; }
        public short? OrderQty { get; set; }
        public int? OrigOrderQty { get; set; }
        public int? ReleaseQty { get; set; }
        public short? ShipQty { get; set; }
        public string MissShipCd { get; set; }
        public short? CreditQty { get; set; }
        public string LineCreditInd { get; set; }
        public string CreditMemoReasonCd { get; set; }
        public string PrismInvtCd { get; set; }
        public string RestrictInd { get; set; }
        public string HoldRestrictInd { get; set; }
        public string UomCd { get; set; }
        public string PkgTypeCd { get; set; }
        public string OriginCountryCd { get; set; }
        public string ShipCaseIdNo { get; set; }
        public short? TotShipQty { get; set; }
        public decimal? PrismPrice { get; set; }
        public decimal? SellingPrice { get; set; }
        public decimal? RejObsUnitAmt { get; set; }
        public decimal? TermsDiscUnitAmt { get; set; }
        public string PriceCd { get; set; }
        public int? PriceNo { get; set; }
        public decimal? TlPrice { get; set; }
        public string NetPriceInd { get; set; }
        public DateTime? TlPriceEffDt { get; set; }
        public decimal? StdCost { get; set; }
        public decimal? MktStdCost { get; set; }
        public string DiscCatgryCd { get; set; }
        public decimal? DiscPct { get; set; }
        public decimal? NetPrice { get; set; }
        public DateTime? SpaPriceEffDt { get; set; }
        public string SpaRejObsInd { get; set; }
        public short? VolBreakQty { get; set; }
        public decimal? RejObsPct { get; set; }
        public string RejObsCd { get; set; }
        public int? MissShipPartUidNo { get; set; }
        public string OrigMissShipCd { get; set; }
        public decimal? MoparFreightAmt { get; set; }
        public decimal? MoparPkgAmt { get; set; }
        public string ItemDestCd { get; set; }
        public string ItemCustDestCd { get; set; }
        public string ItemProgramId { get; set; }
        public string ItemProgramOrderId { get; set; }
        public decimal? SalesTaxAmt { get; set; }
        public decimal? GstTaxAmt { get; set; }
        public string LineOfBusinessCd { get; set; }
        public DateTime? CancelDt { get; set; }      
        public string PartFailedDueTO { get; set; }
        /// <summary>
        /// Record Insert user id
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// Record insert date
        /// </summary>
        public DateTime? InsertDate { get; set; }
        /// <summary>
        /// Record update user Id
        /// </summary>
        public string UpdateUserId { get; set; }

        /// <summary>
        /// Record updated date
        /// </summary>
        public DateTime? UpdateDate { get; set; }
        public decimal? MoparBulkPkgAmt { get; set; }
        public string BatchSendind { get; set; }
        public string AddOnPartInd { get; set; }
        public int? CanPartUidNo { get; set; }
        public string CanArgPartNo { get; set; }
        public string CancelUserIdNo { get; set; }
    }
    
}
