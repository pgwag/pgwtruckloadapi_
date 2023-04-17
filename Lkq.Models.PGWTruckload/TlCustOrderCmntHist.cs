namespace Lkq.Models.PGWTruckload
{
    public partial class TlCustOrderCmntHist
    {
        public string OrderNo { get; set; }
        public int? LineNo { get; set; }
        public byte? ExtraLineNo { get; set; }
        public string CmntTypeCd { get; set; }
        public string CmntText { get; set; }
    }
}
