using Lkq.ViewModel.PGWTruckload;
using Lkq.ViewModel.PGWTruckload.Export;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Lkq.Core.PGWTruckload.Interfaces
{
    public interface IExportEngine
    {
        Task<bool> ExportTransmittedOrders();
        public Task<bool> ExportLoadLine();
        Task<IEnumerable<OrderPartsExportViewModel>> GetOrderLines();
        public Task<StringBuilder> ConvertLoadLineAsStream<T>(IEnumerable<T> data);
        Task<IEnumerable<VehicleLoadViewModel>> GetVehicleLoad();
        public Task<StringBuilder> ConvertVehicleLoadasStream<T>(IEnumerable<T> data);
    }
}
