using Asp.Versioning;
using Lkq.Api.PGWTruckload.Model;
using Lkq.Core.PGWTruckload.Interfaces;
using Lkq.ViewModel.PGWTruckload;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Lkq.Api.PGWTruckload.Controllers
{
    /// <summary>
    /// BatchProcessOrder
    /// </summary>
    [ApiController]
    [ApiVersion("1")]
    [Route("/v1/[controller]")]
    [Produces("application/json")]
    [Consumes("application/json")]
    public class OrderIntegrationController : ControllerBase
    {
        private IPgwTruckloadApiResponse _apiResponse = null;
        private readonly ILogger<OrderIntegrationController> _logger;
        private readonly IOrderIntegrationEngine _orderIntegrationEngine;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="orderIntegrationEngine"></param>
        /// <param name="apiResponse"></param>
        /// <param name="logger"></param>
        public OrderIntegrationController(IOrderIntegrationEngine orderIntegrationEngine, IPgwTruckloadApiResponse apiResponse, ILogger<OrderIntegrationController> logger)
        {
            this._orderIntegrationEngine = orderIntegrationEngine;
            this._apiResponse = apiResponse;
            this._logger = logger;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="orderStatus"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("ExportOrderComments/{orderStatus}")]
        [ProducesResponseType(typeof(IEnumerable<OrderCommentsViewModel>), 200)]
        public async Task<ActionResult<IEnumerable<OrderCommentsViewModel>>> ExportOrderComments(string orderStatus = "")
        {

            try
            {
                _logger.LogInformation("Export order comments API Called");
                var orderComments = await _orderIntegrationEngine.GetOrderComments(orderStatus);
                if (orderComments != null && orderComments.Count() > 0)
                {
                    return this.Ok(_apiResponse.CreateAPI200Response(orderComments));
                }
                return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }

        /// <summary>
        /// TruckLoad to SCM - Export a_vehicle_load_line file details
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [HttpGet]
        [Route("ExportOrderLines")]
        [ProducesResponseType(typeof(IEnumerable<OrderPartsExportViewModel>), 200)]
        public async Task<ActionResult<IEnumerable<OrderPartsExportViewModel>>> ExportOrderLines()
        {
            try
            {
                _logger.LogInformation("Truckload to SCM - Export OrderLines API Called");
                var orderParts = await _orderIntegrationEngine.GetOrderLines();
                if (orderParts != null && orderParts.Count() > 0)
                {
                    return this.Ok(_apiResponse.CreateAPI200Response(orderParts));
                }
                return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
    }
}
