using System;
using System.Collections.Generic;
using System.Text;

namespace Lkq.Models.PGWTruckload
{
    public class TlSpaPrice
    {
        public int Price_No { get; set; }
        public string PriceTypeCd { get; set; }
        public string RegObsInd { get; set; }
        public int PartUidNo { get; set; }
        public DateTime EffDt { get; set; }
        public DateTime ExpDt { get; set; }
        public int VolBreakQty { get; set; }
    }
}
