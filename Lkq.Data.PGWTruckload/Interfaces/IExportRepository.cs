using Lkq.Models.PGWTruckload;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Lkq.Data.PGWTruckload.Interfaces
{
    public interface IExportRepository
    {
        Task<IEnumerable<TlCustOrderCmnt>> GetOrderCommentsAsync();
        Task<IEnumerable<TlCustOrder>> GetTransmittedOrderAsync();
        Task<IEnumerable<TlCustOrderPart>> GetOrderPartAsync();
        Task<IEnumerable<TlSundryPart>> GetSundryPartAsync();
        Task<IEnumerable<TlVendorPart>> GetVendorPartAsync();
        Task<IEnumerable<TlGlassPart>> GetGlassPartAsync();
        Task<IEnumerable<TlCustOrderPart>> GetOrderLinesAsync();
        Task<IEnumerable<TlCustOrder>> GetVehicleLoadAsync();
    }
}
