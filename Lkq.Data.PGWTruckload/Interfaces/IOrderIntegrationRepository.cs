using Lkq.Models.PGWTruckload;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Lkq.Data.PGWTruckload.Interfaces
{
    public interface IOrderIntegrationRepository
    {
        Task<IEnumerable<TlCustOrderCmnt>> GetOrderCommentsAsync(string orderStatus);
        Task<IEnumerable<TlCustOrderPart>> GetOrderLinesAsync();

    }
}
