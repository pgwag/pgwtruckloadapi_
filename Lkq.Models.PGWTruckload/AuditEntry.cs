using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Lkq.Models.PGWTruckload
{
    /// <summary>
    /// 
    /// </summary>
    public class AuditEntry
    {
        public string UserId { get; set; }
        public string TableName { get; set; }
        public Dictionary<string, object> KeyValues { get; } = new Dictionary<string, object>();
        public Dictionary<string, object> OldValues { get; } = new Dictionary<string, object>();
        public Dictionary<string, object> NewValues { get; } = new Dictionary<string, object>();
        public AuditType AuditType { get; set; }
        public Dictionary<string, object> ChangedColumns { get; } = new Dictionary<string, object>();
        public Dictionary<string, object> MasterPrimaryKey { get; } = new Dictionary<string, object>();
        public string TransactionId { get; set; }
        public TlAuditLogs ToAudit()
        {
            var audit = new TlAuditLogs();
            audit.UserId = UserId;
            audit.ActionType = AuditType.ToString();
            audit.ObjectType = TableName;
            audit.TimeStamp = Convert.ToDateTime(DateTime.UtcNow.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));
            audit.PrimaryKey = JsonConvert.SerializeObject(KeyValues);
            audit.MasterPrimaryKey = JsonConvert.SerializeObject(MasterPrimaryKey);
            audit.OldValue = OldValues.Count == 0 ? null : JsonConvert.SerializeObject(OldValues);
            audit.Newvalue = NewValues.Count == 0 ? null : JsonConvert.SerializeObject(NewValues);
            audit.Active = "1";
            audit.TransactionId = TransactionId;
            audit.AffectedColumns = ChangedColumns.Count == 0 ? null : JsonConvert.SerializeObject(ChangedColumns);
            return audit;
        }
    }

    public enum AuditType
    {
        Create = 1,
        Update = 2,
        Delete = 3
    }
}
