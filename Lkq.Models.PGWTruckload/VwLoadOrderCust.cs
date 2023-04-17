using System;
using System.Collections.Generic;
using System.Text;

namespace Lkq.Models.PGWTruckload
{
    public partial class VwLoadOrderCust
    {
        public int LoadNo { get; set; }
        public string OrderNo { get; set; }
        public int? LoadSequence { get; set; }
        public string ShipToNmCity { get; set; }
    }
}
