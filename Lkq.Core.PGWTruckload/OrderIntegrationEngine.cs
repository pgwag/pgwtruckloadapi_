using AutoMapper;
using Lkq.Core.PGWTruckload.Interfaces;
using Lkq.Data.PGWTruckload.Interfaces;
using Lkq.ViewModel.PGWTruckload;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Lkq.Core.PGWTruckload
{
    public class OrderIntegrationEngine : IOrderIntegrationEngine
    {
        private readonly IOrderIntegrationRepository _orderIntegrationRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<OrderIntegrationEngine> _logger;
        /// <summary>
        /// CTOR
        /// </summary>
        /// <param name="mapper"></param>
        /// <param name="customerRepository"></param>
        /// <param name="logger"></param>       
        public OrderIntegrationEngine(IMapper mapper, IOrderIntegrationRepository orderIntegrationRepository, ILogger<OrderIntegrationEngine> logger)
        {
            this._orderIntegrationRepository = orderIntegrationRepository;
            this._mapper = mapper;
            this._logger = logger;
        }
        public async Task<IEnumerable<OrderCommentsViewModel>> GetOrderComments(string orderStatus)
        {
            var tlOrderCmnt = await _orderIntegrationRepository.GetOrderCommentsAsync(orderStatus);
            var result = _mapper.Map<IEnumerable<OrderCommentsViewModel>>(tlOrderCmnt);
            return result;
        }

        public async Task<IEnumerable<OrderPartsExportViewModel>> GetOrderLines()
        {
            var tlOrderParts = await _orderIntegrationRepository.GetOrderLinesAsync();
            var result = _mapper.Map<IEnumerable<OrderPartsExportViewModel>>(tlOrderParts);
            return result;

        }
    }
}
