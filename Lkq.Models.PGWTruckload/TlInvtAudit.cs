using System;

namespace Lkq.Models.PGWTruckload
{
    public partial class TlInvtAudit
    {
        public decimal? InvtAuditId { get; set; }
        public int? PartUid { get; set; }
        public string ArgPartNo { get; set; }
        public DateTime? TransactionDt { get; set; }
        public string TransactionCode { get; set; }
        public int? Quantity { get; set; }
        public int? PrevOnhandQty { get; set; }
        public int? UpdatedOnhandQty { get; set; }
        public string PoNo { get; set; }
        public string TicketNo { get; set; }
        public string OrderNo { get; set; }
        public string AdjReason { get; set; }
        public string InsertUid { get; set; }
        public DateTime? InsertDt { get; set; }
        public int? LocNo { get; set; }
    }
}