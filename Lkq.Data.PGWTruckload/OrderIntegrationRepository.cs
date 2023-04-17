using Lkq.Data.PGWTruckload.Interfaces;
using Lkq.Models.PGWTruckload;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Lkq.Data.PGWTruckload
{
    public class OrderIntegrationRepository : IOrderIntegrationRepository
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderIntegrationRepository(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<TlCustOrderCmnt>> GetOrderCommentsAsync(string orderStatus)
        {
            var transmittedOrder = await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(x => x.OrderStatusCd == orderStatus);
            var orderCmnt = await _unitOfWork.Repository<TlCustOrderCmnt>().FindAllAsync();
            var result = transmittedOrder.Join(orderCmnt, o => o.OrderNo, to => to.OrderNo, (r, ro) => new { ro }).Select(x => x.ro).ToList();
            return result;
        }

        public async Task<IEnumerable<TlCustOrderPart>> GetOrderLinesAsync()
        {
            var transmittedOrder = await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(x => x.OrderStatusCd == "TRANSMITTED" && (x.OldCustNo.StartsWith("BRCH") || x.OldCustNo.StartsWith("PPGC")));
            var orderPart = await _unitOfWork.Repository<TlCustOrderPart>().FindAllAsync();
            var result = transmittedOrder.Join(orderPart, o => o.OrderNo, op => op.OrderNo, (r, ro) => new { ro }).Select(x => x.ro).ToList();
            return result;
        }
    }
}
