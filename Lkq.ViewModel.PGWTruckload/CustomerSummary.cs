using Lkq.Utilities.PGWTruckload.Paging;


namespace Lkq.ViewModel.PGWTruckload
{
    public class CustomerSummary
    {
        public PagedList<CustomerSummaryItem> customerList { get; set; }
        public PagingMetadata pagingMetaData { get; set; }
    }

    public class RedirectSummary
    {
        public PagedList<RedirectListViewModel> redirectList { get; set; }

        public PagingMetadata pagingMetaData { get; set; }
    }

    public class CustomerAversionSummary
    {

        public PagedList<CustAversionViewModel> custAversionList { get; set; }

        public PagingMetadata pagingMetaData { get; set; }
    }

}
