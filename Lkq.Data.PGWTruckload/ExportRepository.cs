using Lkq.Data.PGWTruckload.Interfaces;
using Lkq.Models.PGWTruckload;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Lkq.Data.PGWTruckload
{
    public class ExportRepository : IExportRepository
    {
        private readonly IUnitOfWork _unitOfWork;

        public ExportRepository(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<TlCustOrderCmnt>> GetOrderCommentsAsync()
        {

            var orderCmnt = await _unitOfWork.Repository<TlCustOrderCmnt>().FindAllAsync();

            return orderCmnt;
        }

        public async Task<IEnumerable<TlCustOrder>> GetTransmittedOrderAsync()
        {
            return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(x => x.OrderStatusCd == "TRANSMITTED");

        }
        public async Task<IEnumerable<TlCustOrderPart>> GetOrderPartAsync()
        {
            return await _unitOfWork.Repository<TlCustOrderPart>().FindAllAsync();

        }
        public async Task<IEnumerable<TlSundryPart>> GetSundryPartAsync()
        {
            return await _unitOfWork.Repository<TlSundryPart>().FindAllAsync();

        }
        public async Task<IEnumerable<TlVendorPart>> GetVendorPartAsync()
        {
            return await _unitOfWork.Repository<TlVendorPart>().FindAllAsync();
        }
        public async Task<IEnumerable<TlGlassPart>> GetGlassPartAsync()
        {
            return await _unitOfWork.Repository<TlGlassPart>().FindAllAsync();

        }

        public async Task<IEnumerable<TlCustOrderPart>> GetOrderLinesAsync()
        {
            var transmittedOrder = await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(x => x.OrderStatusCd == "TRANSMITTED" && (x.OldCustNo.StartsWith("BRCH") || x.OldCustNo.StartsWith("PPGC")));
            var orderPart = await _unitOfWork.Repository<TlCustOrderPart>().FindAllAsync();
            var result = transmittedOrder.Join(orderPart, o => o.OrderNo, op => op.OrderNo, (r, ro) => new { ro }).Select(x => x.ro).ToList();
            return result;
        }
        public async Task<IEnumerable<TlCustOrder>> GetVehicleLoadAsync()
        {
            return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(x => x.OrderStatusCd == "TRANSMITTED" && (x.OldCustNo.StartsWith("BRCH") || x.OldCustNo.StartsWith("PPGC")));

        }
    }
}
