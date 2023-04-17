using System;

namespace Lkq.Models.PGWTruckload
{
    public partial class TlBreakOrderSequence
    {
        public int SequenceId { get; set; }
        public string OrderNo { get; set; }
        public string Category { get; set; }
        public int? BreakOrderSequence { get; set; }
        public string UserId { get; set; }
        public string UpdateUserId { get; set; }
        public DateTime? InsertDate { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
