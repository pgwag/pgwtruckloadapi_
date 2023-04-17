using System;
using System.Collections.Generic;
using System.Text;

namespace Lkq.Models.PGWTruckload
{
    public partial class TlBuildLoadTemp
    {
        public int TlBuildLoadId { get; set; }
        public string OrderNo { get; set; }
        public int? LoadNo { get; set; }
        public DateTime? ScheduleDt { get; set; }
        public DateTime? InsertDt { get; set; }
        public string ProcessedInd { get; set; }
        public int? RouteNo { get; set; }
        public int? LoadSequence { get; set; }
    }
}
