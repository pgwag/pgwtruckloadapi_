using Lkq.Utilities.PGWTruckload.Paging;

namespace Lkq.ViewModel.PGWTruckload
{
    public class OrderSummary
    {
        public PagedList<OrderViewModel> orderList { get; set; }
        public PagingMetadata pagingMetaData { get; set; }
    }
    public class OrderHistorySummary
    {

        public PagedList<OrderHistoryViewModel> orderHistList { get; set; }
        public PagingMetadata pagingMetaData { get; set; }
    }
    public class CustomerDetailsSummary
    {
        public PagedList<CustomerDetailsViewModel> customerDetailsList { get; set; }

        public PagingMetadata pagingMetaData { get; set; }
    }

    public class CommentNotesSummary
    {
        public PagedList<CustOrderCmntViewModel> CmntNotesList { get; set; }

        public PagingMetadata pagingMetaData { get; set; }
    }
    public class OrderLinesDetailsSummary
    {
        public PagedList<OrderLinesViewModel> orderList { get; set; }
        public PagingMetadata pagingMetaData { get; set; }
        public decimal? TOTALPRICE { get; set; }

    }
    public class OptimizeSummary
    {
        public PagedList<OptimizeOrderViewModel> optimizeOrderList { get; set; }
        public PagingMetadata pagingMetaData { get; set; }
    }
    public class BreakOrderSummary
    {
        public PagedList<BreakOrdersViewModel> breakOrderList { get; set; }
        public PagingMetadata pagingMetaData { get; set; }
    }

    public class CombineOrderSummary
    {
        public PagedList<CombineOrderViewModel> combineOrderListview { get; set; }
        public PagedList<OrderList> orderList { get; set; }
        public PagingMetadata pagingMetaDataForOrderList { get; set; }

    }

    public class CombineCustomerSummary
    {
        public PagedList<CustomerSummaryItem> customerList { get; set; }
        public PagingMetadata pagingMetaData { get; set; }
        public string ValidationMessage { get { return _validationMessage?.ToUpper(); } set { _validationMessage = value?.ToUpper(); } }
        private string _validationMessage;
    }
    public class TransmitOrderSummary
    {
        public PagedList<TransmitOrderViewModel> transmitOrderModelList { get; set; }
        public PagingMetadata pagingMetaData { get; set; }
    }
    public class ScheduleLTLOrderSummary
    {
        public PagedList<ScheduleLTLOrderViewModel> scheduleLTLDetailsList { get; set; }

        public PagingMetadata pagingMetaData { get; set; }
    }

    public class BuildLoadSummary
    {
        public int TotalPallet { get; set; }
        public int TotalWeight { get; set; }
        public decimal? TotalPackers { get; set; }

        public PagedList<BuildLoadSorting> buildLoadListview { get; set; }
        public PagingMetadata pagingMetaDataForBuildLoad { get; set; }

    }
    public class BuildLoadHistorySummary
    {
        public PagedList<BuildLoadViewModel> buildLoadHistoryListview { get; set; }
        public PagingMetadata pagingMetaDataForBuildLoadHistory { get; set; }

    }
    public class BuildLoadHistoryDetailsSummary
    {
        public PagedList<BuildLoadHistoryViewModel> buildLoadHistoryDetailListview { get; set; }
        public PagingMetadata pagingMetaDataForBuildLoadHistoryDetails { get; set; }

    }

    public class LoadSummary
    {
        public PagedList<LoadViewModel> orderLoadListview { get; set; }
        public PagingMetadata pagingMetaDataFororderLoadListview { get; set; }

    }
    public class ClosedOrderPartsSummary
    {
        public PagedList<ClosedOrderPartsCreditMemo> ClosedOrderPartsCreditMemo { get; set; }
        public PagingMetadata pagingMetaData { get; set; }
    }
}
