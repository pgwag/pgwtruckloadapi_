using Lkq.Core.PGWTruckload.Enum;
using Lkq.Core.PGWTruckload.Interfaces;
using Lkq.Data.PGWTruckload.Interfaces;
using Lkq.ViewModel.PGWTruckload;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;

namespace Lkq.Api.PGWTruckload.Controllers
{
    public class ClaimAuthoriseAttribute : TypeFilterAttribute
    {
        public ClaimAuthoriseAttribute(ResourceName name, ResourceAtrribute atrribute, ResourceType type) : base(typeof(ClaimAuthoriseFilter))
        {
            Arguments = new object[] { new Resources() { resourceName = name, resourceType = type, atrribute = atrribute } };
        }
    }

    public class ClaimAuthoriseFilter : IAuthorizationFilter
    {
        private readonly IUserEngine _userEngine;
        private readonly Resources _claim;
        private readonly IUserService _userService;

        public ClaimAuthoriseFilter(Resources claim, IUserEngine userEngine, IUserService userService)
        {
            _claim = claim;
            this._userEngine = userEngine;
            this._userService = userService;
        }

        public bool AllowMultiple => throw new NotImplementedException();

        public Task<HttpResponseMessage> ExecuteAuthorizationFilterAsync(HttpActionContext actionContext, CancellationToken cancellationToken, Func<Task<HttpResponseMessage>> continuation)
        {
            throw new NotImplementedException();
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var userDetails = _userEngine.GetUserDetails().Result;
            var requestMethod = context.HttpContext.Request.Method;

            if (requestMethod == HttpMethod.Get.ToString())
            {
                var permission = userDetails.PermissionViewModel.FirstOrDefault(x => x.ResourceName.Replace(" ", "").Replace("_", "") == _claim.resourceName.ToString());

                if (_claim.resourceType == ResourceType.View && permission.ViewPermission != "1")
                {
                    context.Result = new ObjectResult($"Permission denied for {_claim.resourceName}(View)")
                    {
                        StatusCode = (int)HttpStatusCode.Forbidden
                    };
                }
            }
            else
            {
                PermissionViewModel permission = new PermissionViewModel();
                var orderStatus = _userService.GetOrderStatus().Result;
                if (_claim.resourceName == ResourceName.Orders && !string.IsNullOrEmpty(orderStatus))
                {
                    
                    permission = userDetails.PermissionViewModel.FirstOrDefault(x => x.ResourceName.Replace(" ","").Replace("_","") == _claim.resourceName.ToString() && x.ResourceAttrValue.ToUpper() == orderStatus.ToUpper()
                                 && (string.IsNullOrEmpty(x.ResourceAttr) || x.ResourceAttr.ToUpper() == _claim.atrribute.ToString().ToUpper()));
                }
                else
                {
                    permission = userDetails.PermissionViewModel.FirstOrDefault(x => x.ResourceName.Replace(" ", "").Replace("_", "") == _claim.resourceName.ToString()
                                 && (string.IsNullOrEmpty(x.ResourceAttr) || x.ResourceAttr.ToUpper() == _claim.atrribute.ToString().ToUpper()));
                }
                if (permission != null)
                {
                    if (_claim.resourceType == ResourceType.Create && permission.CreatePermission != "1")
                    {
                        context.Result = new ObjectResult($"Permission denied for {_claim.resourceName}(Create)")
                        {
                            StatusCode = (int)HttpStatusCode.Forbidden
                        };
                    }
                    else if (_claim.resourceType == ResourceType.View && permission.ViewPermission != "1")
                    {
                        context.Result = new ObjectResult($"Permission denied for {_claim.resourceName}(View)")
                        {
                            StatusCode = (int)HttpStatusCode.Forbidden
                        };
                    }
                    else if (_claim.resourceType == ResourceType.Edit && permission.EditPermission != "1")
                    {
                        context.Result = new ObjectResult($"Permission denied for {_claim.resourceName}(Edit)")
                        {
                            StatusCode = (int)HttpStatusCode.Forbidden
                        };
                    }
                    else if (_claim.resourceType == ResourceType.Delete && permission.DeletePermission != "1")
                    {
                        context.Result = new ObjectResult($"Permission denied for {_claim.resourceName}(Delete)")
                        {
                            StatusCode = (int)HttpStatusCode.Forbidden
                        };
                    }
                }
                else
                {
                   // context.Result = new ForbidResult("Test Error");

                    context.Result = new ObjectResult($"Permission not available for {_claim.resourceName}.")
                    {
                        StatusCode = (int)HttpStatusCode.Forbidden
                    };
                }
            }
        }
    }
}
