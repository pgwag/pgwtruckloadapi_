using Asp.Versioning;
using Lkq.Api.PGWTruckload.Model;
using Lkq.Core.PGWTruckload.Common;
using Lkq.Core.PGWTruckload.Enum;
using Lkq.Core.PGWTruckload.Interfaces;
using Lkq.Models.PGWTruckload;
using Lkq.Utilities.PGWTruckload.Paging;
using Lkq.ViewModel.PGWTruckload;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Lkq.Api.PGWTruckload.Controllers
{
    /// <summary>
    /// OrderController
    [ApiController]
    [ApiVersion("1")]
    [Route("/v1/[controller]")]
    [Produces("application/json")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(PgwTruckloadApiResponse), 401)]
    [ProducesResponseType(typeof(PgwTruckloadApiResponse), 403)]
    [ProducesResponseType(typeof(PgwTruckloadApiResponse), 200)] // ok
    //[ClaimAuthorise(ResourceName.Orders, ResourceAtrribute.Null, ResourceType.View)]
    public class OrderController : ControllerBase
    {
        private IPgwTruckloadApiResponse _apiResponse = null;
        private readonly ILogger<OrderController> _logger;
        private readonly IOrderEngine _orderEngine;
        private readonly IUserEngine _userEngine;
        /// <summary>
        /// Get the data for Orders Info Tab 
        /// </summary>
        /// <param name="orderEngine"></param>
        /// <param name="apiResponse"></param>
        /// <param name="logger"></param>
        public OrderController(IOrderEngine orderEngine, IPgwTruckloadApiResponse apiResponse, ILogger<OrderController> logger, IUserEngine userEngine)
        {
            this._orderEngine = orderEngine;
            this._apiResponse = apiResponse;
            this._logger = logger;
            this._userEngine = userEngine;

        }
        /// <summary>
        /// Get the Orders list
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetOrders")]
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<IActionResult> Orders(int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "ShipToCustNm")
        {
            try
            {
                _logger.LogInformation("Customer Order API For List of Orders");
                var customerOrderList = await _orderEngine.GetOrdersListAsync(pageSize, pageNumber, sortOrder, sortColumn);
                if (customerOrderList != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(customerOrderList));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }

        }
        /// <summary>
        /// Get the orders list by order number
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("SearchByOrderNo/{orderno}")]
        [ProducesResponseType(typeof(OrderViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<OrderViewModel>> SearchByOrderNo(string orderno, [FromQuery] OrderFilterViewModel filters, Status status, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "ShipToCustNm")
        {
            try
            {
                _logger.LogInformation("Customer Order API Searched By Order Number Called");
                var order = await _orderEngine.SearchByOrderNo(orderno, filters, status, pageSize, pageNumber, sortOrder, sortColumn);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }

        /// <summary>
        /// Get the order detail by order number
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("OrderDetails/{orderno}")]
        [ProducesResponseType(typeof(OrderDetailsViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult> GetOrderInfoByOrderNo(string orderno, string orderType)
        {
            try
            {
                _logger.LogInformation("Customer Order API To Get Order Details By Order Number");
                var order = await _orderEngine.GetOrderInfoByOrderNo(orderno, orderType);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Get the order alternate header details by order number
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("OrderAltHeader/{orderno}")]
        [ProducesResponseType(typeof(AltHeaderViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<AltHeaderViewModel>> GetAltHeaderInfoByOrderNo(string orderno, string orderType)
        {
            try
            {
                _logger.LogInformation("Customer Order API To Get Order Alternate Header Details By Order Number");
                var order = await _orderEngine.GetAltHeaderInfo(orderno, orderType);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Get the order logistic detail by order number
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("OrderLogistics/{orderno}")]
        [ProducesResponseType(typeof(LogisticsViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<LogisticsViewModel>> GetLogisticByOrderNo(string orderno, string orderType)
        {
            try
            {
                _logger.LogInformation("Customer Order API To Get Order Logistic Details By Order Number");
                var order = await _orderEngine.GetLogisticsInfo(orderno, orderType);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Get the customer order profile by order number
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("CustomerOrderProfile/{orderno}")]
        [ProducesResponseType(typeof(CustOrderProfileViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<CustOrderProfileViewModel>> CustomerOrderProfile(string orderno, string orderType)
        {
            try
            {
                _logger.LogInformation("Customer Order API To Get Customer Order Profile By Order Number");
                var order = await _orderEngine.GetCustOrderProfile(orderno, orderType);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Get the orders list by customer number
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("SearchByCustNo/{custno}")]
        [ProducesResponseType(typeof(OrderViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<OrderViewModel>> SearchByCustNo(int? custno, [FromQuery] OrderFilterViewModel filters, Status status, string sortColumn = "ShipToCustNm", int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc)
        {
            try
            {
                _logger.LogInformation("Customer Order API Searched By Customer Number Called ");
                var order = await _orderEngine.SearchByCustNo(custno, filters, status, pageSize, pageNumber, sortOrder, sortColumn);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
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
        /// Get the orders list by keyword
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("SearchByKeyword/{keyword}")]
        [ProducesResponseType(typeof(OrderViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<OrderViewModel>> SearchByKeyword(string keyword, [FromQuery] OrderFilterViewModel filters, Status status, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "ShipToCustNm")
        {
            try
            {
                _logger.LogInformation("Customer Order API Searched By Keyword Called ");
                if (keyword.Length >= 3)
                {
                    var order = await _orderEngine.SearchByKeyword(keyword, filters, status, pageSize, pageNumber, sortOrder, sortColumn);
                    if (order != null)
                        return this.Ok(_apiResponse.CreateAPI200Response(order));
                    else
                        return this.NotFound(_apiResponse.CreateAPI404Response());
                }
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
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
        /// <param name="status"></param>
        /// <param name="filters"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageNumber"></param>
        /// <param name="sortOrder"></param>
        /// <param name="sortColumn"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("OrdersByStatus/status")]
        [ProducesResponseType(typeof(OrderViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<OrderViewModel>> GetOrdersByStatus(Status status, [FromQuery] OrderFilterViewModel filters, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "ShipToCustNm")
        {
            try
            {
                _logger.LogInformation("API called for Get orders by order status ");
                if (!string.IsNullOrEmpty(status.ToString()))
                {
                    var order = await _orderEngine.GetOrdersByStatus(status, filters, pageSize, pageNumber, sortOrder, sortColumn);
                    if (order != null)
                        return this.Ok(_apiResponse.CreateAPI200Response(order));
                    else
                        return this.NotFound(_apiResponse.CreateAPI404Response());
                }
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Get the orders list by Part number
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("SearchByPartNo/{partno}")]
        [ProducesResponseType(typeof(CustOrderPartViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<CustOrderPartViewModel>> SearchByPartNo(string partno, [FromQuery] OrderFilterViewModel filters, Status status, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "ShipToCustNm")
        {
            try
            {
                _logger.LogInformation("Open Order API Searched By Part Number Called ");
                if (partno.Length >= 3)
                {
                    if(partno.Contains("%2F"))
                        partno.Replace("%2F", "/");

                    var order = await _orderEngine.SearchByPartNo(partno, filters, status, pageSize, pageNumber, sortOrder, sortColumn);
                    if (order != null)
                        return this.Ok(_apiResponse.CreateAPI200Response(order));
                    else
                        return this.NotFound(_apiResponse.CreateAPI404Response());
                }
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }

        /// <summary>
        /// Get the export profile order detail by order number
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("ExportProfile/{orderno}")]
        [ProducesResponseType(typeof(OrderExportProfileViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<OrderExportProfileViewModel>> GetCustExportProfileByOrderNo(string orderno, string orderType)
        {
            try
            {
                _logger.LogInformation("Customer Order API To Get Customer Export Profile Details By Order Number");
                var order = await _orderEngine.GetCustOrderExportProfile(orderno, orderType);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Get the order Lines detail by order number
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("OrderLines/{orderno}")]
        [ProducesResponseType(typeof(OrderLinesViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<OrderLinesViewModel>> GetOrderLinesByOrderNo(string orderno, string orderType, [FromQuery] OrderLinesFilterViewModel filters, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "PartNo")
        {
            try
            {
                _logger.LogInformation("Customer Order API To Get Order Lines Details By Order Number");
                var order = await _orderEngine.GetOrderLinesInfo(orderno, orderType, filters, pageSize, pageNumber, sortOrder, sortColumn);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Get the AIMBOCS order detail by order number
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("AIMBOCSDetails/{orderno}")]
        [ProducesResponseType(typeof(AIMBOCSViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<AIMBOCSViewModel>> GetAIMBOCSByOrderNo(string orderno, string orderType)
        {
            try
            {
                _logger.LogInformation("Customer Order API To Get AIMBOCS Details By Order Number");
                var order = await _orderEngine.GetAIMBOCSInfo(orderno, orderType);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }

        /// <summary>
        /// Get the order customer and shipto notes by order number
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("OrderNotes/{orderno}")]
        [ProducesResponseType(typeof(CustOrderCmntViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult> GetOrderNotesByOrderNo(string orderno, string orderType, [FromQuery] commentsNotesFiltersViewModel filters, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "InsertDt")
        {
            try
            {
                _logger.LogInformation("Customer Order API To Get Order customer and shipto notes by By Order Number");
                var order = await _orderEngine.GetCustOrderCommentsByOrderNo(orderno, orderType, filters, pageSize, pageNumber, sortOrder, sortColumn);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }

        /// <summary>
        /// Get the Notes for orderlines
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("OrderLineNotes/{orderno}")]
        [ProducesResponseType(typeof(CustOrderCmntViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult> GetOrderLineNotesByOrderNo(string orderno, int lineNo, string orderType, [FromQuery] commentsNotesFiltersViewModel filters, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "InsertDt")
        {
            try
            {
                _logger.LogInformation("Customer Order API To Get Order customer and shipto notes by By Order Number");
                var order = await _orderEngine.GetCustOrderLineCommentsByOrderNo(orderno, lineNo, orderType, filters, pageSize, pageNumber, sortOrder, sortColumn);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Get the order header Info detail by order number
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("OrderHeaderInfo/{orderno}")]
        [ProducesResponseType(typeof(OrderHeaderInfoViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<OrderHeaderInfoViewModel>> GetOrderHeaderInfoByOrderNo(string orderno, string orderType)
        {
            try
            {
                _logger.LogInformation("Customer Order API To Get Order Header Info Details By Order Number");
                var order = await _orderEngine.GetOrderHeaderInfoByOrderNo(orderno, orderType);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Get the closed orders list by order no
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("ClosedOrdersByOrderNo/{orderNo}")]
        [ProducesResponseType(typeof(OrderHistorySummary), 200)] // ok
        [ClaimAuthorise(ResourceName.ClosedOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<OrderHistorySummary>> SearchClosedOrdersByOrderNo(string orderNo, Status status, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "OrderNo")
        {
            try
            {
                _logger.LogInformation("Closed Order API Searched By Order No Called ");
                var order = await _orderEngine.GetClosedOrdersByOrderNo(orderNo, status, pageSize, pageNumber, sortOrder, sortColumn);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Get the closed orders list by customer no
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("ClosedOrdersByCustNo/{custNo}")]
        [ProducesResponseType(typeof(OrderHistorySummary), 200)] // ok
        [ClaimAuthorise(ResourceName.ClosedOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<OrderHistorySummary>> SearchClosedOrdersByCustNo(long custNo, Status status, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "OrderNo")
        {
            try
            {
                _logger.LogInformation("Closed Order API Searched By Customer No Called ");
                var order = await _orderEngine.GetClosedOrdersByCustNo(custNo, status, pageSize, pageNumber, sortOrder, sortColumn);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Get the closed orders list by keyword
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("ClosedOrdersByKeyword/{keyword}")]
        [ProducesResponseType(typeof(OrderHistorySummary), 200)] // ok
        [ClaimAuthorise(ResourceName.ClosedOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<OrderHistorySummary>> SearchClosedOrdersByKeyword(string keyword, Status status, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "OrderNo")
        {
            try
            {
                _logger.LogInformation("Closed Order API Searched By Keyword Called ");
                var order = await _orderEngine.GetClosedOrdersByKeyword(keyword, status, pageSize, pageNumber, sortOrder, sortColumn);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Get the list of part numbers for closed orders
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetPartNoForClosedOrders/{partNo}")]
        [ProducesResponseType(typeof(OrderHistorySummary), 200)] // ok
        [ClaimAuthorise(ResourceName.ClosedOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<OrderHistorySummary>> GetListOfPartNos(string partNo, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "OrderNo")
        {
            try
            {
                _logger.LogInformation("Closed Order API Searched By Invoice No. Called ");
                var order = await _orderEngine.GetPartNosForClosedOrder(partNo, pageSize, pageNumber, sortOrder, sortColumn);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Get the closed orders list by part no
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("ClosedOrdersByPartNo/{partNo}")]
        [ProducesResponseType(typeof(OrderHistorySummary), 200)] // ok
        [ClaimAuthorise(ResourceName.ClosedOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<OrderHistorySummary>> SearchClosedOrdersByPartNo(string partNo, Status status, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "OrderNo")
        {
            try
            {
                _logger.LogInformation("Closed Order API Searched By Part No Called ");
                var order = await _orderEngine.GetClosedOrdersByPartNo(partNo, status, pageSize, pageNumber, sortOrder, sortColumn);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Get the closed orders list by invoice date
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("ClosedOrdersByInvoiceDate/{startInvoiceDate}/{endInvoiceDate}")]
        [ProducesResponseType(typeof(OrderHistorySummary), 200)] // ok
        [ClaimAuthorise(ResourceName.ClosedOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<OrderHistorySummary>> SearchClosedOrdersByInvoiceDate(string startInvoiceDate, string endInvoiceDate, Status status, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "OrderNo")
        {
            try
            {
                _logger.LogInformation("Closed Order API Searched By Invoice Date Called ");
                var order = await _orderEngine.GetClosedOrdersByInvoiceDate(startInvoiceDate, endInvoiceDate, status, pageSize, pageNumber, sortOrder, sortColumn);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Get the closed orders list by invoice No
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("ClosedOrdersByInvoiceNo/{invoiceNo}")]
        [ProducesResponseType(typeof(OrderHistorySummary), 200)] // ok
        [ClaimAuthorise(ResourceName.ClosedOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<OrderHistorySummary>> SearchClosedOrdersByInvoiceNo(long invoiceNo, Status status, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "OrderNo")
        {
            try
            {
                _logger.LogInformation("Closed Order API Searched By Invoice No. Called ");
                var order = await _orderEngine.GetClosedOrdersByInvoiceNo(invoiceNo, status, pageSize, pageNumber, sortOrder, sortColumn);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Get the closed orders list by order status
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("ClosedOrdersByOrderStatus/{orderStatus}")]
        [ProducesResponseType(typeof(OrderHistorySummary), 200)] // ok
        [ClaimAuthorise(ResourceName.ClosedOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<OrderHistorySummary>> SearchClosedOrdersByOrderStatus(string orderStatus, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "OrderNo")
        {
            try
            {
                _logger.LogInformation("Closed Order API Searched By Order Status Called ");
                var order = await _orderEngine.GetClosedOrdersByOrderStatus(orderStatus, pageSize, pageNumber, sortOrder, sortColumn);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }

        /// <summary>
        /// Search closed orders
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("SearchClosedOrders/")]
        [ProducesResponseType(typeof(OrderViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.ClosedOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<OrderViewModel>> SearchClosedOrders([FromQuery] SearchViewModel searchViewModel, [FromQuery] OrderHistoryFilterViewModel filters, Status status, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "OrderNo", bool isReInvoice = false)
        {
            try
            {
                _logger.LogInformation("Customer Order API Search");
                var order = await _orderEngine.SearchClosedOrders(searchViewModel, filters, status, pageSize, pageNumber, sortOrder, sortColumn, isReInvoice);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Save alt header orders
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateOpenOrder/")]
        [ProducesResponseType(typeof(OrderAltHeaderViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.Orders, ResourceAtrribute.OrderStatusCd, ResourceType.Create)]
        public async Task<ActionResult<OrderAltHeaderViewModel>> CreateOpenOrder([FromBody] OrderAltHeaderViewModel altHeaderViewModel)
        {
            try
            {
                _logger.LogInformation("Customer Order API Search");
                var order = await _orderEngine.SaveOrderDetails(altHeaderViewModel);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }

        /// <summary>
        /// Save ReInvoice
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveReinvoice/")]
        [ProducesResponseType(typeof(string), 200)] // ok
        [ClaimAuthorise(ResourceName.Reinvoice, ResourceAtrribute.Null, ResourceType.Edit)]
        public async Task<ActionResult> SaveReinvoice(string Orderno)
        {
            try
            {
                _logger.LogInformation("Generate ReInvoice API Search");
                var order = await _orderEngine.GenerateReInvoice(Orderno);
                if (!string.IsNullOrEmpty(order))
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Get the order Icon Info detail by order number
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("OrderInfo/{orderno}")]
        [ProducesResponseType(typeof(string), 200)] // ok
        public async Task<ActionResult<string>> GetOrderIconInfoByOrderNo(string orderno, string orderType)
        {
            try
            {
                _logger.LogInformation("Customer Order API To Get Order Header Info Details By Order Number");
                var order = await _orderEngine.GetOrderInfo(orderno, orderType);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Get Price Type
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("PriceType")]
        public async Task<IActionResult> PriceType()
        {
            try
            {
                _logger.LogInformation("PriceType API Called");
                var PriceTypeList = await _orderEngine.GetPriceType();
                if (PriceTypeList != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(PriceTypeList));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Get all status
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("StatusList")]
        public async Task<IActionResult> StatusList()
        {
            try
            {
                _logger.LogInformation("Status API Called");
                var statusList = await _orderEngine.GetStatusList();
                if (statusList != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(statusList));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        ///  Get routing list
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("RoutingList")]
        public async Task<IActionResult> RoutingList()
        {
            try
            {
                _logger.LogInformation("Routing API Called");
                var routingList = await _orderEngine.GetRoutingList();
                if (routingList != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(routingList));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        ///  Get add on list
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("AddOnList")]
        public async Task<IActionResult> AddOnList()
        {
            try
            {
                _logger.LogInformation("AddOn API Called");
                var addOnList = await _orderEngine.GetAddOnList();
                if (addOnList != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(addOnList));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Update the Order
        /// </summary>
        /// <param name = "editOrder" ></param >
        /// <returns></returns>
        [HttpPut]
        [Route("")]
        [ClaimAuthorise(ResourceName.Orders, ResourceAtrribute.OrderStatusCd, ResourceType.Edit)]
        public async Task<IActionResult> UpdateOrder([FromBody] OrderDetailViewModel editOrder)
        {
            try
            {
                //Nila
                _logger.LogInformation("Order Details PUT API Called");
                if ( editOrder.OrderStatusCd == Constants.ORDERSTATUSINVOICED)
                    return this.Ok(_apiResponse.CreateAPI400Response("Order in INVPOICED Status can not be saved"));
                if (editOrder.OrderStatusCd == Constants.ORDERSTATUSTRANSMITTED || editOrder.OrderStatusCd == Constants.ORDERSTATUSADDON)
                {
                    //await _orderEngine.SendOrderDetailsToAimbocs(editOrder.OrderNo);
                    //await _orderEngine.SendOrdersforPricing(editOrder.OrderNo);
                    return this.Ok(_apiResponse.CreateAPI200Response());
                }
                var result = await _orderEngine.UpdateOrderDetail(editOrder);
                if (result.ret == true && result.statusUpdateEror == false)
                    return this.Ok(_apiResponse.CreateAPI200Response());
                else if (result.ret == true && result.statusUpdateEror == true)
                    return this.Ok(_apiResponse.CreateAPI200Response(Constants.MESSAGE_EDITORDER_INCORRECTCHANGEOFSTATUS));
                else if (!result.ret && !result.statusUpdateEror && result.aimBocsRunning)//If aimbocs running selected order then then won't alow to update
                    return this.Ok(_apiResponse.CreateAPI400Response(string.Format(Constants.MESSAGE_AIMBOCS_RUNNING, editOrder.OrderNo)));
                else if (!result.ret && !result.statusUpdateEror && !result.aimBocsRunning && !string.IsNullOrEmpty(result.errorMsg))
                    return this.Ok(_apiResponse.CreateAPI400Response(result.errorMsg));
                else
                    return this.BadRequest(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.Ok(_apiResponse.CreateAPI400Response(ex.Message));
                //return this.BadRequest(ex.InnerException);
            }
        }
        /// <summary>
        /// Update the Order Line
        /// </summary>
        /// <param name = "editOrderLine"></param >
        /// <returns></returns>
        [HttpPut]
        [Route("OrderLine")]
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.Edit)]
        public async Task<IActionResult> UpdateOrderLine([FromBody] OrderLineViewModel editOrderLine)
        {
            try
            {
                _logger.LogInformation("Order Line PUT API Called");
                var result = await _orderEngine.UpdateOrderLine(editOrderLine);
                if (result.ret == true && result.noInvtOrderQty == false && string.IsNullOrEmpty(result.errorMsg))
                    return this.Ok(_apiResponse.CreateAPI200Response());
                else if (result.ret == false && result.noInvtOrderQty == true && string.IsNullOrEmpty(result.errorMsg))
                    return this.Ok(_apiResponse.CreateAPI400Response(Constants.MESSAGE_UPDATEORDERLINE_NOORDERQTYININVT));
                else if (!result.ret && !result.noInvtOrderQty && result.aimbocsRunning && string.IsNullOrEmpty(result.errorMsg))//If aimbocs running selected order then then won't alow to update
                    return this.Ok(_apiResponse.CreateAPI400Response(string.Format(Constants.MESSAGE_AIMBOCS_RUNNING, editOrderLine.OrderNo)));
                else if (!string.IsNullOrEmpty(result.errorMsg))
                    return this.Ok(_apiResponse.CreateAPI400Response(result.errorMsg));
                else
                    return this.BadRequest(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Delete the Order Lin
        /// </summary>
        /// <param name="deleteOrderLine"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("OrderLine")]
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.Delete)]
        public async Task<IActionResult> DeleteOrderLine([FromBody] OrderLineViewModel deleteOrderLine)
        {
            try
            {
                _logger.LogInformation("Order detail Delete API Called");
                var result = await _orderEngine.DeleteOrderLine(deleteOrderLine);
                if (result.ret == true && !result.aimbocsRunning)
                    return this.Ok(_apiResponse.CreateAPI200Response());
                else if (!result.ret && result.aimbocsRunning)//If aimbocs running selected order then then won't alow to update
                    return this.Ok(_apiResponse.CreateAPI400Response(string.Format(Constants.MESSAGE_AIMBOCS_RUNNING, deleteOrderLine.OrderNo)));
                else
                    return this.BadRequest(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.Ok(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Get the list of partNos and partDesc from PartMaster table
        /// <returns></returns>
        [HttpGet]
        [Route("PartsInfoFromMaster/{partNo}")]
        [ProducesResponseType(typeof(PartMasterResultSetViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<PartMasterResultSetViewModel>> GetPartsInfoFromMaster(string partNo)
        {
            try
            {
                _logger.LogInformation("Parts Details fetch from Master table Called ");
                var order = await _orderEngine.GetPartsInfoFromPartMaster(partNo);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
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
        /// Save order Line
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("OrderLine")]
        [ProducesResponseType(typeof(CreateOrderLineViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.Create)]
        public async Task<ActionResult<CreateOrderLineViewModel>> CreateOrderLine([FromBody] CreateOrderLineViewModel createOrderLineViewModel)
        {
            try
            {
                _logger.LogInformation("Order Line Save API called");
                var tokenString = Request.Headers["Authorization"].Count > 0 ? Request.Headers["Authorization"][0] : null;
                if (string.IsNullOrWhiteSpace(tokenString))
                    return this.NotFound(_apiResponse.CreateAPI404Response(Constants.MESSAGE_USERTOKENNOTFOUND));

                // var permissionList = await _userEngine.GetUserDetails();
                //  if (permissionList != null)
                //  {
                var orderLine = await _orderEngine.SaveOrderLine(createOrderLineViewModel);
                if (orderLine.insertOrderLine == true && orderLine.duplicateOrderLine == false && string.IsNullOrEmpty(orderLine.errorMsg))
                    return this.Ok(_apiResponse.CreateAPI200Response(orderLine.insertOrderLine));
                else if (orderLine.insertOrderLine == false && orderLine.connditionCheck == Constants.INVALID_PART_NUMBER && string.IsNullOrEmpty(orderLine.errorMsg))
                    return this.Ok(_apiResponse.CreateAPI400Response(Constants.INVALID_PART_NUMBER));
                else if (orderLine.insertOrderLine == false && orderLine.connditionCheck == Constants.MESSAGE_AIMBOCS_RUNNING && string.IsNullOrEmpty(orderLine.errorMsg))//If aimbocs running selected order then then won't alow to update
                    return this.Ok(_apiResponse.CreateAPI400Response(string.Format(Constants.MESSAGE_AIMBOCS_RUNNING, createOrderLineViewModel.OrderNo)));
                else if (orderLine.insertOrderLine == false && orderLine.duplicateOrderLine == false && orderLine.connditionCheck == Constants.VALIDATECUSTOMERAVERSION
                    && orderLine.conditionCheckValue == true && string.IsNullOrEmpty(orderLine.errorMsg))
                    return this.Ok(_apiResponse.CreateAPI400Response(Constants.MESSAGE_CUSTOMERAVERSION));
                else if (orderLine.insertOrderLine == false && orderLine.duplicateOrderLine == false && orderLine.connditionCheck == Constants.VALIDATERESTRICTEDCATEGORY
                    && orderLine.conditionCheckValue == true && string.IsNullOrEmpty(orderLine.errorMsg))
                    return this.Ok(_apiResponse.CreateAPI400Response(Constants.MESSAGE_RESTRICTEDCATEGORY));
                else if (orderLine.insertOrderLine == false && orderLine.duplicateOrderLine == false && orderLine.connditionCheck == Constants.VALIDATECUSTOMERINTERCHANGE
                    && orderLine.conditionCheckValue == true && string.IsNullOrEmpty(orderLine.errorMsg))
                    return this.Ok(_apiResponse.CreateAPI400Response(Constants.MESSAGE_CUSTOMERINTERCHANGEINDYES));
                else if (orderLine.insertOrderLine == false && orderLine.duplicateOrderLine == false && orderLine.connditionCheck == Constants.VALIDATECUSTOMERINTERCHANGE
                    && orderLine.conditionCheckValue == false && string.IsNullOrEmpty(orderLine.errorMsg))
                    return this.Ok(_apiResponse.CreateAPI400Response(Constants.MESSAGE_CUSTOMERINTERCHANGEINDNO));
                else if (orderLine.insertOrderLine == false && orderLine.duplicateOrderLine == false && orderLine.connditionCheck == Constants.VALIDATEDELETEDPART
                    && orderLine.conditionCheckValue == true && string.IsNullOrEmpty(orderLine.errorMsg))
                    return this.Ok(_apiResponse.CreateAPI400Response(Constants.MESSAGE_DELETEDPART));
                else if (orderLine.insertOrderLine == false && orderLine.duplicateOrderLine == true && string.IsNullOrEmpty(orderLine.connditionCheck) && string.IsNullOrEmpty(orderLine.errorMsg))
                    return this.Ok(_apiResponse.CreateAPI400Response(Constants.MESSAGE_CREATEORDERLINE_DUPLICATERECORD));
                else if (orderLine.insertOrderLine == false && orderLine.duplicateOrderLine == true && !string.IsNullOrEmpty(orderLine.connditionCheck) && string.IsNullOrEmpty(orderLine.errorMsg))
                    return this.Ok(_apiResponse.CreateAPI400Response(orderLine.connditionCheck));
                //  else if (orderLine.insertOrderLine == true && orderLine.mailResult == Constants.NO_MAILID_FOUND)
                //    return this.Ok(_apiResponse.CreateAPI400Response(Constants.NO_MAILID_FOUND));
                else if (orderLine.insertOrderLine == false && orderLine.duplicateOrderLine == false && orderLine.connditionCheck == Constants.VALIDATE_INTERCHANGE_DELETED_PART
                    && orderLine.conditionCheckValue == true && string.IsNullOrEmpty(orderLine.errorMsg))
                    return this.Ok(_apiResponse.CreateAPI400Response(Constants.INTERCHANGE_MESSAGE_DELETEDPART));
                else if (!string.IsNullOrEmpty(orderLine.errorMsg))//If engine return any custum error msg this code will handle here
                    return this.Ok(_apiResponse.CreateAPI400Response(orderLine.errorMsg));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
                // }
                //  else
                //     return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }
        }
        /// <summary>
        /// Get the optimize orders by order number
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("OptimizeOrder")]
        [ProducesResponseType(typeof(OptimizeOrderViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.OptimizeOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<OptimizeOrderViewModel>> GetOptimizeOrder(string orderno, int custno, string custkeyword, [FromQuery] OptimizeOrderFilterViewModel filters, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Desc, string sortColumn = "OrderNo")
        {
            try
            {
                _logger.LogInformation("Get Optimize Order Details API called");
                var order = await _orderEngine.GetOptimizeOrder(orderno, custno, custkeyword, filters, pageSize, pageNumber, sortOrder, sortColumn);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Update the Optimize Order
        /// </summary>
        /// <param name = "editOptimizeOrder"></param >
        /// <returns></returns>
        [HttpPut]
        [Route("Optimize")]
        [ClaimAuthorise(ResourceName.OptimizeOrders, ResourceAtrribute.Null, ResourceType.Edit)]
        public async Task<IActionResult> UpdateOptimizeOrder([FromBody] List<OptimizedOrderScheduleDataViewModel> editOptimizeOrder)
        {
            try
            {
                _logger.LogInformation("Order Line PUT API Called");
                var result = await _orderEngine.UpdateOptimizeOrder(editOptimizeOrder);
                if (result.updateOptimizeOrder == true && result.emptyDateFields == false)
                    return this.Ok(_apiResponse.CreateAPI200Response());
                else if (result.updateOptimizeOrder == false && result.emptyDateFields == true)
                    return this.Ok(_apiResponse.CreateAPI400Response(Constants.EDITOPTIMIZEORDER_NULLDATE));
                else if (result.updateOptimizeOrder == false && result.strError != string.Empty)
                    return this.Ok(_apiResponse.CreateAPI400Response(result.strError));
                else
                    return this.BadRequest(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(ex.Message);
            }
        }
        /// <summary>
        /// Get the orders list by order number/keyword for combine order
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("CombineOrderList/{searchValue}/{searchBy}")]
        [ProducesResponseType(typeof(CombineOrderViewModel), 200)] // ok       
        public async Task<ActionResult<CombineOrderViewModel>> GetOrderListForCombineOrder(string searchValue, [FromQuery] OrderListFiltersViewModel filters, SearchByCustnmOrKeyword searchBy = SearchByCustnmOrKeyword.CustNo, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "OrderNo")
        {
            try
            {
                _logger.LogInformation("Get Order Lsit For Combine Order Details API called");
                var order = await _orderEngine.GetOrderListByOrderNo(searchBy, searchValue, filters, pageSize, pageNumber, sortOrder, sortColumn);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Get the Comment type List
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("CommentTypeList")]
        public async Task<IActionResult> CustOrderCmntType()
        {
            try
            {
                _logger.LogInformation("CommentType API Called");
                var list = await _orderEngine.GetCustOrderCommentTypeList();
                if (list != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(list));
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
        /// Save the Order Comment in Cust Order Comment table
        /// </summary>
        /// <param name="custOrderCmnt"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CustOrderComment")]
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.Create)]
        public async Task<IActionResult> CustOrderComment([FromBody] CustOrderCmntViewModel custOrderCmnt)
        {
            var isvalid = ModelState.IsValid;
            try
            {

                _logger.LogInformation("CustOrder Comment POST API Called");
                var result = await _orderEngine.SaveCustOrderCmnt(custOrderCmnt);
                if (result.saveCustOrderCmnt == true && result.duplicateCustOrderCmnt == false)
                    return this.Ok(_apiResponse.CreateAPI200Response());
                else if (result.saveCustOrderCmnt == false && result.duplicateCustOrderCmnt == true)
                    return this.Ok(_apiResponse.CreateAPI400Response(Constants.MESSAGE_CUSTORDERCMNT_DUPLICATERECORD));
                else if (!result.saveCustOrderCmnt && !result.duplicateCustOrderCmnt && result.aimbocsRunning)
                    return this.Ok(_apiResponse.CreateAPI400Response(string.Format(Constants.MESSAGE_AIMBOCS_RUNNING, custOrderCmnt.OrderNo)));
                else
                    return this.BadRequest(_apiResponse.CreateAPI400Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.Ok(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Update the Cust Order Comment
        /// </summary>
        /// <param name = "editCustOrderCmnt"></param >
        /// <returns></returns>
        [HttpPut]
        [Route("CustOrderComment")]
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.Edit)]
        public async Task<IActionResult> UpdateCustOrderCmnt([FromBody] CustOrderCmntViewModel editCustOrderCmnt)
        {
            try
            {
                _logger.LogInformation("Cust Order Comment PUT API Called");
                var result = await _orderEngine.UpdateCustOrderCmnt(editCustOrderCmnt);
                if (result.updateCmnt == true && result.duplicateCmnt == false && !result.aimbocsRunning)
                    return this.Ok(_apiResponse.CreateAPI200Response());
                else if (result.updateCmnt == false && result.duplicateCmnt == true && !result.aimbocsRunning)
                    return this.Ok(_apiResponse.CreateAPI400Response(Constants.MESSAGE_CUSTORDERCMNT_DUPLICATERECORD));
                else if (result.updateCmnt == false && result.duplicateCmnt == false && result.aimbocsRunning)
                    return this.Ok(_apiResponse.CreateAPI400Response(string.Format(Constants.MESSAGE_AIMBOCS_RUNNING, editCustOrderCmnt.OrderNo)));
                else if (result.errorMsg != string.Empty)
                    return this.Ok(_apiResponse.CreateAPI400Response(Constants.CMNT_REQD_FOR_BATCH));
                else
                    return this.BadRequest(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.Ok(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Delete the Cust Order Comment
        /// </summary>
        /// <param name="deleteCustOrderCmnt"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("CustOrderComment")]
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.Delete)]
        public async Task<IActionResult> DeleteOrderLine([FromBody] CustOrderCmntViewModel deleteCustOrderCmnt)
        {
            try
            {
                _logger.LogInformation("Cust Order Comment Delete API Called");
                var result = await _orderEngine.DeleteCustOrderCmnt(deleteCustOrderCmnt);
                if (result.ret == true && !result.aimbocsRunning)
                    return this.Ok(_apiResponse.CreateAPI200Response());
                else if (result.ret == false && result.aimbocsRunning == true)
                    return this.Ok(_apiResponse.CreateAPI400Response(string.Format(Constants.MESSAGE_AIMBOCS_RUNNING, deleteCustOrderCmnt.OrderNo)));
                else if (result.errorMsg != string.Empty)
                    return this.Ok(_apiResponse.CreateAPI400Response(Constants.CMNT_REQD_FOR_BATCH));
                else
                    return this.BadRequest(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.Ok(_apiResponse.CreateAPI400Response(ex.Message));

            }
        }

        /// <summary>
        /// Save order Part
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveCombineOrder")]
        [ProducesResponseType(typeof(OrderList), 200)] // ok
        [ClaimAuthorise(ResourceName.CombineOrders, ResourceAtrribute.Null, ResourceType.Edit)]
        public async Task<ActionResult<OrderList>> SaveCombineOrder(List<OrderList> orderList, string masterOrderId, int total, int weight)
        {
            try
            {
                _logger.LogInformation("Order Line Save API called");
                var orderLine = await _orderEngine.SaveCombineOrder(masterOrderId, total, weight, orderList);
                if (string.IsNullOrEmpty(orderLine))
                    return this.Ok(_apiResponse.CreateAPI200Response());
                else
                    return this.BadRequest(_apiResponse.CreateAPI400Response(orderLine));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.Ok(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Search Break orders
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("BreakOrderSearch/")]
        [ProducesResponseType(typeof(BreakOrdersViewModel), 200)] // ok        
        public async Task<ActionResult<BreakOrdersViewModel>> BreakOrderSearch([FromQuery] SearchBreakOrdersViewModel breakOrdersViewModel, [FromQuery] BreakOrderFiltersViewModel filters, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "OrderNo")
        {
            try
            {
                _logger.LogInformation("Break Order API Search");
                var order = await _orderEngine.BreakOrderSearch(breakOrdersViewModel, filters, pageSize, pageNumber, sortOrder, sortColumn);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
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
        /// Get the AIMBOCS order detail by order number for Break orders
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("AIMBOCSBreakOrderDetails/{orderno}")]
        [ProducesResponseType(typeof(AIMBOCSViewModel), 200)] // ok       
        public async Task<ActionResult<AIMBOCSViewModel>> AIMBOCSBreakOrderDetails(string orderno)
        {
            try
            {
                _logger.LogInformation("Customer Order API To Get AIMBOCS Details By Order Number");
                bool result = await _orderEngine.ComparePartsPallets(orderno);
                if (result)
                {
                    var order = await _orderEngine.GetAIMBOCSInfoBreakOrders(orderno);
                    if (order != null)
                        return this.Ok(_apiResponse.CreateAPI200Response(order));
                    else
                        return this.NotFound(_apiResponse.CreateAPI404Response());
                }
                else
                    return this.NotFound(_apiResponse.CreateAPI400Response(Constants.BRK_ORDER_PALLETS_MISS));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Get the sequence of break order
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetBreakOrderSequence")]
        [ProducesResponseType(typeof(AIMBOCSViewModel), 200)] // ok      
        public async Task<ActionResult<AIMBOCSViewModel>> GetBreakOrderSequence()
        {
            try
            {
                _logger.LogInformation(" Order API To Get the Sequence of Break Order");
                var order = await _orderEngine.GetBreakOrderSequence();
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }

        /// <summary>
        /// Update the Break Order Criteria
        /// </summary>
        /// <param name = "editMaxPallet&Wgt"></param >
        /// <returns></returns>
        [HttpPut]
        [Route("UpdateBreakOrderCriteria")]
        [ClaimAuthorise(ResourceName.BreakOrder, ResourceAtrribute.Null, ResourceType.Edit)]
        public async Task<IActionResult> UpdateBreakOrderCriteria([FromBody] AIMBOCSViewModel orderDetails)
        {
            try
            {
                _logger.LogInformation("Order Line PUT API Called");
                var result = await _orderEngine.UpdateBreakOrderCriteria(orderDetails);
                if (result == (true, orderDetails.Message))
                    return this.Ok(_apiResponse.CreateAPI200Response(orderDetails.Message));
                else
                    return this.BadRequest(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.Ok(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }

        /// <summary>
        /// Save Break Order Rearranged Sequence
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveBreakOrderRearrangedSequence/")]
        [ProducesResponseType(typeof(BreakOrderRearrangedSeqViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.BreakOrder, ResourceAtrribute.Null, ResourceType.Edit)]
        public async Task<ActionResult<BreakOrderRearrangedSeqViewModel>> SaveBreakOrderRearrangedSequence([FromBody] List<BreakOrderRearrangedSeqViewModel> breakOrderRearrangedSeqViewModel)
        {
            try
            {
                _logger.LogInformation("Save Break Order Rearranged Sequence API");
                var order = await _orderEngine.SaveBreakOrderSeqDetails(breakOrderRearrangedSeqViewModel);
                if (order == true)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.Ok(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Gets the List of active shipto customer details based on the Customerid or Keyword
        /// </summary>
        /// <param name="searchValue"></param>
        /// <param name="filters"></param>
        /// <param name="searchBy"></param>
        /// <param name="customerId"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageNumber"></param>
        /// <param name="sortOrder"></param>
        /// <param name="sortColumn"></param>
        /// <returns></returns>
        [HttpGet]
        //[Route("/CustomerById/{customerId}")]
        [Route("SearchById/{searchValue}/{searchBy}")]
        [ProducesResponseType(typeof(CombineCustomerSummary), 200)] // ok
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<CombineCustomerSummary>> CustomerSummary(string searchValue, [FromQuery] CustomerSummaryItem filters, SearchByCustnmOrKeyword searchBy = SearchByCustnmOrKeyword.CustNo, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "Keyword")
        {
            try
            {
                _logger.LogInformation("Customer Summary API Called");
                var customer = await _orderEngine.GetShiptoCustomerSummary(searchBy, searchValue, pageSize, pageNumber, sortOrder, sortColumn, filters);
                if (customer != null && customer.customerList?.Count > 0)
                    return this.Ok(_apiResponse.CreateAPI200Response(customer));
                else if (customer != null && customer.ValidationMessage == Constants.MESSAGE_NO_COMBINE_ORDERS)
                    return this.BadRequest(_apiResponse.CreateAPI400Response("Customer Can't combine the orders"));
                else if (customer != null && customer.ValidationMessage == Constants.INACTIVE_CUSTOMER)
                    return this.BadRequest(_apiResponse.CreateAPI400Response("Customer Is Inactive"));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response("No Customers Found"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }
        }
        /// <summary>
        /// To send transmit Order details for WINS (Ohdr.dat,ocmt.dat,Odtl.dat)
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("ExportTransmitOrder")]
        [ProducesResponseType(typeof(OrderList), 200)] // ok
        public async Task<ActionResult<OrderList>> ExportTransmitOrder(string orderNo, bool isAddOn)
        {
            try
            {
                _logger.LogInformation("Export transmitted file");
                var result = await _orderEngine.ExportTransmitOrders(orderNo, isAddOn);
                if (result)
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
        /// Get Schedule CSV By order number
        /// </summary>
        /// <param name="orderNo">Send multiple order number with comma separation</param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetScheduleCSV")]
        public async Task<ActionResult<OrderList>> GetScheduleCSV(string orderNo)
        {
            try
            {
                _logger.LogInformation("Get Schedule CSV");
                var result = await _orderEngine.GetScheduleCSV(orderNo);
                if (result)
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

        /// <summary>
        /// Get Optimization CSV By order number
        /// </summary>
        /// <param name="orderNo">Send multiple order number with comma separation</param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetOptimizationCSV")]
        public async Task<ActionResult<OrderList>> GetOptimizationCSV(string orderNo)
        {
            try
            {
                _logger.LogInformation("Get Optimization CSV");
                var result = await _orderEngine.GetOptimizationCSV(orderNo);
                if (result)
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
        /// <summary>
        /// Get the break order preview
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetBreakOrderPreview")]
        [ProducesResponseType(typeof(BreakOrderPartPalletViewModel), 200)] // ok       
        public async Task<ActionResult<BreakOrderPartPalletViewModel>> GetBreakOrderPreview(string orderNo, int loadMaxPallet, int loadMaxWeight)
        {
            try
            {
                _logger.LogInformation("Order API To Get the Preview of Break Order");
                var order = await _orderEngine.GetBreakOrderPreview(orderNo, loadMaxPallet, loadMaxWeight);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }

        /// <summary>
        ///  Update the Break Order
        /// </summary>
        /// <param name="editOrder"></param>
        /// <param name="loadMaxPallet"></param>
        /// <param name="loadMaxWeight"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("EditBreakOrders")]
        [ClaimAuthorise(ResourceName.BreakOrder, ResourceAtrribute.Null, ResourceType.Edit)]
        public async Task<IActionResult> UpdateBreakOrder([FromBody] List<BreakOrderEditViewModel> editOrder, int loadMaxPallet, int loadMaxWeight)
        {
            try
            {
                _logger.LogInformation("Edit Break Orders PUT API Called");
                var result = await _orderEngine.UpdateBreakOrders(editOrder, loadMaxPallet, loadMaxWeight);
                if (result.result == true)
                    return this.Ok(_apiResponse.CreateAPI200Response(result.lstOrderNosCreated));
                else
                    return this.BadRequest(_apiResponse.CreateAPI400Response("Validation failed due to pallet or weight exceed maximum allowed pallet or weight"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.Ok(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Get the Transmit orders by order number
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("TransmitOrder")]
        [ProducesResponseType(typeof(TransmitOrderViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.TransmitOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<TransmitOrderViewModel>> GetTransmitOrder(string key, int loadno, string status, string scheduleDt, [FromQuery] TransmitOrderFilterViewModel filters, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "LoadNo")
        {
            try
            {
                _logger.LogInformation("Get Transmit Order Details API called");
                var order = await _orderEngine.GetTransmitOrder(key, loadno, status, scheduleDt, filters, pageSize, pageNumber, sortOrder, sortColumn);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Update the Transmit Order
        /// </summary>
        /// <param name = "editTransmitOrder"></param >
        /// <returns></returns>
        [HttpPut]
        [Route("TransmitOrder")]
        [ClaimAuthorise(ResourceName.TransmitOrders, ResourceAtrribute.Null, ResourceType.Edit)]
        public async Task<IActionResult> UpdateTransmitOrder(List<TransmitOrderScheduleDataViewModel> editTransmitOrder)
        {
            try
            {
                _logger.LogInformation("Order Line PUT API Called");
                var result = await _orderEngine.UpdateTransmitOrder(editTransmitOrder);
                if (result.updateTransmitOrder == true && result.emptyInputFields == false && (result.scheduledOrders.Length > 0 || result.addOnOrders.Length > 0))
                {
                    if (result.scheduledOrders.Length > 0)
                        await ExportTransmitOrder(result.scheduledOrders, false);
                    if (result.addOnOrders.Length > 0)
                        await ExportTransmitOrder(result.addOnOrders, true);

                    return this.Ok(_apiResponse.CreateAPI200Response());
                }
                else if (result.updateTransmitOrder == false && result.emptyInputFields == true)
                    return this.Ok(_apiResponse.CreateAPI400Response(Constants.EDITTRANSMITORDER_NULLINPUT));
                else if (result.updateTransmitOrder == false && result.emptyInputFields == false && result.strError != string.Empty)
                    return this.Ok(_apiResponse.CreateAPI400Response(result.strError));
                else
                    return this.BadRequest(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.Ok(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        ///Send Order Details To Aimbocs
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SendOrderDetailsToAimbocs")]
        [ProducesResponseType(typeof(OrderList), 200)] // ok
        public async Task<ActionResult<OrderList>> SendOrderDetailsToAimbocs(string orderNo)
        {
            try
            {
                _logger.LogInformation("Send Order Details To Aimbocs");
                var result = await _orderEngine.SendOrderDetailsToAimbocs(orderNo);
                if (result)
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
        /// 
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="ondemand"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("StockoutReportEmail")]
        public async Task<IActionResult> StockoutReportEmail(string orderNo, bool ondemand = false)
        {

            try
            {
                var tokenString = Request.Headers["Authorization"].Count > 0 ? Request.Headers["Authorization"][0] : null;
                if (string.IsNullOrWhiteSpace(tokenString))
                    return this.NotFound(_apiResponse.CreateAPI404Response(Constants.MESSAGE_USERTOKENNOTFOUND));

                var result = await _orderEngine.SendStockOutReport(orderNo, ondemand);
                if (result.message == "Success" && result.file != null)
                {
                    byte[] byteArray = System.Text.Encoding.ASCII.GetBytes(result.file);
                    MemoryStream stream = new MemoryStream(byteArray);
                    return File(stream, "application/octet-stream", "Stockoutreport_" + orderNo + ".doc");
                }
                else if (!string.IsNullOrEmpty(result.message) && result.message != "Success")
                    return this.Ok(_apiResponse.CreateAPI400Response(result));
                else
                    return this.BadRequest(_apiResponse.CreateAPI404Response(result));

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.Ok(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Get the Schedule LTL Orders
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("ScheduleLTLOrders")]
        [ProducesResponseType(typeof(ScheduleLTLOrderViewModel), 200)] // ok
        public async Task<ActionResult<ScheduleLTLOrderViewModel>> GetScheduleLTLOrders([FromQuery] ScheduleLTLFilterViewModel filters, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "OrderNo")
        {
            try
            {
                _logger.LogInformation("Get Schedule LTL Order Details API called");
                var order = await _orderEngine.GetScheduleLTLOrders(filters, pageSize, pageNumber, sortOrder, sortColumn);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }

        /// <summary>
        /// Update the Break Order Criteria
        /// </summary>
        /// <param name = "scheduleDate"></param >
        /// <returns></returns>
        [HttpPut]
        [Route("UpdateScheduleLTLDt")]
        public async Task<IActionResult> UpdateScheduleLTLDt([FromBody] List<ScheduleLTLUpdateSchDtViewModel> ScheduleLTLOrderDetails)
        {
            try
            {
                _logger.LogInformation("Update Schedule LTL Date API Called");
                var result = await _orderEngine.UpdateScheduleLTLDt(ScheduleLTLOrderDetails);
                if (result == true)
                    return this.Ok(_apiResponse.CreateAPI200Response());
                else
                    return this.BadRequest(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.Ok(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }

        /// <summary>
        /// Get the Optimized TL/LTL Orders for Build Load
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("BuildLoad")]
        [ProducesResponseType(typeof(BuildLoadSummary), 200)] // ok
        [ClaimAuthorise(ResourceName.BuildLoad, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult> GetOptimisedOrdersForBuildload(string orderNo, [FromQuery] BuildLoadSorting filters, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "OrderNo")
        {
            try
            {
                _logger.LogInformation("Get Build Load Details API called");
                var order = await _orderEngine.GetOrderListForBuldLoad(orderNo, filters, pageSize, pageNumber, sortOrder, sortColumn);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }

        /// <summary>
        /// Get the Optimized TL/LTL Orders for Build Load
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetBuildLoadMode")]
        [ProducesResponseType(typeof(BuildLoadSummary), 200)] // ok
        [ClaimAuthorise(ResourceName.BuildLoad, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult> GetBuildLoadMod()
        {
            try
            {
                _logger.LogInformation("Get Build Load Mode Details API called");
                var order = await _orderEngine.GetBuilLoadModes();
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }


        /// <summary>
        /// Update the Build Load Details
        /// </summary>        
        /// <returns></returns>
        [HttpPut]
        [Route("UpdateBuildLoad")]
        [ClaimAuthorise(ResourceName.BuildLoad, ResourceAtrribute.Null, ResourceType.Edit)]
        public async Task<IActionResult> UpdateBuildLoad([FromBody] List<BuildLoadSorting> buildLoadDetails, int loadNo)
        {
            try
            {
                _logger.LogInformation("Update Build Load API Called");
                var result = await _orderEngine.SaveBuildLoadDetails(buildLoadDetails, loadNo);
                if (result.Message == "Success")
                    return this.Ok(_apiResponse.CreateAPI200Response("Load(" + result.LoadNo + ") saved successfully"));
                else
                    return this.BadRequest(_apiResponse.CreateAPI400Response(result.Message));

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.Ok(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }

        /// <summary>
        /// Get the Build Load History List
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetLoadHistory")]
        [ProducesResponseType(typeof(BuildLoadHistorySummary), 200)] // ok
        public async Task<ActionResult> GetLoadHistory(string orderNo, int? loadNo, string fromDt, string toDt, [FromQuery] BuildLoadViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn = "LoadNumber")
        {
            try
            {
                _logger.LogInformation("Get Build Load History Details API called");
                var order = await _orderEngine.GetBuldLoadHistoryDetails(orderNo, loadNo, fromDt, toDt, filters, pageSize, pageNumber, sortOrder, sortColumn);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }

        /// <summary>
        /// Get the for Build Load History Details view 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetLoadHistoryDetails/{loadNo}")]
        [ProducesResponseType(typeof(BuildLoadHistoryDetailsSummary), 200)] // ok
        public async Task<ActionResult> GetLoadHistoryDetails(int loadNo, [FromQuery] BuildLoadHistoryViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn = "OrderNo")
        {
            try
            {
                _logger.LogInformation("Get Build Load History Details View API called");
                var order = await _orderEngine.GetBuldLoadHistoryDetailsList(loadNo, filters, pageSize, pageNumber, sortOrder, sortColumn);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }

        /// <summary>
        /// Get All Loads Based on order Number
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageNumber"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetLoadByOrderNo/{orderNo}")]
        [ProducesResponseType(typeof(LoadViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<LoadViewModel>> GetLoadByOrderNo(string orderNo, int pageSize = 20, int pageNumber = 1)
        {
            try
            {
                _logger.LogInformation("Get All Loads Based on order Number");
                var loadLst = await _orderEngine.GetLoadByOrderNo(orderNo, pageSize, pageNumber);
                if (loadLst != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(loadLst));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        ///  Delete the open order
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("DeleteOrder")]
        [ClaimAuthorise(ResourceName.Orders, ResourceAtrribute.OrderStatusCd, ResourceType.Delete)]
        public async Task<IActionResult> DeleteOpenOrder(string orderNo)
        {
            try
            {
                _logger.LogInformation("Delete open order API Called");
                var result = await _orderEngine.DeleteOpenOrder(orderNo);
                if (result == true)
                    return this.Ok(_apiResponse.CreateAPI200Response());
                else
                    return this.BadRequest(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));

            }
        }

        /// <summary>
        /// Get the optimize orders by order number
        /// </summary>
        /// <returns></returns>
        //[HttpGet]
        //[Route("BuildLoad")]
        //[ProducesResponseType(typeof(BuildLoadViewModel), 200)] // ok
        //public async Task<ActionResult<BuildLoadViewModel>> GetBuildLoadOrders(string orderno, [FromQuery] OptimizeOrderFilterViewModel filters, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "OrderNo")
        //{
        //    try
        //    {
        //        _logger.LogInformation("Get Build Load Order Details API called");
        //        //var order = await _orderEngine.GetBuildLoadOrders(orderno, filters, pageSize, pageNumber, sortOrder, sortColumn);
        //        //if (order != null)
        //        //    return this.Ok(_apiResponse.CreateAPI200Response(order));
        //        //else
        //        //    return this.NotFound(_apiResponse.CreateAPI404Response());
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message);
        //        return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
        //    }
        //}

        /// <summary>
        ///Send Order Details To Aimbocs
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SendOrdersforPricing")]
        [ProducesResponseType(typeof(OrderList), 200)] // ok
        public async Task<ActionResult<OrderList>> SendOrdersforPricing(string orderNo)
        {
            try
            {
                _logger.LogInformation("Send Orders for Pricing");
                var result = await _orderEngine.SendOrdersforPricing(orderNo);
                if (result)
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
        /// 
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("SendSORforBatch")]
        public async Task<IActionResult> SendSORforBatch(string orderNo, string source = "")
        {
            try
            {
                var result = await _orderEngine.SendSORforBatch(orderNo, source);
                if (result == "Success")
                    return this.Ok(_apiResponse.CreateAPI200Response("Email Sent Successfully"));
                else if (result == Constants.STKOUT_NORPTCUST)
                    return this.Ok(_apiResponse.CreateAPI200Response(Constants.STKOUT_NORPTCUST + orderNo));
                else if (result == Constants.STKOUT_CREDITMEMO)
                    return this.Ok(_apiResponse.CreateAPI200Response(Constants.STKOUT_CREDITMEMO + orderNo));
                else
                    return this.BadRequest(_apiResponse.CreateAPI400Response(result));

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.Ok(_apiResponse.CreateAPI400Response(ex.Message));
            }
            
        }
        /// <summary>
        /// Create Credit/ Debit Memo
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateCreditMemo")]
        [ProducesResponseType(typeof(OrderAltHeaderViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.Orders, ResourceAtrribute.OrderStatusCd, ResourceType.Create)]
        public async Task<ActionResult<OrderAltHeaderViewModel>> CreateCreditMemo([FromBody] OrderAltHeaderViewModel altHeaderViewModel)
        {
            try
            {
                _logger.LogInformation("Create Credit / Debit Memo API Search");
                var order = await _orderEngine.SaveCreditMemo(altHeaderViewModel);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.Ok(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Create order Line for Credit MEmo
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateCreditMemoPart")]
        [ProducesResponseType(typeof(CreateOrderLineViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.Create)]
        public async Task<ActionResult<CreateOrderLineViewModel>> CreateCreditMemoPart([FromBody] CreateOrderLineViewModel createOrderLineViewModel)
        {
            try
            {
                _logger.LogInformation("Order Line for Credit Memo Save API called");
                var tokenString = Request.Headers["Authorization"].Count > 0 ? Request.Headers["Authorization"][0] : null;
                if (string.IsNullOrWhiteSpace(tokenString))
                    return this.NotFound(_apiResponse.CreateAPI404Response(Constants.MESSAGE_USERTOKENNOTFOUND));

                var result = await _orderEngine.InsertPartforCreditMemo(createOrderLineViewModel);
                if (result)
                    return this.Ok(_apiResponse.CreateAPI200Response(result));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.Ok(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Update Credit/ Debit Memo
        /// </summary>
        /// <returns></returns>
        [HttpPut]
        [Route("UpdateCreditMemo")]
        [ProducesResponseType(typeof(bool), 200)] // ok
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.Create)]
        public async Task<ActionResult<bool>> UpdateCreditMemo([FromBody] OrderDetailViewModel altHeaderViewModel)
        {
            try
            {
                _logger.LogInformation("Update Credit / Debit Memo API Search");
                var order = await _orderEngine.UpdateCreditMemo(altHeaderViewModel);
                if (order.result)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else if(!string.IsNullOrEmpty(order.strError))
                    return this.Ok(_apiResponse.CreateAPI400Response(order.strError));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.Ok(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }
        /// <summary>
        /// Update order Line for Credit/Debit Memo
        /// </summary>
        /// <returns></returns>
        [HttpPut]
        [Route("UpdateCreditMemoPart")]
        [ProducesResponseType(typeof(bool), 200)] // ok
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.Create)]
        public async Task<ActionResult<bool>> UpdateCreditMemoPart([FromBody] OrderLineViewModel orderLinesCreditMemo)
        {
            try
            {
                _logger.LogInformation("Update Order Line for Credit Memo Save API called");
                var tokenString = Request.Headers["Authorization"].Count > 0 ? Request.Headers["Authorization"][0] : null;
                if (string.IsNullOrWhiteSpace(tokenString))
                    return this.NotFound(_apiResponse.CreateAPI404Response(Constants.MESSAGE_USERTOKENNOTFOUND));
                var result = await _orderEngine.UpdateCreditMemoPart(orderLinesCreditMemo);
                if (result)
                    return this.Ok(_apiResponse.CreateAPI200Response(result));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.Ok(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }

        /// <summary>
        /// Get the order details by load no
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetLoadOrders/LoadNo")]
        [ProducesResponseType(typeof(BuildLoadViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.BuildLoad, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult> GetLoadOrders(int loadNo)
        {
            try
            {
                _logger.LogInformation("Get all orders by load no");
                var result = await _orderEngine.GetOrdersByLoadNO(loadNo);
                if (result.orders != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(result.orders));
                else if (!string.IsNullOrEmpty(result.errorMsg))
                    return this.Ok(_apiResponse.CreateAPI400Response(result.errorMsg));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }

        /// <summary>
        /// Validate the orders
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("ValidateOrders")]
        [ProducesResponseType(typeof(bool), 200)] // ok
        [ClaimAuthorise(ResourceName.BuildLoad, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult> ValidateOrders(List<string> orderNo)
        {
            try
            {
                _logger.LogInformation("Validate the orders");
                var result = await _orderEngine.ValidateOrders(orderNo);
                if (string.IsNullOrEmpty(result))
                    return this.Ok(_apiResponse.CreateAPI200Response());
                else
                    return this.Ok(_apiResponse.CreateAPI400Response(result));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }

        /// <summary>
        /// Preview the build load
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("BuildloadPreview")]
        [ProducesResponseType(typeof(List<BuildLoadSummary>), 200)] // ok
        [ClaimAuthorise(ResourceName.BuildLoad, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult> BuildloadPreview(List<BuildLoadPrevInputViewModel> orders, int loadNo, [FromQuery] BuildLoadSorting filters, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "OrderNo")
        {
            try
            {
                _logger.LogInformation("Preview the build load");
                var result = await _orderEngine.BuilLoadPreview(orders, loadNo, filters, pageSize, pageNumber, sortOrder, sortColumn);
                if (result.buildLoad != null && string.IsNullOrEmpty(result.errorMsg))
                    return this.Ok(_apiResponse.CreateAPI200Response(result.buildLoad));
                else if (result.buildLoad == null && !string.IsNullOrEmpty(result.errorMsg))
                    return this.Ok(_apiResponse.CreateAPI400Response(result.errorMsg));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }


        /// <summary>
        /// Get all credit memmo reasons
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("CreditMemoReasons")]
        public async Task<IActionResult> CreditMemoReasons()
        {
            try
            {
                _logger.LogInformation("Get Credit Memo Reasons API Called");
                var reasonsList = await _orderEngine.GetCreditMemoReasons();
                if (reasonsList != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(reasonsList));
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
        /// Get all status
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetCreditMemoParts/{creditMemoCd}/{partNo}")]
        [ProducesResponseType(typeof(PartMasterResultSetViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<PartMasterResultSetViewModel>> GetCreditMemoParts(string creditMemoCd, string partNo)
        {
            try
            {
                _logger.LogInformation("Get Credit Memo Parts API Called");
                var reasonsList = await _orderEngine.GetCreditMemoParts(creditMemoCd, partNo);
                if (reasonsList != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(reasonsList));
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
        /// Get available qty and onhand qty info
        /// </summary>
        /// <param name="partNo"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetPartQtyInfo/{partNo}")]
        [ProducesResponseType(typeof(PartQtyViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<PartQtyViewModel>> GetPartQtyInfo(string partNo)
        {
            try
            {
                _logger.LogInformation("Get part qty info API Called");
                var reasons = await _orderEngine.GetPartQtyInfo(partNo);
                if (reasons != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(reasons));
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
        /// Get Closed Order Part For Credit Memo
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="partNo"></param>
        /// <param name="custNo"></param>
        /// <param name="filters"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageNumber"></param>
        /// <param name="sortOrder"></param>
        /// <param name="sortColumn"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("ClosedOrderForCreditMemo/{orderNo}/{partNo}/{shipToNo}")]
        [ProducesResponseType(typeof(ClosedOrderPartsCreditMemo), 200)] // ok
        public async Task<ActionResult<ClosedOrderPartsSummary>> GetClosedOrderPartCreditMemo(int orderNo, string partNo, long shipToNo, [FromQuery] ClosedOrderPartsCreditMemo filters, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Desc, string sortColumn = "OrderDt")
        {
            try
            {
                _logger.LogInformation("Get ClosedOrderPartCreditMemo API called");
                var order = await _orderEngine.GetClosedOrderPartCreditMemo(shipToNo, orderNo, partNo, filters, pageSize, pageNumber, sortOrder, sortColumn);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }
        }

        /// <summary>
        /// Get the orders list by Part number
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("SearchByCustPo/{custpo}")]
        [ProducesResponseType(typeof(CustOrderPartViewModel), 200)] // ok
        [ClaimAuthorise(ResourceName.OpenOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<CustOrderPartViewModel>> SearchByCustPo(string custpo, [FromQuery] OrderFilterViewModel filters, Status status, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "ShipToCustNm")
        {
            try
            {
                _logger.LogInformation("Cust Order API Searche By Cust PO Called ");
                if (custpo.Length >= 3)
                {
                    var order = await _orderEngine.SearchByCustPo(custpo, filters, status, pageSize, pageNumber, sortOrder, sortColumn);
                    if (order != null)
                        return this.Ok(_apiResponse.CreateAPI200Response(order));
                    else
                        return this.NotFound(_apiResponse.CreateAPI404Response());
                }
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
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("RestoreOrder/{orderNo}")]
        [ClaimAuthorise(ResourceName.Orders, ResourceAtrribute.OrderStatusCd, ResourceType.Create)]
        public async Task<IActionResult> RestoreOrder(string orderNo)
        {
            try
            {               
                var result = await _orderEngine.RestoreDeletedOrder(orderNo);
                if (result.Item1 == true)
                    return this.Ok(_apiResponse.CreateAPI200Response(result.Item2));
                else if (result.Item1 == false )                    
                    return this.Ok(_apiResponse.CreateAPI400Response(result.Item2));
                else
                    return this.BadRequest(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.Ok(_apiResponse.CreateAPI400Response(ex.Message));
                //return this.BadRequest(ex.InnerException);
            }
        }
        /// <summary>
        /// Get the list of all OEM (HT / MOPAR parts)
        /// </summary>
        /// <param name="partNo"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetOemParts/{partNo}")]
        [ProducesResponseType(typeof(OrderHistorySummary), 200)] // ok
        [ClaimAuthorise(ResourceName.ClosedOrders, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<VwOemParts>> GetOemParts(string partNo)
        {
            try
            {
                if (partNo.Contains("%2F"))
                    partNo.Replace("%2F", "/");

                _logger.LogInformation("Get OEM Parts list API called ");
                var order = await _orderEngine.GetOemParts(partNo);
                if (order != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(order));
                else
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

