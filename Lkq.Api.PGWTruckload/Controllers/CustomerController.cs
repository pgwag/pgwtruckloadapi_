using Asp.Versioning;
using Lkq.Api.PGWTruckload.Model;
using Lkq.Core.PGWTruckload.Enum;
using Lkq.Core.PGWTruckload.Interfaces;
using Lkq.Utilities.PGWTruckload.Paging;
using Lkq.ViewModel.PGWTruckload;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Lkq.Api.PGWTruckload.Controllers
{
    /// <summary>
    /// Customer create and edit operations
    /// </summary>
    [ApiController]
    [ApiVersion("1")]
    // [Route("/v1/[controller]")]
    [Route("/v1/{LocNo}/[controller]")]
    [Produces("application/json")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(PgwTruckloadApiResponse), 401)]
    [ProducesResponseType(typeof(PgwTruckloadApiResponse), 403)]
    [ProducesResponseType(typeof(PgwTruckloadApiResponse), 200)] // ok
    [ClaimAuthorise(ResourceName.Customers, ResourceAtrribute.Null, ResourceType.View)]
    public class CustomerController : ControllerBase
    {
        private IPgwTruckloadApiResponse _apiResponse = null;
        private readonly ILogger<CustomerController> _logger;
        private readonly ICustomerEngine _customerEngine;

        /// <summary>
        /// Get the data for Customer Info Tab for a  customer Id 
        /// </summary>
        /// <param name="customerEngine"></param>
        /// <param name="apiResponse"></param>
        /// <param name="logger"></param>
        public CustomerController(ICustomerEngine customerEngine, IPgwTruckloadApiResponse apiResponse, ILogger<CustomerController> logger)
        {
            this._customerEngine = customerEngine;
            this._apiResponse = apiResponse;
            this._logger = logger;
        }

        /// <summary>
        /// Get the Customer by Id
        /// </summary>
        /// <param name="customerId"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(CustomerViewModel), 200)]
        [ClaimAuthorise(ResourceName.Customers, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<CustomerViewModel>> Customer(long customerId = 0)
        {
            try
            {
                _logger.LogInformation("CustomerInformation API Called");
                var customer = await _customerEngine.GetCustomerDetails(customerId);
                if (customer != null && customer?.CustNo != 0)
                {
                    return this.Ok(_apiResponse.CreateAPI200Response(customer));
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
        /// Get the Customer Information based  on Customer Number
        /// </summary>
        /// <param name="customerId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Information/{customerId}")]
        [ProducesResponseType(typeof(CustomerDetailsViewModel), 200)]
        [ClaimAuthorise(ResourceName.Customers, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<CustomerDetailsViewModel>> GetCustomerInformation(long customerId = 0)
        {
            try
            {
                _logger.LogInformation("CustomerInformation API Called");
                var customer = await _customerEngine.ViewCustomerDetails(customerId);
                if (customer != null && customer?.CustNo != 0)
                {
                    return this.Ok(_apiResponse.CreateAPI200Response(customer));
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
        /// Gets the List of  customer details based on the id 
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="customerId"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageNumber"></param>
        /// <param name="sortOrder"></param>
        /// <param name="sortColumn"></param>
        /// <returns></returns>
        [HttpGet]
        //[Route("/CustomerById/{customerId}")]
        [Route("SearchById/{customerId}")]
        [ProducesResponseType(typeof(CustomerSummary), 200)] // ok
        [ClaimAuthorise(ResourceName.Customers, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<ActionResult<CustomerSummary>> CustomerSummary(long customerId, [FromQuery] CustomerSummaryItem filters, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "Keyword", bool onlyActive=false)
        {
            try
            {
                _logger.LogInformation("Customer Summary API Called");
                var customer = await _customerEngine.GetCustomerSummaryById(customerId, pageSize, pageNumber, sortOrder, sortColumn, filters,onlyActive);
                if (customer != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(customer));
                else
                    return this.Ok(_apiResponse.CreateAPI200Response("No Customers Found"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }
        }

        /// <summary>
        /// Gets the List of  customer details based on the keyword 
        /// </summary>
        /// <param name="keyword"></param>
        ///  <param name="filters"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageNumber"></param>
        /// <param name="sortOrder"></param>
        /// <param name="sortColumn"></param>
        /// <returns></returns>
        [HttpGet]
        //  [Route("/CustomerByKeyword/{keyword}")]
        [Route("SearchByKeyword/{keyword}")]
        [ProducesResponseType(typeof(CustomerSummary), 200)] // ok
        [ClaimAuthorise(ResourceName.Customers, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<IActionResult> CustomerSummary(string keyword, [FromQuery] CustomerSummaryItem filters, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "Keyword", bool onlyActive=false)
        {
            try
            {
                _logger.LogInformation("CustomerSummary API Called");
                var customer = await _customerEngine.GetCustomerSummaryByKeyword(keyword, pageSize, pageNumber, sortOrder, sortColumn, filters, onlyActive);
                if (customer != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(customer));
                else
                    return this.Ok(_apiResponse.CreateAPI200Response("No Customers Found"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }
        }
        /// <summary>
        /// Get the Customer History based  on Customer Id
        /// </summary>
        /// <param name="customerId"></param>        
        /// <returns></returns>
        [HttpGet]
        [Route("History/{customerId}")]
        [ProducesResponseType(typeof(CustomerHistoryViewModel), 200)]
        [ClaimAuthorise(ResourceName.Customers, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<IActionResult> GetCustomerHistory(long customerId = 0)
        {

            try
            {
                _logger.LogInformation("CustomerHistory API Called");
                var customer = await _customerEngine.ViewCustomerHistoryDetails(customerId);
                if (customer.Keyword != null)
                {
                    return this.Ok(_apiResponse.CreateAPI200Response(customer));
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
        ///  Get Spare Info by Customer Id
        /// </summary>
        /// <param name="customerId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("SparesInfo")]
        [ProducesResponseType(typeof(SparesViewModel), 200)]
        [ClaimAuthorise(ResourceName.Customers, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<IActionResult> GetSparesInfo(long customerId)
        {
            try
            {
                //NILA - WMS TL CHANGE
                _logger.LogInformation("Customer Spares API Called");
                var spareDetail = await _customerEngine.GetSpares(customerId);
                if (spareDetail != null)
                { return this.Ok(_apiResponse.CreateAPI200Response(spareDetail)); }
                return this.NotFound(_apiResponse.CreateAPI404Response());

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response(ex.Message));
            }

        }

        /// <summary>
        ///  Get Customer Profile by Customer Id
        /// </summary>
        /// <param name="customerId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Profile")]
        [ProducesResponseType(typeof(CustomerProfileViewModel), 200)]
        [ClaimAuthorise(ResourceName.Customers, ResourceAtrribute.Null, ResourceType.View)]
        public async Task<IActionResult> GetCustomerProfile(long customerId)
        {
            try
            {
                //NILA - WMS TL CHANGE
                _logger.LogInformation("CustomerProfile API Called");
                var customerProfile = await _customerEngine.ViewCustomerProfile(customerId);
                if (customerProfile != null)
                {
                    return this.Ok(_apiResponse.CreateAPI200Response(customerProfile));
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
        /// Get List of ShipTo Customers for a master Customer if shipTo Customer Id is 0.  Can also filter single shipTo Customer by passing ShipToCustomer Id
        /// </summary>
        /// <param name="masterCustomerId"></param>
        /// <param name="filters"></param>
        /// <param name="shipToCustomerId"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageNumber"></param>
        /// <param name="sortOrder"></param>
        /// <param name="sortColumn"></param>
        /// <returns></returns>

        [HttpGet]
        [Route("Customer/{masterCustomerId}/ShipToCustomer/{shipToCustomerId}")]
        [ProducesResponseType(typeof(CustomerSummary), 200)]

        public async Task<ActionResult<CustomerSummary>> CustomerShipToSummaryById(long masterCustomerId, [FromQuery] CustomerSummaryItem filters, long shipToCustomerId = 0, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "Keyword")
        {
            try
            {
                _logger.LogInformation("CustomerSummary API Called");
                var customer = await _customerEngine.GetShipToSummary(masterCustomerId, shipToCustomerId, pageSize, pageNumber, sortOrder, sortColumn, filters);
                if (customer != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(customer));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response());
            }
        }

        /// <summary>
        ///  Get List of ShipTo Customers for a master Customer if shipTo Customer Id is 0.  Can also filter single shipTo Customer by passing keyword 
        /// </summary>
        /// <param name="masterCustomerId"></param>
        /// <param name="filters"></param>
        /// <param name="keyword"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageNumber"></param>
        /// <param name="sortOrder"></param>
        /// <param name="sortColumn"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Customer/{masterCustomerId}/ShipToCustomer/Search/{keyword}")]
        [ProducesResponseType(typeof(CustomerSummary), 200)]

        public async Task<IActionResult> CustomerShipToSummaryByKeyword(long masterCustomerId, [FromQuery] CustomerSummaryItem filters, string keyword = "", int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "Keyword")
        {
            try
            {
                _logger.LogInformation("CustomerSummary API Called");
                var customer = await _customerEngine.GetShipToSummary(masterCustomerId, keyword, pageSize, pageNumber, sortOrder, sortColumn, filters);
                if (customer != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(customer));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest(_apiResponse.CreateAPI400Response());
            }
        }
        /// <summary>
        /// Get the Customer type
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("CustomerType")]

        public async Task<IActionResult> Type()
        {
            try
            {
                _logger.LogInformation("CustomerType API Called");
                var list = await _customerEngine.GetCustomerType();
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
        /// Get all SIC list
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("SIC")]

        public async Task<IActionResult> SIC()
        {
            try
            {
                _logger.LogInformation("SIC API Called");
                var customerSICList = await _customerEngine.GetSICList();
                if (customerSICList != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(customerSICList));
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
        /// Get all sales man number list
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("SalesMan")]

        public async Task<IActionResult> SalesManNumber()
        {
            var isvalid = ModelState.IsValid;

            try
            {
                _logger.LogInformation("Sales man number API Called");
                var customersalesManList = await _customerEngine.GetSalesManNumberList();
                if (customersalesManList != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(customersalesManList));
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
        /// Get all Lead Time list
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("LeadTime")]

        public async Task<IActionResult> LeadTime()
        {
            try
            {
                _logger.LogInformation("Lead Time API Called");
                var customerLeadTimeList = await _customerEngine.GetLeadTimeList();
                if (customerLeadTimeList != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(customerLeadTimeList));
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
        /// Get all shipVia list
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("ShipVia")]
        public async Task<IActionResult> ShipVia()
        {
            try
            {
                _logger.LogInformation("Shipvia API Called");
                var shipList = Enum.GetValues(typeof(Shipvia)).Cast<Shipvia>().Select(v => v.ToString().ToUpper()).ToList();
                if (shipList != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(shipList));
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
        /// Get all Order Type list
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("OrderType")]
        public async Task<IActionResult> OrderType()
        {
            try
            {
                _logger.LogInformation("OrderType API Called");
                var customerOrdertypeList = await _customerEngine.GetOrderTypeList();
                if (customerOrdertypeList != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(customerOrdertypeList));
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
        /// Get the list of Country
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("Country")]
        [ProducesResponseType(typeof(CountryViewModel), 200)]
        public async Task<IActionResult> Country()
        {
            try
            {
                _logger.LogInformation("Country API Called");
                var countryList = await _customerEngine.GetCountryList();
                if (countryList != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(countryList));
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
        /// Get all  states by countryCd
        /// </summary>
        /// <param name="countryCd"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("State")]
        [ProducesResponseType(typeof(StateViewModel), 200)]
        public async Task<IActionResult> State(string countryCd)
        {
            try
            {
                _logger.LogInformation("State API Called");
                var stateList = await _customerEngine.GetStateList(countryCd);
                if (stateList != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(stateList));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }

        }

        [HttpGet]
        [Route("Zipcode")]
        [ProducesResponseType(typeof(SparesViewModel), 200)]
        public async Task<IActionResult> GetStateByZipcode(string zipCode)
        {
            try
            {
                _logger.LogInformation("Customer ZipCode API Called");
                var zipCodeDetails = await _customerEngine.GetZipcodeStates(zipCode);
                if (zipCodeDetails != null)
                {
                    return this.Ok(_apiResponse.CreateAPI200Response(zipCodeDetails));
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
        /// Save the Customer info in customer table
        /// </summary>
        /// <param name="customerInfoObject"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("")]
         [ClaimAuthorise(ResourceName.Customers, ResourceAtrribute.Null,  ResourceType.Create)]
        public async Task<IActionResult> Customer( CustomerViewModel customerDetails)
        {
            try
            {
                _logger.LogInformation("CustomerPsot API Called");
                var result = await _customerEngine.SaveCustomerDetails(customerDetails);
                if (string.IsNullOrEmpty(result))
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
        /// Save the Customer info in shipto table
        /// </summary>
        /// <param name="shiptoDetails"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Shipto")]
        //[ProducesResponseType(typeof(CustomerSummary), 200)]
        [ClaimAuthorise(ResourceName.Customers, ResourceAtrribute.Null, ResourceType.Create)]
        public async Task<IActionResult> ShiptoCustomer([FromBody] CustomerShipToViewModel shiptoDetails)
        {
            try
            {
                //NILA - WINS-TL CHANGES
                _logger.LogInformation("ShiptoCustomerPsot API Called");
                var result = await _customerEngine.SaveShiptoCustomerDetails(shiptoDetails);
                if (string.IsNullOrEmpty(result))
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
        /// Update the Customer
        /// </summary>
        /// <param name = "customerDetails" ></ param >
        /// <returns></returns>
        [HttpPut]
        [Route("")]
        [ClaimAuthorise(ResourceName.Customers, ResourceAtrribute.Null, ResourceType.Edit)]
        public async Task<IActionResult> UpdateCustomer([FromBody] CustomerViewModel customerDetails)
        {
            try
            {
                _logger.LogInformation("Customer PUT API Called");
                var result = await _customerEngine.UpdateCustomerDetails(customerDetails);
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
        /// <summary>
        /// Updating the Customer Ship To. 
        /// </summary>
        /// <param name="customerDetails"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("ShipTo")]
        [ClaimAuthorise(ResourceName.Customers, ResourceAtrribute.Null, ResourceType.Edit)]
        public async Task<IActionResult> UpdateCustomerShipTo([FromBody] CustomerShipToViewModel customerDetails)
        {
            try
            {
                //NILA - WMS TL CHANGE
                _logger.LogInformation("Customer Shipto PUT API Called");
                var result = await _customerEngine.UpdateCustomerShipToDetails(customerDetails);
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

        /// <summary>
        /// Get all  TOPSCode List for Redirect list
        /// </summary>       
        /// <returns></returns>
        [HttpGet]
        [Route("TOPSCode")]
        public async Task<IActionResult> TopsCodeList()
        {
            try
            {
                _logger.LogInformation("TOPSCode API Called");
                var topsCode = await _customerEngine.GetTOPSCodeList();
                if (topsCode != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(topsCode));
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
        /// Get all  Redirect List by Shipto Number
        /// </summary>
        /// <param name="ShiptoNumber"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("ReDirectList/{shiptoNumber}")]
        [ProducesResponseType(typeof(CustomerSummary), 200)]
        public async Task<IActionResult> GetReDirectList(int shiptoNumber, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "RedirectName")
        {
            try
            {
                _logger.LogInformation("ReDirect List API Called");
                var redirectList = await _customerEngine.GetReDirectListDetails(shiptoNumber, sortOrder, sortColumn);
                if (redirectList != null && redirectList.redirectList.Count() > 0)
                    return this.Ok(_apiResponse.CreateAPI200Response(redirectList));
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
        /// Save the Redirect List in RedirectList table
        /// </summary>
        /// <param name="redirectlistObject"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ReDirectList")]
        [ClaimAuthorise(ResourceName.Customers, ResourceAtrribute.Null, ResourceType.Create)]
        public async Task<IActionResult> ReDirectList([FromBody] RedirectListViewModel customerDetails)
        {
            var isvalid = ModelState.IsValid;
            try
            {
                bool isValid = false;

                _logger.LogInformation("CustomerPsot API Called");
                var result = await _customerEngine.SaveReDirectList(customerDetails, isValid);
                if (result == true)
                    return this.Ok(_apiResponse.CreateAPI200Response());
                else
                    return this.BadRequest(_apiResponse.CreateAPI400Response("This redirect list already exist"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }
        }

        /// <summary>
        /// Updating the Shipto Redirect List. 
        /// </summary>
        /// <param name="redirectDetails"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("ReDirectList")]
        [ClaimAuthorise(ResourceName.Customers, ResourceAtrribute.Null, ResourceType.Edit)]
        public async Task<IActionResult> UpdateReDirectList([FromBody] RedirectListViewModel reDirectDetails)
        {
            try
            {
                _logger.LogInformation("Redirect List PUT API Called");
                var result = await _customerEngine.UpdateReDirectListDetails(reDirectDetails);
                if (result == true)
                    return this.Ok(_apiResponse.CreateAPI200Response());
                else
                    return this.BadRequest(_apiResponse.CreateAPI400Response("This redirect list already exist"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }
        }
        /// <summary>
        /// Delete the Shipto Redirect List. 
        /// </summary>
        /// <param name="redirectDetails"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("ReDirectList")]
        [ClaimAuthorise(ResourceName.Customers, ResourceAtrribute.Null, ResourceType.Delete)]
        public async Task<IActionResult> DeleteReDirectList([FromBody] RedirectListViewModel reDirectDetails)
        {
            try
            {
             
                _logger.LogInformation("Redirect List Delete API Called");
                var result = await _customerEngine.DeleteReDirectListDetails(reDirectDetails);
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
        /// Get the Note type List
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("NoteTypeList")]
        public async Task<IActionResult> NoteType()
        {
            try
            {
                _logger.LogInformation("NoteType API Called");
                var list = await _customerEngine.GetCustomerNotesTypeList();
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
        /// Get all  Customer Notes by customer Id
        /// </summary>
        /// <param name="custNo"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("CustomerNote")]
        public async Task<IActionResult> GetCustomerNotes(long custNo, [FromQuery] CustomerNotesSummaryItem filters, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Desc, string sortColumn = "DateInsert")
        {
            try
            {
                _logger.LogInformation("GetCustomerNote Get API Called");
                var customerNotes = await _customerEngine.GetCustomerNotes(custNo, filters, pageSize, pageNumber, sortOrder, sortColumn);
                if (customerNotes != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(customerNotes));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response("No Customer Notes Found"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }
        }

        /// <summary>
        /// Save the Customer Note in Customer Note table
        /// </summary>
        /// <param name="customerNoteObject"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CustomerNote")]
        [ClaimAuthorise(ResourceName.Customers, ResourceAtrribute.Null, ResourceType.Create)]
        public async Task<IActionResult> CustomerNote([FromBody] CustomerNoteViewModel customerDetails)
        {
            var isvalid = ModelState.IsValid;
            try
            {

                _logger.LogInformation("CustomerPsot API Called");
                var result = await _customerEngine.SaveCustomerNotes(customerDetails);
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
        /// Updating the Customer Note. 
        /// </summary>
        /// <param name="customerNoteDetails"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("CustomerNote")]
        [ClaimAuthorise(ResourceName.Customers, ResourceAtrribute.Null, ResourceType.Edit)]
        public async Task<IActionResult> UpdateCustomerNote([FromBody] CustomerNoteViewModel custNotes)
        {
            try
            {

                _logger.LogInformation("CustomerNotePut API Called");
                var result = await _customerEngine.UpdateCutomerNotes(custNotes);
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
        /// Delete the Customer Note. 
        /// </summary>
        /// <param name="customerNoteDetails"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("CustomerNote")]
        [ClaimAuthorise(ResourceName.Customers, ResourceAtrribute.Null, ResourceType.Delete)]
        public async Task<IActionResult> DeleteCustomerNote([FromBody] CustomerNoteViewModel custNote)
        {
            try
            {
                _logger.LogInformation("CustomerNote Delete API Called");
                var result = await _customerEngine.DeleteCustomerNotes(custNote);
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
        /// Get all  Customer aversion based on customer Id
        /// </summary>
        /// <param name="custNo"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("CustomerAversion/{custNo}")]
        public async Task<IActionResult> GetCustomerAversion(long custNo, [FromQuery] CustomerAversionFilterViewModel filters, int pageSize = 20, int pageNumber = 1, SortingOrderEnum sortOrder = SortingOrderEnum.Asc, string sortColumn = "NagsPrefix")
        {
            try
            {
                _logger.LogInformation("Customer Aversion Get API Called");
                var aversion = await _customerEngine.GetCustomerAversion(custNo, filters, pageSize, pageNumber, sortOrder, sortColumn);
                if (aversion != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(aversion));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response("No Customer Aversions Found"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }

        }

        /// <summary>
        /// Save the Customer Aversion Details in Customer Aversion table
        /// </summary>
        /// <param name="customerAversionObject"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CustomerAversion")]
        [ClaimAuthorise(ResourceName.Customers, ResourceAtrribute.Null, ResourceType.Create)]
        public async Task<IActionResult> CustomerAversion([FromBody] CustAversionViewModel customerDetails)
        {
            try
            {
                _logger.LogInformation("CustomerAversionPsot API Called");
                var result = await _customerEngine.SaveCustomerAversion(customerDetails);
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
        /// Updating the Customer Aversion. 
        /// </summary>
        /// <param name="customerAversionDetails"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("CustomerAversion")]
        [ClaimAuthorise(ResourceName.Customers, ResourceAtrribute.Null, ResourceType.Edit)]
        public async Task<IActionResult> UpdateCustomerAversion([FromBody] CustAversionViewModel custAversion)
        {
            try
            {
                _logger.LogInformation("CustomerAversion Put API Called");
                var result = await _customerEngine.UpdateCutomerAversion(custAversion);
                if (!string.IsNullOrEmpty(result))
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
        /// <param name="custNote"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("CustomerAversion")]
        [ClaimAuthorise(ResourceName.Customers, ResourceAtrribute.Null, ResourceType.Delete)]
        public async Task<IActionResult> DeleteCustomerAversion([FromBody] CustAversionViewModel custNote)
        {
            try
            {
                _logger.LogInformation("Customer Aversion Delete API Called");
                var result = await _customerEngine.DeleteCustomerAversion(custNote);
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
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("NagsPrefix")]
        public async Task<IActionResult> NagsPrefix(string VendorCd = "")
        {
            try
            {
                _logger.LogInformation("ContainerType API Called");
                var nagsPrefix = await _customerEngine.GetNagsPrefixList(VendorCd);
                if (nagsPrefix != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(nagsPrefix));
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
        /// <returns></returns>
        [HttpGet]
        [Route("NagsNumber")]
        public async Task<IActionResult> NagsNumber(string NagsPrefix, string VendorCd = "")
        {
            try
            {
                _logger.LogInformation("NagsNumber API Called");
                var nagsNumber = await _customerEngine.GetNagsNumbers(NagsPrefix, VendorCd);
                if (nagsNumber != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(nagsNumber));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }
        }

        [HttpGet]
        [Route("Color")]
        public async Task<IActionResult> GetColor(string NagsPrefix, string NagsNumber, string VendorCd = "")
        {
            try
            {
                _logger.LogInformation("NagsNumber API Called");
                var color = await _customerEngine.GetColorList(NagsPrefix, NagsNumber, VendorCd);
                if (color != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(color));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }
        }

        [HttpGet]
        [Route("Hardware")]
        public async Task<IActionResult> Hardware(string NagsPrefix, string NagsNumber, string ColorCd, string VendorCd = "")
        {
            try
            {
                _logger.LogInformation("Hardware API Called");
                var hardware = await _customerEngine.GetHardwareList(NagsPrefix, NagsNumber, ColorCd, VendorCd);
                if (hardware != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(hardware));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }
        }
        //[HttpGet]
        //[Route("Trademark")]
        //public async Task<IActionResult> Trademark()
        //{
        //    try
        //    {
        //        _logger.LogInformation("Trademark API Called");
        //        var trademark = await _customerEngine.GetTrademarkList();
        //        if (trademark != null)
        //            return this.Ok(_apiResponse.CreateAPI200Response(trademark));
        //        else
        //            return this.NotFound(_apiResponse.CreateAPI404Response());
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message);
        //        return this.BadRequest();
        //    }
        //}

        [HttpGet]
        [Route("Vendor")]
        public async Task<IActionResult> Vendor([FromQuery] PartType PartType = PartType.GlassPart, string NagsPrefix = "", string NagsNumber = "", string ColorCd = "", string HardwareInd = "", string MarketingBrand = "", string SundryPartNo = "")
        {
            try
            {
                _logger.LogInformation("Vendor API Called");
                var vendor = await _customerEngine.GetVendorList(PartType, NagsPrefix, NagsNumber, ColorCd, HardwareInd, MarketingBrand, SundryPartNo);
                if (vendor != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(vendor));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }
        }
        [HttpGet]
        [Route("DOTNumber")]
        public async Task<IActionResult> DOTNumber()
        {
            try
            {
                _logger.LogInformation("DOTNumber API Called");
                var dotNumber = await _customerEngine.GetDOTNumberList();
                if (dotNumber != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(dotNumber));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }
        }
        [HttpGet]
        [Route("SundryMarketBrand")]
        public async Task<IActionResult> SundryMarket(string SundryPart, string VendorCd = "")
        {
            try
            {
                _logger.LogInformation("Sundry API Called");
                var sundry = await _customerEngine.GetSundryMarketList(SundryPart, VendorCd);
                if (sundry != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(sundry));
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
        /// Get all tax list for state for tax
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("StateForTax")]
        public async Task<IActionResult> StateForTax()
        {
            try
            {
                _logger.LogInformation("State API Called");
                var stateTaxList = await _customerEngine.GetStateForTaxList();
                if (stateTaxList != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(stateTaxList));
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
        /// Get the list of all Tax rate code
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("TaxrateCode")]
        public async Task<IActionResult> TaxRateCode()
        {
            try
            {
                _logger.LogInformation("Tax rate API Called");
                var taxRateList = await _customerEngine.GetTaxRateCodeList();
                if (taxRateList != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(taxRateList));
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
        /// Get the list of all Alt tax code
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("AltTaxCode")]
        public async Task<IActionResult> AltTaxCode()
        {
            try
            {
                _logger.LogInformation("Alt Tax Code API Called");
                var alttaxCodeList = await _customerEngine.GetAltTaxCodeList();
                if (alttaxCodeList != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(alttaxCodeList));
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
        /// Get the list of all Alt exempt code
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("AltExemptCode")]
        public async Task<IActionResult> AltExemptCode()
        {
            try
            {
                _logger.LogInformation("Alt Exempt Code API Called");
                var altExeemptCodeList = await _customerEngine.GetAltExemptCodeList();
                if (altExeemptCodeList != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(altExeemptCodeList));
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
        /// Get the list of all taxable flags
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("TaxableFlag")]
        public async Task<IActionResult> TaxableFlag()
        {
            try
            {
                _logger.LogInformation("Taxable Flag API Called");
                var taxableFlag = await _customerEngine.GetTaxableFlag();
                if (taxableFlag != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(taxableFlag));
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
        /// Get the list of all Exempt rate code
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("ExemptRateCode")]
        public async Task<IActionResult> ExemptRateCode()
        {
            try
            {
                _logger.LogInformation("Taxable Flag API Called");
                var exemptRateCode = await _customerEngine.GetExemptRateCodeList();
                if (exemptRateCode != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(exemptRateCode));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }
        }

        [HttpGet]
        [Route("ContainerType")]
        public async Task<IActionResult> ContainerType()
        {
            try
            {
                _logger.LogInformation("ContainerType API Called");
                var containerTypes = await _customerEngine.GetContainerTypes();
                if (containerTypes != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(containerTypes));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }
        }

        [HttpGet]
        [Route("FreightPayment")]
        public async Task<IActionResult> FreightPayment()
        {
            try
            {
                _logger.LogInformation("FreightPayment API Called");
                var freightPayments = await _customerEngine.GetFreightPayments();
                if (freightPayments != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(freightPayments));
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
        ///  Get Customer Deactivate by Customer Id
        /// </summary>
        /// <param name="customerId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("ValidateDeactivation")]
        [ProducesResponseType(typeof(ActiveDeactiveCustomerValidationViewModel), 200)]
        public async Task<IActionResult> GetValidateCustomerStatus(long customerId)
        {
            try
            {
                _logger.LogInformation("Customer Deactivate API Called");
                var customerProfile = await _customerEngine.ActiveDeactiveCustValidation(customerId);
                if (customerProfile != null)
                {
                    return this.Ok(_apiResponse.CreateAPI200Response(customerProfile));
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
        /// Updating the Customer Order Status. 
        /// </summary>
        /// <param name="customerDetails"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("ActivateDeactivate")]
        [ProducesResponseType(typeof(string), 200)]
        [ClaimAuthorise(ResourceName.Customers, ResourceAtrribute.Null, ResourceType.Edit)]
        public async Task<IActionResult> UpdateCustomerOrderStus(int custId, StatusFlag isActive = StatusFlag.Yes)
        {
            try
            {
                _logger.LogInformation("Customer Deactivate PUT API Called");

                var result = await _customerEngine.UpdateDeactivateStatus(custId, isActive);
                if (result != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(result));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response());

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }
        }


        [HttpGet]
        [Route("KeywordCheck")]
        [ProducesResponseType(typeof(DuplateCustomerPromptViewModel), 200)]
        public async Task<IActionResult> CheckCustomerKeyword(string keyword, bool isDuplate = false)
        {
            try
            {
                _logger.LogInformation("Customer CheckCustomerKeyword GET API Called");
                var result = await _customerEngine.CheckCustomerKeyword(keyword, isDuplate);
                return this.Ok(_apiResponse.CreateAPI200Response(result));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }
        }

        [HttpGet]
        [Route("MarketingBrand")]
        public async Task<IActionResult> MarketingBrand(string NagsPrefix, string NagsNumber, string ColorCd, string HardwareInd, string VendorCd = "")
        {
            try
            {
                _logger.LogInformation("Marketing Get API Called");
                var marketingBrand = await _customerEngine.GetMarketingBrandList(NagsPrefix, NagsNumber, ColorCd, HardwareInd, VendorCd);
                if (marketingBrand.Count() > 0)
                    return this.Ok(_apiResponse.CreateAPI200Response(marketingBrand));
                else
                    return this.NotFound(_apiResponse.CreateAPI404Response(""));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }
        }

        /// <summary>
        /// Get the Active Branches
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("ActiveBranches")]

        public async Task<IActionResult> ActiveBranches()
        {
            try
            {
                _logger.LogInformation("Active Branches API Called");
                var list = await _customerEngine.GetActiveBranches();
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
        /// Get the Area Region
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("AreaRegion")]

        public async Task<IActionResult> AreaRegion()
        {
            try
            {
                _logger.LogInformation("Area Region API Called");
                var list = await _customerEngine.GetAreaRegion();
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
        /// Get the Area
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("Area")]

        public async Task<IActionResult> Area()
        {
            try
            {
                _logger.LogInformation("Area API Called");
                var list = await _customerEngine.GetArea();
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
        /// Invoice Format
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("InvoiceFormat")]

        public async Task<IActionResult> InvoiceFormat()
        {
            try
            {
                _logger.LogInformation("InvoiceFormat API Called");
                var list = await _customerEngine.GetInvoiceFormat();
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

        [HttpGet]
        [Route("ARNo")]
        public async Task<IActionResult> ARNoDetails(long ArNo)
        {
            try
            {
                _logger.LogInformation("ARNoCheck API Called");
                var Value = await _customerEngine.ARNoDetails(ArNo);
                if (Value != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(Value));
                else
                    return this.Ok(_apiResponse.CreateAPI200Response());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return this.BadRequest();
            }

        }
        /// <summary>
        /// Get valid parm values 
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("ValidParmValues")]
        public async Task<IActionResult> GetValidParmValues(string keyword, string search)
        {
                var Value = await _customerEngine.GetValidParmValues(keyword,search);
                if (Value != null)
                    return this.Ok(_apiResponse.CreateAPI200Response(Value));
                else
                    return this.Ok(_apiResponse.CreateAPI200Response());            
        }

        /// <summary>
        /// Get Customer Comments for a Shipto Customer
        /// </summary>
        /// <param name="shipToNo"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("CustomerComments")]
        public async Task<IActionResult> GetCustomerComments(long shipToNo)
        {
            var result = await _customerEngine.GetCustomerComments(shipToNo);
            if (result != null)
                return this.Ok(_apiResponse.CreateAPI200Response(result));
            else
                return this.Ok(_apiResponse.CreateAPI200Response());
        }
        /// <summary>
        /// Insert / Update customer comments for Customers
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CustomerComments")]
        [ClaimAuthorise(ResourceName.Customers, ResourceAtrribute.Null, ResourceType.Create)]
        public async Task<IActionResult> SaveCustomerComments([FromBody] CustomerComments param)
        {
            if (param == null)
                return this.BadRequest("Empty Parameter");

            var result = await _customerEngine.SaveCustomerComments(param);
            if (result)
                return this.Ok(_apiResponse.CreateAPI200Response(result));
            else
                return this.BadRequest(_apiResponse.CreateAPI400Response("Something went wrong"));
        }
    }

}
