using Lkq.Utilities.PGWTruckload.Paging;
using System;

namespace Lkq.ViewModel.PGWTruckload
{
    public class UserAuditSummary
    {
        public PagedList<UserAuditViewModel> auditList { get; set; }
        public PagingMetadata pagingMetaData { get; set; }
    }
    public class UserAuditViewModel
    {
        public int AuditId { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string ActionType { get; set; }
        public string ObjectType { get; set; }
        public DateTime TimeStamp { get; set; }
        public string OldValue { get; set; }
        public string Newvalue { get; set; }
        public string Active { get; set; }
        public string PrimaryKey { get; set; }
        public string MasterPrimaryKey { get; set; }
        public string Values { get; set; }
        public string AffectedColumns { get; set; }
        public string TransactionId { get; set; }
    }
}
