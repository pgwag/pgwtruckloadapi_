using Lkq.ViewModel.PGWTruckload;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Lkq.Core.PGWTruckload.Interfaces
{
    public interface IOrderIntegrationEngine
    {
        Task<IEnumerable<OrderCommentsViewModel>> GetOrderComments(string orderStatus);
        Task<IEnumerable<OrderPartsExportViewModel>> GetOrderLines();
    }
}
