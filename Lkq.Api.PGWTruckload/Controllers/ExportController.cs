using Lkq.Api.PGWTruckload.Model;
using Lkq.Core.PGWTruckload.Interfaces;
using Lkq.ViewModel.PGWTruckload;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Asp.Versioning;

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
    public class ExportController : ControllerBase
    {
        private IPgwTruckloadApiResponse _apiResponse = null;
        private readonly ILogger<ExportController> _logger;
        private readonly IExportEngine _orderIntegrationEngine;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="orderIntegrationEngine"></param>
        /// <param name="apiResponse"></param>
        /// <param name="logger"></param>
        public ExportController(IExportEngine orderIntegrationEngine, IPgwTruckloadApiResponse apiResponse, ILogger<ExportController> logger)
        {
            this._orderIntegrationEngine = orderIntegrationEngine;
            this._apiResponse = apiResponse;
            this._logger = logger;
        }

        /// <summary>
        /// Create the following files in the file server when change status to Transmitted - 1. Ocmt.dat 2. Ohdr.dat 3. Odtl.dat
        /// </summary>       
        /// <returns></returns>
        [HttpGet]
        [Route("TransmittedOrder")]
        public async Task<ActionResult<IEnumerable<OrderCommentsViewModel>>> TransmittedOrder()
        {

            try
            {
                _logger.LogInformation("Transmitted order API Called");
                var result = await _orderIntegrationEngine.ExportTransmittedOrders();
                if (result)
                    return this.Ok(_apiResponse.CreateAPI200Response(result));
                else
                    return this.BadRequest(_apiResponse.CreateAPI400Response("Error Occured"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        ///// <summary>
        ///// TruckLoad to SCM - Export a_vehicle_load_line file details
        ///// </summary>
        ///// <param name=""></param>
        ///// <returns></returns>
        //[HttpGet]
        //[Route("FileLoadLine")]
        //[ProducesResponseType(typeof(IEnumerable<OrderPartsExportViewModel>), 200)]
        //public async Task<ActionResult<IEnumerable<OrderPartsExportViewModel>>> FileLoadLine()
        //{
        //    try
        //    {
        //        _logger.LogInformation("Truckload to SCM - Export LoadLine API Called");
        //        var result = await _orderIntegrationEngine.ExportLoadLine();
        //        if (result)
        //            return this.Ok(_apiResponse.CreateAPI200Response(result));
        //        else
        //            return this.BadRequest(_apiResponse.CreateAPI400Response("Error Occured"));
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message);
        //        return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
        //    }
        //}

        /// <summary>
        /// TruckLoad to SCM - Export a_vehicle_load_line file details
        /// </summary>
        /// <param></param>
        /// <returns></returns>
        [HttpGet]
        [Route("LoadLine")]
        public async Task<ActionResult> LoadLine()
        {
            try
            {
                _logger.LogInformation("Truckload to SCM - Export LoadLine API Called");
                var res = await _orderIntegrationEngine.GetOrderLines();

                //Convert the result to formatted string as in a_vehicle_Load_Line file
                StringBuilder resAsString = await _orderIntegrationEngine.ConvertLoadLineAsStream(res);

                // Storing it in Memory stream to avoid saving data in file
                byte[] byteArray = System.Text.Encoding.ASCII.GetBytes(Convert.ToString(resAsString));
                MemoryStream stream = new MemoryStream(byteArray);

                return File(stream, "application/octet-stream", "a_vehicle_load_line.prn");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400forBatchProcess(ex.Message));
            }
        }

        /// <summary>
        /// TruckLoad to SCM - Export a_vehicle_load file details
        /// </summary>
        /// <param></param>
        /// <returns></returns>
        [HttpGet]
        [Route("VehicleLoad")]
        public async Task<ActionResult> VehicleLoad()
        {
            try
            {
                _logger.LogInformation("Truckload to SCM - Export Vehicle Load API Called");
                var res = await _orderIntegrationEngine.GetVehicleLoad();

                //Convert the result to formatted string as in a_vehicle_Load_Line file
                StringBuilder resAsString = await _orderIntegrationEngine.ConvertVehicleLoadasStream(res);

                // Storing it in Memory stream to avoid saving data in file
                byte[] byteArray = System.Text.Encoding.ASCII.GetBytes(Convert.ToString(resAsString));
                MemoryStream stream = new MemoryStream(byteArray);

                return File(stream, "application/octet-stream", "a_vehicle_load.prn");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400forBatchProcess(ex.Message));
            }
        }
    }
}
