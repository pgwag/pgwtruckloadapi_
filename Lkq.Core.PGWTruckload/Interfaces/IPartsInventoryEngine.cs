using Lkq.Utilities.PGWTruckload.Paging;
using Lkq.ViewModel.PGWTruckload;
using System;
using System.Threading.Tasks;

namespace Lkq.Core.PGWTruckload.Interfaces
{
    public interface IPartsInventoryEngine
    {
        Task<PartsInventorySummary> GetInventorySummaryByParts(string partType,string partNameKeyword, PartsInventoryViewDetails filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);

        Task<PartsInventoryLedgerSummary> GetInventorySummaryLedger(int partID, DateTime startDate, DateTime endDate, int pageSize, int pageNumber);
    }
}