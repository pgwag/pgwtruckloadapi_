using Asp.Versioning;
using Lkq.Api.PGWTruckload.Model;
using Lkq.Core.PGWTruckload.Interfaces;
using Lkq.Utilities.PGWTruckload.Paging;
using Lkq.ViewModel.PGWTruckload;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Lkq.Api.PGWTruckload.Controllers
{
    /// <summary>
    /// Inventory Operations
    /// </summary>
    [ApiController]
    [ApiVersion("1")]
    [Route("/v1/{LocNo}/[controller]")]
    [Produces("application/json")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(PgwTruckloadApiResponse), 401)]
    [ProducesResponseType(typeof(PgwTruckloadApiResponse), 403)]
    [ProducesResponseType(typeof(PgwTruckloadApiResponse), 200)] // ok
    public class PartsInventoryController : ControllerBase
    {
        private IPgwTruckloadApiResponse _apiResponse = null;
        private readonly ILogger<PartsInventoryController> _logger;
        private readonly IPartsInventoryEngine _partsinventoryEngine;
        private readonly IHttpContextAccessor _httpContextAccessor;

        /// <summary>
        /// Get the data for PartInventory Info Tab for a PartN
        /// </summary>
        /// <param name="partsinventoryrEngine"></param>
        /// <param name="apiResponse"></param>
        /// <param name="logger"></param>
        public PartsInventoryController(IPartsInventoryEngine partsinventoryrEngine, IPgwTruckloadApiResponse apiResponse, ILogger<PartsInventoryController> logger, IHttpContextAccessor httpContextAccessor)
        {
            this._partsinventoryEngine = partsinventoryrEngine;
            this._apiResponse = apiResponse;
            this._logger = logger;
            this._httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Gets the List of Parts Inventory details based on the parts
        /// </summary>
        /// <param name="partType"></param>
        /// <param name="partName"></param>
        /// <param name="filters"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageNumber"></param>
        /// <param name="sortOrder"></param>
        /// <param name="sortColumn"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("SearchByParts/{partType}/{partName}")]

        [ProducesResponseType(typeof(PartsInventorySummary), 200)] // ok
        public async Task<ActionResult<PartsInventorySummary>> PartsInventorySummary(string partType, string partName, [FromQuery] PartsInventoryViewDetails filters, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "PartNumber")
        {
            try
            {
                var routeValue = _httpContextAccessor.HttpContext.Request.RouteValues["LocNo"];
                string locNo = Convert.ToString(routeValue);
                partName = partName.Replace("$2F", "/");
                var partsinventoryInfo = await _partsinventoryEngine.GetInventorySummaryByParts(locNo, partType, partName, filters, pageSize, pageNumber, sortOrder, sortColumn);

                if (partsinventoryInfo != null && partsinventoryInfo.partsinventoryList.Count > 0)
                    return this.Ok(_apiResponse.CreateAPI200Response(partsinventoryInfo));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response("No Parts Found"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }
        }

        /// <summary>
        /// Gets the List of Parts Ledger Inventory details
        /// </summary>
        /// <param name="partID"></param>
        /// <param name="endDate"></param>
        /// <param name="startDate"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageNumber"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("InventoryLedger/{partID}/{startDate}/{endDate}")]
        [ProducesResponseType(typeof(PartsInventoryLedgerSummary), 200)] // ok
        public async Task<ActionResult<PartsInventoryLedgerSummary>> PartsInventoryLedger(int partID, DateTime startDate, DateTime endDate, int pageSize = 20, int pageNumber = 1)
        {
            try
            {
                var routeValue = _httpContextAccessor.HttpContext.Request.RouteValues["LocNo"];
                string locNo = Convert.ToString(routeValue);
                var partsinventoryInfo = await _partsinventoryEngine.GetInventorySummaryLedger(locNo, partID, startDate, endDate, pageSize, pageNumber);
                if (partsinventoryInfo != null && partsinventoryInfo.partsinventoryLedgerList.Count > 0)
                    return this.Ok(_apiResponse.CreateAPI200Response(partsinventoryInfo));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response("No Parts InventoryLedger Found"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }
        }
    }
}