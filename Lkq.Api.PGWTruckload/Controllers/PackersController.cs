using Lkq.Api.PGWTruckload.Model;
using Lkq.Core.PGWTruckload.Enum;
using Lkq.Core.PGWTruckload.Interfaces;
using Lkq.Utilities.PGWTruckload.Paging;
using Lkq.ViewModel.PGWTruckload;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Asp.Versioning;
using Microsoft.AspNetCore.Http;

namespace Lkq.Api.PGWTruckload.Controllers
{
    [ApiController]
    [ApiVersion("1")]
    [Route("/v1/{LocNo}/[controller]")]
    [Produces("application/json")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(PgwTruckloadApiResponse), 401)]
    [ProducesResponseType(typeof(PgwTruckloadApiResponse), 403)]
    [ProducesResponseType(typeof(PgwTruckloadApiResponse), 200)] // ok
    public class PackersController : ControllerBase
    {
        private IPgwTruckloadApiResponse _apiResponse = null;
        private readonly ILogger<PackersController> _logger;
        private readonly IPackersEngine _packersEngine;
        private readonly IHttpContextAccessor _httpContextAccessor;

        /// <summary>
        /// Get the data for Packers Settings
        /// </summary>
        /// <param name="packersEngine"></param>
        /// <param name="apiResponse"></param>
        /// <param name="logger"></param>
        public PackersController(IPackersEngine packersEngine, IPgwTruckloadApiResponse apiResponse, ILogger<PackersController> logger, IHttpContextAccessor httpContextAccessor)
        {
            this._packersEngine = packersEngine;
            this._apiResponse = apiResponse;
            this._logger = logger;
            this._httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        [Route("PackersTest")]
        public async Task<IActionResult> PackersTest()
        {
            var routeValue = _httpContextAccessor.HttpContext.Request.RouteValues["LocNo"];
            return this.Ok(_apiResponse.CreateAPI200Response(routeValue));
        }

        /// <summary>
        /// Get all Packers Settings
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetProductivitySettings")]
        [ClaimAuthorise(ResourceName.ProductivitySettings, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<PackersSettingViewModel>> PackersSettings()
        {
            try
            {
                _logger.LogInformation("GetProductivitySettings API Called");
                var routeValue = _httpContextAccessor.HttpContext.Request.RouteValues["LocNo"];
                int locNo = Convert.ToInt32(routeValue);
                var packersSettings = await _packersEngine.GetPackersProductivitySettings(locNo);
                if (packersSettings != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(packersSettings));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }
        }

        /// <summary>
        /// Get Packers Projections based on schedule Dates
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetPrackersProjectionbyDateSearch/{fromscheduleDate}/{toscheduleDate}")]
        [ClaimAuthorise(ResourceName.Packers, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<PackersProjectionSummary>> PackersProjection(DateTime fromscheduleDate, DateTime toscheduleDate, [FromQuery] PackersProjectionViewModel filters, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "ProjectionDate")
        {
            try
            {
                _logger.LogInformation("GetPrackersProjectionDateSearch API Called");
                var routeValue = _httpContextAccessor.HttpContext.Request.RouteValues["LocNo"];
                int locNo = Convert.ToInt32(routeValue);
                var packersSettings = await _packersEngine.GetPackersProjectionDateFilters(locNo, fromscheduleDate, toscheduleDate, filters, pageSize, pageNumber, sortOrder, sortColumn);
                if (packersSettings != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(packersSettings));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }
        }

        /// <summary>
        /// 
        /// </summary>       
        /// <param name="packersProductivityInfo"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveProductivitySettings")]
        [ClaimAuthorise(ResourceName.ProductivitySettings, ResourceAtrribute.Null, ResourceType.Edit)]
        public async Task<ActionResult<PackersSettingViewModel>> SavePackersProductivitySetting( [FromBody] IEnumerable<PackersSettingViewModel> packersProductivityInfo)
        {
            try
            {
                _logger.LogInformation("SaveProductivitySettings API Called");
                var routeValue = _httpContextAccessor.HttpContext.Request.RouteValues["LocNo"];
                int locNo = Convert.ToInt32(routeValue);
                var result = await _packersEngine.SaveProductivitySettings(packersProductivityInfo, locNo);
                if (result == true)
                    return this.Ok(_apiResponse.CreateAPI200Response(result));
                else
                    return this.BadRequest(_apiResponse.CreateAPI400Response(result));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="packersprojectionInfo"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("PackersProjection")]
        [ClaimAuthorise(ResourceName.Packers, ResourceAtrribute.Null, ResourceType.Edit)]
        public async Task<ActionResult<PackersProjectionViewModel>> UpdatePackersProjection( [FromBody] IEnumerable<PackersProjectionViewModel> packersprojectionInfo)
        {
            try
            {
                _logger.LogInformation("UpdatePackersProjection API Called");
                var routeValue = _httpContextAccessor.HttpContext.Request.RouteValues["LocNo"];
                int locNo = Convert.ToInt32(routeValue);
                var result = await _packersEngine.UpdatePackersProjection(locNo, packersprojectionInfo);
                if (result == true)
                    return this.Ok(_apiResponse.CreateAPI200Response(result));
                else
                    return this.BadRequest(_apiResponse.CreateAPI400Response(result));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }
        }
    }
}