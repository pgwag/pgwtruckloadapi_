using Lkq.Utilities.PGWTruckload.Paging;
using Lkq.ViewModel.PGWTruckload;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Lkq.Core.PGWTruckload.Interfaces
{
    public interface IPackersEngine
    {
        Task<IEnumerable<PackersSettingViewModel>> GetPackersProductivitySettings(int LocNo);

        Task<PackersProjectionSummary> GetPackersProjectionDateFilters(int locNo,DateTime fromscheduleDate, DateTime toscheduleDate, PackersProjectionViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);

        Task<bool> SaveProductivitySettings(IEnumerable<PackersSettingViewModel> objpacketsettingtupdate, int LocNo);

        Task<bool> UpdatePackersProjection(int LocNo, IEnumerable<PackersProjectionViewModel> updatePackersProjection);
    }
}