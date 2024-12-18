
using Asp.Versioning;
using Lkq.Api.PGWTruckload.Model;
using Lkq.Core.PGWTruckload.Common;
using Lkq.Core.PGWTruckload.Enum;
using Lkq.Core.PGWTruckload.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Lkq.Api.PGWTruckload.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [ApiController]
    [ApiVersion("1")]
    // [Route("/v1/[controller]")]
    [Route("/v1/{LocNo}/[controller]")]
    [Produces("application/json")]

    [ProducesResponseType(typeof(PgwTruckloadApiResponse), 401)]
    [ProducesResponseType(typeof(PgwTruckloadApiResponse), 403)]
    [ProducesResponseType(typeof(PgwTruckloadApiResponse), 200)] // ok
    public class CSRController : ControllerBase
    {
        private IPgwTruckloadApiResponse _apiResponse = null;
        private readonly ICSREngine _csrEngine;
        private readonly ILogger<CustomerController> _logger;
        private readonly IUserEngine _userEngine;
        private readonly IHttpContextAccessor _httpContextAccessor;
        /// <summary>
        /// 
        /// </summary>
        public CSRController(IPgwTruckloadApiResponse apiResponse, ICSREngine csrEngine, ILogger<CustomerController> logger, IUserEngine userEngine, IHttpContextAccessor httpContextAccessor)
        {
            this._apiResponse = apiResponse;
            this._csrEngine = csrEngine;
            this._logger = logger;
            this._userEngine = userEngine;
            this._httpContextAccessor = httpContextAccessor;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [Route("CreateCSROrder")]
        [HttpPost]
        [ClaimAuthorise(ResourceName.CSR, ResourceAtrribute.Null, ResourceType.Edit)]
        public async Task<ActionResult> CreateCSROrder(IFormFile file)
        {
            try
            {
                var tokenString = Request.Headers["Authorization"].Count > 0 ? Request.Headers["Authorization"][0] : null;
                if (string.IsNullOrWhiteSpace(tokenString))
                    return this.NotFound(_apiResponse.CreateAPI404Response(Constants.MESSAGE_USERTOKENNOTFOUND));

                var permissionList = await _userEngine.GetUserDetails();
                if (permissionList != null)
                {
                    if (file != null)
                    {
                        var routeValue = _httpContextAccessor.HttpContext.Request.RouteValues["LocNo"];
                        int locNo = Convert.ToInt32(routeValue);
                        var result = await _csrEngine.CreateOrder(file, permissionList?.Email, locNo);
                        int orderNo;
                        bool isReturnorderId = int.TryParse(result, out orderNo);
                        if (isReturnorderId)
                            return this.Ok(_apiResponse.CreateAPI200Response(orderNo));
                        else
                            return this.Ok(_apiResponse.CreateAPI202Response(result));
                    }
                    else
                    {
                        return this.Ok(_apiResponse.CreateAPI202Response("File should not be empty"));
                    }
                }
                return this.NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [Route("BuildLoadUpload")]
        [HttpPost]
        [ClaimAuthorise(ResourceName.BuildLoad, ResourceAtrribute.Null, ResourceType.Edit)]
        public async Task<ActionResult> BuildLoadUpload(IFormFile file)
        {
            try
            {
                var tokenString = Request.Headers["Authorization"].Count > 0 ? Request.Headers["Authorization"][0] : null;
                if (string.IsNullOrWhiteSpace(tokenString))
                    return this.NotFound(_apiResponse.CreateAPI404Response(Constants.MESSAGE_USERTOKENNOTFOUND));

                var permissionList = await _userEngine.GetUserDetails();
                if (permissionList != null)
                {
                    if (file != null)
                    {
                        var routeValue = _httpContextAccessor.HttpContext.Request.RouteValues["LocNo"];
                        int locNo = Convert.ToInt32(routeValue);
                        var resultValue = await _csrEngine.CreateBuildLoadData(file, locNo);
                        if (resultValue.result)
                            return this.Ok(_apiResponse.CreateAPI200Response(resultValue.resultMsg));
                        else
                            return this.Ok(_apiResponse.CreateAPI202Response(resultValue.resultMsg));
                    }
                    else
                    {
                        return this.Ok(_apiResponse.CreateAPI202Response("File should not be empty"));
                    }
                }
                return this.NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }

        }

    }
}
