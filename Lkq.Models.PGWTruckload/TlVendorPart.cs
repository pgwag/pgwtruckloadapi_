using System;

namespace Lkq.Models.PGWTruckload
{
    public class TlVendorPart
    {
        public string VendorCd { get; set; }
        public int PartUidNo { get; set; }
        public string TrademarkCd { get; set; }
        public bool? SourcePriorityCd { get; set; }
        public string VendorPartNo { get; set; }
        public byte? LeadTimeDays { get; set; }
        public decimal? PriceMarkupMult { get; set; }
        public string PriceMarkupCd { get; set; }
        public short? StdPackQty { get; set; }
        public short? MinOrderQty { get; set; }
        public int? PalletQty { get; set; }
        public short? MasterCaseQty { get; set; }
        public short? InnerPkgQty { get; set; }
        public short? SingleUnitQty { get; set; }
        public short? VendorOrderQty { get; set; }
        public string TariffNo { get; set; }
        public string MfgInd { get; set; }
        public decimal? SpclVendorPrice { get; set; }
        public string SpclVendorPriceInd { get; set; }
        public DateTime? SpclVendorPriceDt { get; set; }
        public DateTime? SpclVendorPriceEffDt { get; set; }
        public DateTime? SpclVendorPriceExpDt { get; set; }
        public DateTime? InsertDt { get; set; }
        public string UserIdNo { get; set; }
        public DateTime? UpdateDt { get; set; }
        public string UpdateUserIdNo { get; set; }
        public string NaftaCertifiedInd { get; set; }
        public string CountryOfOriginCd { get; set; }
        public string PreferenceCriterionCd { get; set; }
        public string ApprovedPartInd { get; set; }
        public DateTime? ApprovedPartDt { get; set; }
        public byte? DirectLeadTimeDays { get; set; }
        public virtual TlVendor VendorCdNavigation { get; set; }
    }
}
