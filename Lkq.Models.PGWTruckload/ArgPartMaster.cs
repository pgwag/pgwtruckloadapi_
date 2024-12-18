using System;

namespace Lkq.Models.PGWTruckload
{
    /// <summary>
    /// ArgPartMaster
    /// </summary>
    public partial class ArgPartMaster
    {
        /// <summary>
        /// 
        /// </summary>
        public ArgPartMaster()
        {
            //TlPalletQties = new HashSet<TlPalletQty>();
            //TlPartCmnts = new HashSet<TlPartCmnt>();
            //TlPriceCanada = new HashSet<TlPriceCanadum>();
            //TlPrices = new HashSet<TlPrice>();
            //TlStdcostYrEnds = new HashSet<TlStdcostYrEnd>();
            //TlStdcosts = new HashSet<TlStdcost>();
        }

        public int PartUidNo { get; set; }
        public string ArgPartNo { get; set; }
        public string PartDesc { get; set; }
        public string PartGroupCd { get; set; }
        public string PartCatgryCd { get; set; }
        public string PartStatusCd { get; set; }
        public string OnHoldInd { get; set; }
        public int? SupplyPartUidNo { get; set; }
        public string SupplyArgPartNo { get; set; }
        public string BaseCatgryCd { get; set; }
        public int? PalletQty { get; set; }
        public int? AgilityItemUidNo { get; set; }
        public byte? AgilityCatgryCd { get; set; }
        public DateTime? InsertDt { get; set; }
        public string UserIdNo { get; set; }
        public DateTime? UpdateDt { get; set; }
        public string UpdateUserIdNo { get; set; }
        public int? WinsPartNo { get; set; }
        public string ConsignPartInd { get; set; }
        public string ConsignTypeCd { get; set; }
        public string CostRestrictCd { get; set; }

        //public virtual ICollection<TlPalletQty> TlPalletQties { get; set; }
        //public virtual ICollection<TlPartCmnt> TlPartCmnts { get; set; }
        //public virtual ICollection<TlPriceCanadum> TlPriceCanada { get; set; }
        //public virtual ICollection<TlPrice> TlPrices { get; set; }
        //public virtual ICollection<TlStdcostYrEnd> TlStdcostYrEnds { get; set; }
        //public virtual ICollection<TlStdcost> TlStdcosts { get; set; }
    }
}
