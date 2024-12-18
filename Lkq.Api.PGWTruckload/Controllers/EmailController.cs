using Asp.Versioning;
using Lkq.Api.PGWTruckload.Model;
using Lkq.Core.PGWTruckload.Interfaces;
using Microsoft.AspNetCore.Mvc;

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
    public class EmailController : Controller
    {
        private readonly IMailService mailService;
        public EmailController(IMailService mailService)
        {
            this.mailService = mailService;
        }
    }
}
