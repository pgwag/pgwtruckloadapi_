using Lkq.Core.PGWTruckload.Enum;
using Lkq.Models.PGWTruckload;
using Lkq.Utilities.PGWTruckload.Paging;
using Lkq.ViewModel.PGWTruckload;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Lkq.Core.PGWTruckload.Interfaces
{
    public interface IOrderEngine
    {
        public Task<OrderSummary> SearchByOrderNo(int locNo, string orderNo, OrderFilterViewModel filters, Status status, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        public Task<OrderSummary> GetOrdersListAsync(int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        public Task<OrderSummary> SearchByCustNo(int locNo, int? custNo, OrderFilterViewModel filters, Status status, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        public Task<OrderSummary> SearchByKeyword(int locNo, string keyword, OrderFilterViewModel filters, Status status, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        Task<OrderSummary> GetOrdersByStatus(int locNo,Status status, OrderFilterViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        public Task<OrderSummary> SearchByPartNo(int locNo, string partNo, OrderFilterViewModel filters, Status status, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        public Task<OrderDetailsViewModel> GetOrderInfoByOrderNo(string orderNo, string orderType);
        public Task<AltHeaderViewModel> GetAltHeaderInfo(string orderNo, string orderType);
        public Task<LogisticsViewModel> GetLogisticsInfo(string orderNo, string orderType);
        public Task<List<string>> GetOrderInfo(string orderNo, string orderType);
        public Task<OrderExportProfileViewModel> GetCustOrderExportProfile(string orderNo, string orderType);
        public Task<OrderLinesDetailsSummary> GetOrderLinesInfo(string orderno, string orderType, OrderLinesFilterViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        public Task<AIMBOCSViewModel> GetAIMBOCSInfo(string orderNo, string orderType);
        public Task<CommentNotesSummary> GetCustOrderCommentsByOrderNo(string orderNo, string orderType, commentsNotesFiltersViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        public Task<CommentNotesSummary> GetCustOrderLineCommentsByOrderNo(string orderNo, int lineNo, string orderType, commentsNotesFiltersViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        public Task<OrderHeaderInfoViewModel> GetOrderHeaderInfoByOrderNo(string orderNo, string orderType);
        public Task<OrderHistorySummary> GetClosedOrdersByOrderNo(string orderNo, Status status, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        public Task<OrderHistorySummary> GetClosedOrdersByCustNo(long custNo, Status status, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        public Task<OrderHistorySummary> GetClosedOrdersByKeyword(string keyword, Status status, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        public Task<List<string>> GetPartNosForClosedOrder(string partNo, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        public Task<OrderHistorySummary> GetClosedOrdersByPartNo(string partNo, Status status, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        public Task<OrderHistorySummary> GetClosedOrdersByInvoiceDate(string startInvoiceDate, string endInvoiceDate, Status status, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        public Task<OrderHistorySummary> GetClosedOrdersByInvoiceNo(long invoiceNo, Status status, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        public Task<OrderHistorySummary> GetClosedOrdersByOrderStatus(string orderStatus, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        public Task<OrderHistorySummary> SearchClosedOrders(int locNo, SearchViewModel searchViewModel, OrderHistoryFilterViewModel filters, Status status, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn, bool isReInvoice);
        public Task<OrderDetailsAltViewModel> SaveOrderDetails(OrderAltHeaderViewModel orderDetails);
        public Task<IEnumerable<StatusViewModel>> GetStatusList();
        public Task<IEnumerable<PriceTypeViewModel>> GetPriceType();
        public Task<IEnumerable<RoutingViewModel>> GetRoutingList();
        public Task<IEnumerable<AddOnViewModel>> GetAddOnList();
        public Task<CustOrderProfileViewModel> GetCustOrderProfile(string orderNo, string orderType);
        public Task<IEnumerable<PartMasterResultSetViewModel>> GetPartsInfoFromPartMaster(string partNo, int locNo);
        public Task<(bool insertOrderLine, bool duplicateOrderLine, string connditionCheck, bool conditionCheckValue, string errorMsg)> SaveOrderLine(CreateOrderLineViewModel orderLine);
        public Task<(bool ret, bool statusUpdateEror, bool aimBocsRunning, string errorMsg)> UpdateOrderDetail(OrderDetailViewModel orderDetails);
        public Task<(bool ret, bool noInvtOrderQty, bool aimbocsRunning, string errorMsg)> UpdateOrderLine(OrderLineViewModel orderLines);
        public Task<(bool ret, bool aimbocsRunning)> DeleteOrderLine(OrderLineViewModel orderLines, int locNo);
        public Task<bool> UpdateExportProfile(OrderDetailViewModel orderExportProfile);
        public Task<long?> GenerateNewInvoiceNumber();
        public Task<bool> UpdateCustomerProfile(OrderDetailViewModel orderExportProfile);
        public Task<OptimizeSummary> GetOptimizeOrder(int locNo, string orderNo, int custno, string custkeyword, OptimizeOrderFilterViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        public Task<(bool updateOptimizeOrder, bool emptyDateFields, string strError)> UpdateOptimizeOrder(List<OptimizedOrderScheduleDataViewModel> optimizeOrder);
        public Task<CombineOrderSummary> GetOrderListByOrderNo(int locNo,SearchByCustnmOrKeyword search, string searchValue, OrderListFiltersViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        public Task<List<string>> GetCustOrderCommentTypeList();
        public Task<(bool saveCustOrderCmnt, bool duplicateCustOrderCmnt, bool aimbocsRunning)> SaveCustOrderCmnt(CustOrderCmntViewModel custOrderCmnt);
        public Task<(bool updateCmnt, bool duplicateCmnt, bool aimbocsRunning, string errorMsg)> UpdateCustOrderCmnt(CustOrderCmntViewModel editCustOrderCmnt);
        public Task<(bool ret, bool aimbocsRunning, string errorMsg)> DeleteCustOrderCmnt(CustOrderCmntViewModel deleteCustOrderCmnt);
        public Task<string> SaveCombineOrder(string masterOrderNo, int total, int weight, List<OrderList> orderList);
        public Task<BreakOrderSummary> BreakOrderSearch(int locNo, SearchBreakOrdersViewModel breakOrdersViewModel, BreakOrderFiltersViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        public Task<AIMBOCSViewModel> GetAIMBOCSInfoBreakOrders(string orderNo);
        public Task<(bool ret, string res)> UpdateBreakOrderCriteria(AIMBOCSViewModel orderLines);
        public Task<CombineCustomerSummary> GetShiptoCustomerSummary(SearchByCustnmOrKeyword search, string searchValue, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn, CustomerSummaryItem filters);
        public Task<IEnumerable<BreakOrderSequenceViewModel>> GetBreakOrderSequence();
        Task<bool> ExportTransmitOrders(string orderNo, bool isAddOn);
        Task<bool> GetScheduleCSV(string orderNo);
        Task<bool> GetOptimizationCSV(string orderNo);
        public Task<TransmitOrderSummary> GetTransmitOrder(int locNo, string key, int loadNo, string status, string scheduleDt, TransmitOrderFilterViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        public Task<(bool updateTransmitOrder, bool emptyInputFields, string scheduledOrders, string addOnOrders, string strError)> UpdateTransmitOrder(List<TransmitOrderScheduleDataViewModel> transmitOrder);
        Task<bool> SendOrderDetailsToAimbocs(string orderNo);
        Task<(string message, string file)> SendStockOutReport(string orderNo,bool ondemand = false);
        public Task<bool> SaveBreakOrderSeqDetails(List<BreakOrderRearrangedSeqViewModel> breakOrderSeq);
        public Task<ScheduleLTLOrderSummary> GetScheduleLTLOrders(ScheduleLTLFilterViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        public Task<bool> UpdateScheduleLTLDt(List<ScheduleLTLUpdateSchDtViewModel> scheduleLTLOrderViewModel);
        Task<BuildLoadSummary> GetOrderListForBuldLoad(string orderNo, BuildLoadSorting filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        Task<List<BreakOrderSeqPreviewViewModel>> GetBreakOrderPreview(string orderNo, int loadMaxPallet, int loadMaxWeight);
        public Task<string> GenerateReInvoice(string orderNo);

        Task<(string Message, int LoadNo)> SaveBuildLoadDetails(List<BuildLoadSorting> orderList, int loadNo, int locNo);
        Task<BuildLoadHistorySummary> GetBuldLoadHistoryDetails(int locNo, string orderNo, int? loadNo, string fromDt, string toDt, BuildLoadViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        Task<BuildLoadHistoryDetailsSummary> GetBuldLoadHistoryDetailsList(int loadNo, BuildLoadHistoryViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        Task<List<string>> GetBuilLoadModes();
        public Task<(bool result, string lstOrderNosCreated)> UpdateBreakOrders(List<BreakOrderEditViewModel> breakOrders, int loadMaxPallet, int loadMaxWeight);
        Task<LoadSummary> GetLoadByOrderNo(string orderNo, int pageSize, int pageNumber);
        Task<bool> DeleteOpenOrder(string orderNo);
        Task<bool> SendOrdersforPricing(string orderNo);
        Task<string> SendSORforBatch(string orderNo, string source);
        public Task<OrderDetailsAltViewModel> SaveCreditMemo(OrderAltHeaderViewModel orderDetails);
        Task<bool> InsertPartforCreditMemo(CreateOrderLineViewModel orderLine);
        Task<(bool result,string strError)> UpdateCreditMemo(OrderDetailViewModel orderDetails);
        Task<bool> UpdateCreditMemoPart(OrderLineViewModel orderLines);
        Task<IEnumerable<CreditMemoReasonViewModel>> GetCreditMemoReasons();
        Task<IEnumerable<PartMasterResultSetViewModel>> GetCreditMemoParts(string creditMemoCd, string partNo);
        Task<(List<BuildLoadViewModel> orders, string errorMsg)> GetOrdersByLoadNO(int loadNo);
        Task<string> ValidateOrders(List<string> lstOrderNo, int locNo);
        Task<(BuildLoadSummary buildLoad, string errorMsg)> BuilLoadPreview(int locNo, List<BuildLoadPrevInputViewModel> orders, int loadNo, BuildLoadSorting filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        Task<PartQtyViewModel> GetPartQtyInfo(string partNo, int locNo);
        Task<ClosedOrderPartsSummary> GetClosedOrderPartCreditMemo(int locNo, long custNo, int orderNo, string partNo, ClosedOrderPartsCreditMemo filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);

        Task<bool> ComparePartsPallets(string orderNo);
        Task<OrderSummary> SearchByCustPo(int locNo, string keyword, OrderFilterViewModel filters, Status status, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);

        public Task<(bool, string)> RestoreDeletedOrder(string orderNo, string invtUpdateInd, int locNo);
        Task<List<VwOemParts>> GetOemParts(string partNo);
        Task<IEnumerable<PartMasterResultSetViewModel>> GetHeavyTruckParts(string partNo);
    }
}
