using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Lkq.Api.PGWTruckload.Controllers
{
    public class TokenController : ControllerBase
    {
        public ActionResult Index()
        {
            
            return Ok(HttpContext.Items["token"]);
        }
    }
}
