using System;

namespace Lkq.Models.PGWTruckload
{
    /// <summary>
    /// 
    /// </summary>
    public partial class TlAuditLogs
    {
        public int AuditId { get; set; }
        public string UserId { get; set; }
        public string ActionType { get; set; }
        public string ObjectType { get; set; }
        public DateTime TimeStamp { get; set; }
        public string OldValue { get; set; }
        public string Newvalue { get; set; }
        public string Active { get; set; }
        public string PrimaryKey { get; set; }
        public string AffectedColumns { get; set; }
        public string MasterPrimaryKey { get; set; }

        public string TransactionId { get; set; }
    }
}
