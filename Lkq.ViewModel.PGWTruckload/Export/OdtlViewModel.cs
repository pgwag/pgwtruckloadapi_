using System;

namespace Lkq.ViewModel.PGWTruckload.Export
{
    public class OdtlViewModel
    {
        public string OrderNo { get; set; }
        /// <summary>
        /// New Field
        /// </summary>
        public string FullPalletInd { get; set; }
        /// <summary>
        /// TlSundryPart
        /// </summary>
        public string SundryPartNo { get; set; }
        /// <summary>
        /// substr(tl_glass_part.nags_no,1,2) - null for sundry part
        /// </summary>
        public string NagsPrefix { get; set; }
        /// <summary>
        /// substr(tl_glass_part.nags_no,3,5) - null for sundry part
        /// </summary>
        public string NagsNo { get; set; }
        /// <summary>
        /// TlGlassPart
        /// </summary>
        public string ColorCd { get; set; }
        /// <summary>
        /// TlGlassPart
        /// </summary>
        public string HdweInd { get; set; }
        /// <summary>
        /// TlGlassPart
        /// </summary>
        public string MrktBrandCd { get; set; }
        /// <summary>
        /// if order_qty = 0 , then (orig_order_qty * -1), else order_qty
        /// </summary>
        public int OrderQty { get; set; }
        /// <summary>
        /// This is null field
        /// </summary>
        public decimal PartPrice { get; set; }
        /// <summary>
        ///TlCustOrderPart
        /// </summary>
        public string UomCd { get; set; }
        /// <summary>
        ///TlCustOrderPart
        /// </summary>
        public int? OrigOrderQty { get; set; }
        /// <summary>
        /// TlVendorPart
        /// </summary>
        public short? StdPackQty { get; set; }
        /// <summary>
        /// TlCustOrder
        /// </summary>
        public int? LocNo { get; set; }
        /// <summary>
        /// This is null field
        /// </summary>
        public string Additives { get; set; }
        /// <summary>
        /// Thisis null field
        /// </summary>
        public string PackTypeCode { get; set; }
        /// <summary>
        ///TlCustOrderPart
        /// </summary>
        public string ItemPoNo { get; set; }
        /// <summary>
        ///TlCustOrderPart
        /// </summary>
        public string CustPartNo { get; set; }
        /// <summary>
        /// This is null field
        /// </summary>
        public string CusBin_Location { get; set; }
        /// <summary>
        /// This is null field
        /// </summary>
        public string NA { get; set; }
        /// <summary>
        /// New Field on tl_cust_order - I am not sure where this date is pulled from at this point
        /// </summary>
        public DateTime? EtaDate { get; set; }
        /// <summary>
        /// TlCustOrderPart
        /// </summary>
        public string ItemDestCd { get; set; }
        /// <summary>
        /// TlCustOrderPart
        /// </summary>
        public string ItemCustDestCd { get; set; }
        /// <summary>
        /// TlCustOrderPart
        /// </summary>
        public string ItemProgramId { get; set; }
        /// <summary>
        /// TlCustOrderPart
        /// </summary>
        public string ItemProgramOrderId { get; set; }

    }
}
