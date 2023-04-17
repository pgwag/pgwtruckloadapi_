using System;

namespace Lkq.Models.PGWTruckload
{
    public partial class TlPriceType
    {
        public string PriceTypeCd { get; set; }
        public string PriceTypeShortDesc { get; set; }
        public string PriceTypeDesc { get; set; }
        public byte? ValidationOrderNo { get; set; }
        public byte? SortOrderNo { get; set; }
        public DateTime? InsertDt { get; set; }
        public string RestrictSearchInd { get; set; }
    }
}
