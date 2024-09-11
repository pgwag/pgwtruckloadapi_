using Lkq.Api.PGWTruckload.Model;
using Lkq.Core.PGWTruckload.Common;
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
    /// <summary>
    /// Manage the user activities 
    /// </summary>
    [ApiController]
    [ApiVersion("1")]
    [Route("/v1/{LocNo}/[controller]")]
    [Produces("application/json")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(PgwTruckloadApiResponse), 401)]
    [ProducesResponseType(typeof(PgwTruckloadApiResponse), 403)]
    [ProducesResponseType(typeof(PgwTruckloadApiResponse), 200)] // ok
    public class UserController : ControllerBase
    {
        private IPgwTruckloadApiResponse _apiResponse = null;
        private readonly ILogger<UserController> _logger;
        private readonly IUserEngine _userEngine;

        /// <summary>
        /// Get the data for User Mangement Tab  
        /// </summary>
        /// <param name="userEngine"></param>
        /// <param name="apiResponse"></param>
        /// <param name="logger"></param>
        public UserController(IUserEngine userEngine, IPgwTruckloadApiResponse apiResponse, ILogger<UserController> logger)
        {
            this._userEngine = userEngine;
            this._apiResponse = apiResponse;
            this._logger = logger;
        }

        /// <summary>
        /// Get the List of Users
        /// </summary>
        /// <param name="searchUser"></param>
        /// <param name="sortOrder"></param>
        /// <param name="sortColumn"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(UserDetailSummary), 200)]
        public async Task<ActionResult<UserDetailSummary>> Users([FromQuery] UserFilterViewModel filters, int pageSize = 20, int pageNumber = 1, string searchUser = "", SortingOrderEnum sortOrder = SortingOrderEnum.Desc, string sortColumn = "UserId")
        {
            try
            {
                _logger.LogInformation("UserInformation API Called");
                var users = await _userEngine.GetUserList(searchUser, filters, pageSize, pageNumber, sortOrder, sortColumn);
                if (users != null)
                {
                    return this.Ok(_apiResponse.CreateAPI200Response(users));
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
        /// Save the User info in User table
        /// </summary>
        /// <param name="userView"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddUser([FromBody] UserDetailsViewModel userView)
        {
            try
            {
                _logger.LogInformation("CustomerPsot API Called");
                var result = await _userEngine.AddUser(userView);
                if (result == true)
                    return this.Ok(_apiResponse.CreateAPI200Response());
                else
                    return this.NotFound(_apiResponse.CreateAPI405Response("User already Exists"));

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }
        }

        /// <summary>
        /// Upate the user info in User table
        /// </summary>
        /// <param name="userView"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> UpdateUser([FromBody] UserDetailsViewModel userView)
        {
            try
            {
                _logger.LogInformation("CustomerPsot API Called");
                var result = await _userEngine.UpdateUser(userView);
                if (result == true)
                    return this.Ok(_apiResponse.CreateAPI200Response());
                else
                    return this.BadRequest(_apiResponse.CreateAPI400Response());

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }
        }

        /// <summary>
        /// Get the Roles
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        //[Authorize]
        [Route("Roles")]
        [ProducesResponseType(typeof(RoleViewModel), 200)]
        public async Task<ActionResult<RoleViewModel>> GetRoles(string searchRoleName = "", SortingOrderEnum orderby = SortingOrderEnum.Desc, string sortColumn = "RoleId")
        {
            try
            {
                _logger.LogInformation("UserInformation API Called");
                return this.Ok(_apiResponse.CreateAPI200Response(await _userEngine.GetRoleList(searchRoleName, orderby, sortColumn)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }

        /// <summary>
        /// Get the Roles by Id
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [HttpGet]
        //[Authorize]
        [Route("Roles/{roleId}")]
        [ProducesResponseType(typeof(RoleViewModel), 200)]
        public async Task<ActionResult<RoleViewModel>> GetRoles(long roleId = 0)
        {
            try
            {
                _logger.LogInformation("UserInformation API Called");
                return this.Ok(_apiResponse.CreateAPI200Response(await _userEngine.GetRoleById(roleId)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }

        /// <summary>
        /// Save Role info in Role table
        /// </summary>
        /// <param name="roleView"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Role")]
        public async Task<IActionResult> AddRole([FromBody] RoleViewModel roleView)
        {
            try
            {
                _logger.LogInformation("CustomerPsot API Called");
                var result = await _userEngine.AddRole(roleView);
                if (result == "")
                    return this.Ok(_apiResponse.CreateAPI200Response());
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
        /// Edit the Role info in Role table
        /// </summary>
        /// <param name="roleView"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("Role")]
        public async Task<IActionResult> EditRole([FromBody] RoleViewModel roleView)
        {
            try
            {
                _logger.LogInformation("CustomerPsot API Called");
                var result = await _userEngine.EditRole(roleView);
                if (result != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(result));
                else
                    return this.BadRequest(_apiResponse.CreateAPI400Response());

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }
        }

        /// <summary>
        /// Delete the Roles. 
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("Roles/{roleId}")]
        public async Task<IActionResult> Delete(long roleId)
        {
            try
            {
                _logger.LogInformation("Delete Role API Called");
                var result = await _userEngine.DeleteByRoleId(roleId);
                if (result == true)
                    return this.Ok(_apiResponse.CreateAPI200Response());
                else
                    return this.BadRequest(_apiResponse.CreateAPI400Response(Constants.MESSAGE_USERROLEMAPPED));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response());
            }
        }

        [HttpGet]
        //[Authorize]
        [Route("Audit")]
        [ProducesResponseType(typeof(UserAuditViewModel), 200)]
        public async Task<ActionResult<UserAuditViewModel>> GetAuditLogs(DateTime fromDate, DateTime toDate, [FromQuery] AuditFilterViewModel filters, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Desc, string sortColumn = "TimeStamp", string userName = "")
        {
            try
            { 
                _logger.LogInformation("UserInformation API Called");
                return this.Ok(_apiResponse.CreateAPI200Response(await _userEngine.GetAuditLogList(userName ,fromDate, toDate,  filters, pageSize, pageNumber, sortOrder, sortColumn)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }

        /// <summary>
        /// Get the User Details
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        //[Authorize]
        [Route("UserDetails")]
        [ProducesResponseType(typeof(UserDetailsViewModel), 200)]
        public async Task<ActionResult<UserDetailsViewModel>> GetUserDetails()
        {
            try
            {
                _logger.LogInformation("UserInformation API Called");
                var tokenString = Request.Headers["Authorization"].Count > 0 ? Request.Headers["Authorization"][0] : null;
                if (string.IsNullOrWhiteSpace(tokenString))
                    return this.NotFound(_apiResponse.CreateAPI404Response(Constants.MESSAGE_USERTOKENNOTFOUND));

                var permissionList = await _userEngine.GetUserDetails();
                if (permissionList != null)
                {
                    return this.Ok(_apiResponse.CreateAPI200Response(permissionList));
                }
                else
                {
                    return this.Unauthorized(_apiResponse.CreateAPIUserNotFound401Response(Constants.MESSAGE_USERNOTFOUND));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }

        /// <summary>
        /// Update the Customer
        /// </summary>
        /// <param name = "permissionViewModel" ></ param >
        /// <returns></returns>
        [HttpPut]
        [Route("Permission")]
        public async Task<IActionResult> UpdatePermission([FromBody] IList<PermissionViewModel> permissionViewModel)
        {
            try
            {
                _logger.LogInformation("Customer PUT API Called");
                var result = await _userEngine.UpdatePermission(permissionViewModel);
                if (result == true)
                    return this.Ok(_apiResponse.CreateAPI200Response());
                else
                    return this.BadRequest(_apiResponse.CreateAPI400Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(ex.Message);
            }
        }
        [HttpGet]
        //[Authorize]
        [Route("SetCache")]
        [ProducesResponseType(typeof(UserDetailsViewModel), 200)]
        public async Task<ActionResult<UserDetailsViewModel>> SetCache(string Name)
        {
            _userEngine.SetCache(Name);
            return Ok();
        }

        [HttpGet]
        //[Authorize]
        [Route("GetCache")]
        [ProducesResponseType(typeof(UserDetailsViewModel), 200)]
        public async Task<ActionResult<UserDetailsViewModel>> GetCache(string Name)
        {
            var value = _userEngine.GetCache(Name);
            return Ok(_apiResponse.CreateAPI200Response(value));
        }
    }
}
