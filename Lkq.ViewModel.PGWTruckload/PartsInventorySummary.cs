using Lkq.Utilities.PGWTruckload.Paging;

namespace Lkq.ViewModel.PGWTruckload
{
    public class PartsInventorySummary
    {
        public PagedList<PartsInventoryViewDetails> partsinventoryList { get; set; }
        public PagingMetadata pagingMetaData { get; set; }
    }

    public class PartsInventoryLedgerSummary
    {
        public PagedList<PartsInventoryLedgerViewDetails> partsinventoryLedgerList { get; set; }
        public PagingMetadata pagingMetaData { get; set; }
    }
}