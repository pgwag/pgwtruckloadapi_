using System;

namespace Lkq.Models.PGWTruckload
{
    /// <summary>
    /// 
    /// </summary>
    public partial class TlSundryPart
    {
        public int PartUidNo { get; set; }
        public string SundryPartNo { get; set; }
        public string MfgCd { get; set; }
        public string PartDesc { get; set; }
        public string PartStatusCd { get; set; }
        public string OldIntrlSundNo { get; set; }
        public string ArgPartNo { get; set; }
        public short? SundryCatgryCd { get; set; }
        public short? LookupCatgryCd { get; set; }
        public short? LookupTypeCd { get; set; }
        public int? SupplyPartUidNo { get; set; }
        public int? XrefPartUidNo { get; set; }
        public string NagsSundryPartNo { get; set; }
        public decimal? PartLengthIn { get; set; }
        public decimal? PartHeightIn { get; set; }
        public decimal? PartWidthIn { get; set; }
        public decimal? PartWgtLbs { get; set; }
        public string OnHoldInd { get; set; }
        public DateTime? OnHoldDt { get; set; }
        public short? BrchOrderQty { get; set; }
        public short? CustOrderQty { get; set; }
        public short? InitOrderQty { get; set; }
        public int? MsdsRefNo { get; set; }
        public string HazardCd { get; set; }
        public string AirFreightInd { get; set; }
        public string GroundTransInd { get; set; }
        public string JustInTimeDelivInd { get; set; }
        public string DirectShipInd { get; set; }
        public string CanadaAvailInd { get; set; }
        public string AdvAddInd { get; set; }
        public int? Carton1InsertUidNo { get; set; }
        public byte? Carton1InsertQty { get; set; }
        public int? Carton2InsertUidNo { get; set; }
        public byte? Carton2InsertQty { get; set; }
        public int? PendSlashUidNo { get; set; }
        public string PendVendDirectCd { get; set; }
        public DateTime? PendVendDirectDt { get; set; }
        public string RestrictDistInd { get; set; }
        public DateTime? RestrictDistDt { get; set; }
        public string PendDiscInd { get; set; }
        public DateTime? PendDiscDt { get; set; }
        public string InvalidPartInd { get; set; }
        public DateTime? InvalidPartDt { get; set; }
        public DateTime? NewDt { get; set; }
        public DateTime? AvailDt { get; set; }
        public DateTime? DiscontinueDt { get; set; }
        public DateTime? SlashDt { get; set; }
        public string StdSourceCd { get; set; }
        public DateTime? InsertDt { get; set; }
        public string UserIdNo { get; set; }
        public DateTime? UpdateDt { get; set; }
        public string UpdateUserIdNo { get; set; }
        public string ForecastCd { get; set; }
        public string TaxInd { get; set; }
        public string InforPartCd { get; set; }
        public string InforMsgText { get; set; }
        public DateTime? InforInsertDt { get; set; }
        public DateTime? InforUpdateDt { get; set; }
        public int? InforItemGroupNo { get; set; }
        public string ConsignPartInd { get; set; }
        public string ConsignTypeCd { get; set; }

    }
}
