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

namespace Lkq.Api.PGWTruckload.Controllers
{
    [ApiController]
    [ApiVersion("1")]
    [Route("/v1/[controller]")]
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

        /// <summary>
        /// Get the data for Packers Settings
        /// </summary>
        /// <param name="packersEngine"></param>
        /// <param name="apiResponse"></param>
        /// <param name="logger"></param>
        public PackersController(IPackersEngine packersEngine, IPgwTruckloadApiResponse apiResponse, ILogger<PackersController> logger)
        {
            this._packersEngine = packersEngine;
            this._apiResponse = apiResponse;
            this._logger = logger;
        }

        /// <summary>
        /// Get all Packers Settings
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetProductivitySettings/{LocNo}")]
        [ClaimAuthorise(ResourceName.ProductivitySettings, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<PackersSettingViewModel>> PackersSettings(int LocNo)
        {
            try
            {
                _logger.LogInformation("GetProductivitySettings API Called");
                var packersSettings = await _packersEngine.GetPackersProductivitySettings(LocNo);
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
        [Route("GetPrackersProjectionbyDateSearch/{LocNo}/{fromscheduleDate}/{toscheduleDate}")]
        [ClaimAuthorise(ResourceName.Packers, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<PackersProjectionSummary>> PackersProjection(int LocNo, DateTime fromscheduleDate, DateTime toscheduleDate, [FromQuery] PackersProjectionViewModel filters, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "ProjectionDate")
        {
            try
            {
                _logger.LogInformation("GetPrackersProjectionDateSearch API Called");
                var packersSettings = await _packersEngine.GetPackersProjectionDateFilters(LocNo, fromscheduleDate, toscheduleDate, filters, pageSize, pageNumber, sortOrder, sortColumn);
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
        /// <param name="LocNo"></param>
        /// <param name="packersProductivityInfo"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveProductivitySettings/{LocNo}")]
        [ClaimAuthorise(ResourceName.ProductivitySettings, ResourceAtrribute.Null, ResourceType.Edit)]
        public async Task<ActionResult<PackersSettingViewModel>> SavePackersProductivitySetting(int LocNo, [FromBody] IEnumerable<PackersSettingViewModel> packersProductivityInfo)
        {
            try
            {
                _logger.LogInformation("SaveProductivitySettings API Called");
                var result = await _packersEngine.SaveProductivitySettings(packersProductivityInfo, LocNo);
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
        /// <param name="LocNo"></param>
        /// <param name="packersprojectionInfo"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("PackersProjection/{LocNo}")]
        [ClaimAuthorise(ResourceName.Packers, ResourceAtrribute.Null, ResourceType.Edit)]
        public async Task<ActionResult<PackersProjectionViewModel>> UpdatePackersProjection(int LocNo, [FromBody] IEnumerable<PackersProjectionViewModel> packersprojectionInfo)
        {
            try
            {
                _logger.LogInformation("UpdatePackersProjection API Called");
                
                var result = await _packersEngine.UpdatePackersProjection(LocNo, packersprojectionInfo);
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