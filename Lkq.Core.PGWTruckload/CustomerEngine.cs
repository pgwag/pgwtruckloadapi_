using AutoMapper;
using Lkq.Core.PGWTruckload.Common;
using Lkq.Core.PGWTruckload.Enum;
using Lkq.Core.PGWTruckload.Interfaces;
using Lkq.Data.PGWTruckload.Interfaces;
using Lkq.Models.PGWTruckload;
using Lkq.Utilities.PGWTruckload;
using Lkq.Utilities.PGWTruckload.Interface;
using Lkq.Utilities.PGWTruckload.Paging;
using Lkq.ViewModel.PGWTruckload;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.Extensions.Logging;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;


namespace Lkq.Core.PGWTruckload
{
    public class CustomerEngine : ICustomerEngine
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<CustomerEngine> _logger;
        private readonly IUserService _userService;
        private string _userId;
        private readonly IConvertDate _convertDate;
        private readonly IValidate _validate;
        /// <summary>
        /// CTOR
        /// </summary>
        /// <param name="mapper"></param>
        /// <param name="customerRepository"></param>
        /// <param name="logger"></param>       
        public CustomerEngine(IMapper mapper, ICustomerRepository customerRepository, ILogger<CustomerEngine> logger, IOrderRepository orderRepository, IValidate validate, IUserService userService, IConvertDate convertDate)
        {
            this._customerRepository = customerRepository;
            this._mapper = mapper;
            this._logger = logger;
            this._orderRepository = orderRepository;
            this._userService = userService;
            _userId = _userService.GetLoggedOnUserId().Result;
            this._convertDate = convertDate;
            this._validate = validate;
        }
        public async Task<CustomerViewModel> GetCustomerDetails(long customerId)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            CustomerViewModel customer = new CustomerViewModel();
            if (customerId != 0)
            {
                var custDetails = await _customerRepository.GetCustomerById(customerId);
                customer = _mapper.Map<CustomerViewModel>(custDetails);
            }
            return customer;
        }
        /// <summary>
        /// ViewCustomerDetails -  Customer Informations 
        /// </summary>
        /// <param name="CustomerId"></param>
        /// <returns></returns>
        public async Task<CustomerDetailsViewModel> ViewCustomerDetails(long CustomerId)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            CustomerDetailsViewModel custDetails = new CustomerDetailsViewModel();
            var customerDetails = await _customerRepository.GetCustomerById(CustomerId);
            var shipToCustomerDetails = await _customerRepository.GetShipToCustomer(CustomerId);
            var lstSaleResponsibilityCodes = await _customerRepository.GetParamsByParamName(Constants.VALID_PARMS_SALESRESPONSIBILITYCODE);
            var lstSalesManName = await _customerRepository.GetParamsByParamName(Constants.VALID_PARMS_SDISALESMANNO);

            if (shipToCustomerDetails != null)
            {
                return await ConvertShipToCustomerToCustomerDetailsViewModel(shipToCustomerDetails, lstSaleResponsibilityCodes, lstSalesManName);
            }
            else if (customerDetails != null)
            {
                return await ConvertMasterCustomerToCustomerDetailsViewModel(customerDetails, lstSaleResponsibilityCodes, lstSalesManName);
            }
            return null;
        }
        /// <summary>
        /// Converts MasterCustomer To CustomerDetailsViewModel
        /// </summary>
        /// <param name="customerDetails"></param>
        /// <param name="lstSaleResponsibilityCodes"></param>
        /// <param name="lstSalesManName"></param>
        /// <returns></returns>
        private async Task<CustomerDetailsViewModel> ConvertMasterCustomerToCustomerDetailsViewModel(TlCustomer customerDetails, IEnumerable<ValidParm> lstSaleResponsibilityCodes, IEnumerable<ValidParm> lstSalesManName)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            CustomerDetailsViewModel custDetails = new CustomerDetailsViewModel();
            var shipDetails = await _customerRepository.GetCustomersShiptoListAsync(customerDetails.CustNo);
            //var res = shipDetails.Where(x => x.CustNo == customerDetails.CustNo).FirstOrDefault();
            custDetails = _mapper.Map<CustomerDetailsViewModel>(customerDetails);
            custDetails.SIC = lstSaleResponsibilityCodes.FirstOrDefault(x => x.ParmCd.ToString() == customerDetails.SalesRespCd.ToString())?.ParmDesc;
            custDetails.CustomerType = customerDetails.MasterCustNo == customerDetails.CustNo ? Constants.CUSTOMERTYPE_MASTER : Constants.CUSTOMERTYPE_GENERAL; // If the master cust no does not match the cust no in TL_Customer, then it is a general account.
            custDetails.CompanyCode = Common.Constants.COMPANYCODE;
            custDetails.SalesmanName = lstSalesManName.FirstOrDefault(x => x.ParmCd.ToString() == customerDetails.SalesPersonCd?.ToString())?.ParmDesc;
            custDetails.CODComment = customerDetails.CodComment;
            custDetails.ARCashScreen = customerDetails.ArcashScreenOpt;
            custDetails.FreightAllowancePercentage = customerDetails.FreightAllowance;
            //State
            custDetails.StateName = customerDetails.StateCd == "XX" ? "XX" : _customerRepository.GetStateByCode(customerDetails.StateCd).Result.FirstOrDefault()?.StateNm;
            custDetails.AltStatecode = customerDetails.AltState == "-1" ? "-1" : customerDetails.AltState;
            custDetails.AltStateName = customerDetails.AltState == "-1" ? "XX" : customerDetails.AltState;
            //custDetails.StateNameforTax = Convert.ToString(customerDetails.StateForTax) == "-1" ? "XX" : _customerRepository.GetStateById(Convert.ToInt32(customerDetails.StateForTax)).Result.FirstOrDefault()?.StateNm;
            custDetails.StateforTax = customerDetails.StateForTax == "XX" ? "XX" : _customerRepository.GetStateByCode(customerDetails.StateForTax).Result.FirstOrDefault()?.StateNm; ;
            custDetails.StateforTaxCd = customerDetails.StateForTax;
            custDetails.TaxRateCode = customerDetails.TaxRateCd;
            custDetails.TaxFlag = customerDetails.TaxFlag;
            custDetails.ExemptRateCode = customerDetails.ExemptRateCd;
            custDetails.StartDate = Convert.ToString(customerDetails.StartDt);
            custDetails.MasterCustNo = customerDetails.MasterCustNo;
            custDetails.ProvinceCd = customerDetails.ProvinceCd;
            //CityCd 
            var zipCodes = await _customerRepository.GetCityCdByCityName(custDetails.CityNm);
            if (zipCodes.Count() > 0)
            {
                var cityCd = zipCodes.Distinct().Where(x => x.StateCd == custDetails.StateName).Select(x => new { x.CityCd }).FirstOrDefault();
                custDetails.CityCd = cityCd?.CityCd;
            }
            //Country
            //custDetails.CountryNm
            if (customerDetails.ArNo != null)
            {
                var result = await _customerRepository.GetCustomersAcreDetails((int)customerDetails.ArNo);
                custDetails.CreditLimit = result?.OverallCreditLimit;

            }
            if (custDetails.SIC == Constants.CUSTOMER_SIC_CANADA)
            {
                custDetails.StateforTax = "1";
                custDetails.AltStatecode = "1";

            }
            custDetails.TaxableFlag = customerDetails.TaxFlag;
            custDetails.AltExemptCode = customerDetails.AltExemptCd;
            custDetails.AltTaxCode = customerDetails.AltTaxCd;
            custDetails.ExemptRateCode = customerDetails.ExemptRateCd;
            custDetails.DivissionNumber = Convert.ToString(customerDetails.Division);

            //custDetails.Discount = customerDetails.Discount;
            custDetails.PrintPriceOnAck = MakeYesNoBool(customerDetails.PrintPriceAcknowledge);
            return custDetails;
        }
        /// <summary>
        /// Converts ShipToCustomer To CustomerDetailsViewModel
        /// </summary>
        /// <param name="shipToCustomerDetails"></param>
        /// <param name="lstSaleResponsibilityCodes"></param>
        /// <param name="lstSalesManName"></param>
        /// <returns></returns>
        private async Task<CustomerDetailsViewModel> ConvertShipToCustomerToCustomerDetailsViewModel(TlCustomerShipto shipToCustomerDetails, IEnumerable<ValidParm> lstSaleResponsibilityCodes, IEnumerable<ValidParm> lstSalesManName)
        {
            CustomerDetailsViewModel custDetails = new CustomerDetailsViewModel();
            var masterCustDetails = await _customerRepository.GetCustomerById(shipToCustomerDetails.CustNo);
            //var res = shipDetails.Where(x => x.CustNo == shipToCustomerDetails.CustNo).FirstOrDefault();

            custDetails = _mapper.Map<CustomerDetailsViewModel>(shipToCustomerDetails);
            custDetails.CustNo = shipToCustomerDetails.ShipToNo;
            custDetails.SIC = lstSaleResponsibilityCodes.FirstOrDefault(x => x.ParmCd.ToString() == shipToCustomerDetails.salesRespCd.ToString())?.ParmDesc;
            custDetails.ProvinceCd = shipToCustomerDetails.ProvinceCd;
            custDetails.CustomerType = Constants.CUSTOMERTYPE_SHIPTO;
            custDetails.ArNo = masterCustDetails?.ArNo;
            custDetails.CompanyCode = Common.Constants.COMPANYCODE;  // Hard Coded based on discussion with Monali. 
            custDetails.PartSplitInd = masterCustDetails?.PartSplitInd;
            custDetails.SalesmanName = lstSalesManName.FirstOrDefault(x => x.ParmCd.ToString() == shipToCustomerDetails.SalesPersonCd.ToString())?.ParmDesc;
            custDetails.ARCashScreen = shipToCustomerDetails.ArCashScreenOpt;
            custDetails.FreightAllowancePercentage = Convert.ToDouble(shipToCustomerDetails.FreightAllowance);
            custDetails.StartDate = Convert.ToString(shipToCustomerDetails.InsertDate);
            //State
            custDetails.StateName = shipToCustomerDetails.StateCd == "XX" ? "XX" : _customerRepository.GetStateByCode(shipToCustomerDetails.StateCd).Result.FirstOrDefault()?.StateNm;
            custDetails.AltStatecode = shipToCustomerDetails.AlternateState;
            custDetails.AltStateName = shipToCustomerDetails.AlternateState?.ToString() == "-1" ? "XX" : shipToCustomerDetails.AlternateState;
            //custDetails.StateNameforTax = _customerRepository.GetStateById(Convert.ToInt32(shipToCustomerDetails.StateForTax)).Result.FirstOrDefault()?.StateNm;
            custDetails.StateforTax = shipToCustomerDetails.StateForTax == "XX" ? "XX" : _customerRepository.GetStateByCode(shipToCustomerDetails.StateForTax).Result.FirstOrDefault()?.StateNm; ;
            custDetails.StateforTaxCd = shipToCustomerDetails.StateForTax;
            if (custDetails.SIC == Constants.CUSTOMER_SIC_CANADA)
            {
                custDetails.StateforTax = "1";
                custDetails.AltStatecode = "1";
            }
            if (masterCustDetails?.ArNo != null)
            {
                var result = await _customerRepository.GetCustomersAcreDetails((int)masterCustDetails?.ArNo);
                custDetails.CreditLimit = result?.OverallCreditLimit;
            }
            var zipCodes = await _customerRepository.GetCityCdByCityName(custDetails.CityNm);
            if (zipCodes.Count() > 0)
            {
                var cityCd = zipCodes.Distinct().Where(x => x.StateCd == custDetails.StateName).Select(x => new { x.CityCd }).FirstOrDefault();
                custDetails.CityCd = cityCd?.CityCd;
            }


            custDetails.TaxableFlag = shipToCustomerDetails.TaxFlag;
            custDetails.AltExemptCode = shipToCustomerDetails.AltExemptCd;
            custDetails.AltTaxCode = shipToCustomerDetails.AltTaxCd;
            custDetails.ExemptRateCode = shipToCustomerDetails.ExemptRateCd;
            custDetails.SalesmanNumber = shipToCustomerDetails.SalesPersonCd;
            custDetails.TaxRateCode = shipToCustomerDetails.TaxRateCd;
            custDetails.DivissionNumber = Convert.ToString(shipToCustomerDetails.Division); // Hard Coded after internal discussion 
            custDetails.PrintPriceOnAck = MakeYesNoBool(shipToCustomerDetails.PrintPriceAcknowledge);
            custDetails.Discount = shipToCustomerDetails.DiscountPer;
            return custDetails;
        }
        /// <summary>
        /// Gets Customer History Details 
        /// </summary>
        /// <param name="custId"></param>
        /// <returns></returns>
        public async Task<CustomerHistoryViewModel> ViewCustomerHistoryDetails(long custId)
        {
            CustomerHistoryViewModel custHistoryDetails = new CustomerHistoryViewModel();
            var customerDetails = await _customerRepository.GetCustomerById(custId);
            var shipToCustomerDetails = await _customerRepository.GetShipToCustomer(custId);


            if (shipToCustomerDetails != null)
            {
                custHistoryDetails.AllowSubstitutions = shipToCustomerDetails.AllowSubstitutions == null ? null : shipToCustomerDetails.AllowSubstitutions == "Y" ? true : false;
                custHistoryDetails.NoPastDueCheck = shipToCustomerDetails.NoPastDueChk;
                custHistoryDetails.SLC = shipToCustomerDetails.SLC == "Y" ? true : false;
                if (shipToCustomerDetails.FaxPhoneNo != null)
                    custHistoryDetails.FaxNumber = shipToCustomerDetails.FaxPhoneNo;
                else
                    custHistoryDetails.FaxNumber = 0;
                custHistoryDetails.MandotoryNotes = shipToCustomerDetails.MandatoryNotes == null ? null : shipToCustomerDetails.MandatoryNotes == "Y" ? true : false;
                custHistoryDetails.Keyword = shipToCustomerDetails.OldShipToNo;

            }
            else if (customerDetails != null)
            {
                custHistoryDetails.AllowSubstitutions = customerDetails.AllowSubstitutions == null ? null : customerDetails.AllowSubstitutions == "Y" ? true : false;
                custHistoryDetails.NoPastDueCheck = customerDetails.NoPastDueChk;
                custHistoryDetails.SLC = customerDetails.Slc == "Y" ? true : false;
                if (customerDetails.FaxPhoneNo != null)
                    custHistoryDetails.FaxNumber = customerDetails.FaxPhoneNo;
                else
                    custHistoryDetails.FaxNumber = 0;
                custHistoryDetails.MandotoryNotes = customerDetails.MandatoryNotes == null ? null : customerDetails.MandatoryNotes == "Y" ? true : false;
                custHistoryDetails.Keyword = customerDetails.OldCustNo;
            }
            else
            { return null; }
            return custHistoryDetails;
        }
        /// <summary>
        /// Gets List of ShipTo Customers for a Customer id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<CustomerShipToViewModel>> GetCustomerShiptoDetails(int id)
        {
            List<CustomerShipToViewModel> objCustomerShipViewModel = new List<CustomerShipToViewModel>();
            CustomerShipToViewModel objCustomerShip;
            try
            {
                var model = await _customerRepository.GetCustomersShiptoListAsync(id);
                if (model != null)
                {
                    foreach (var item in model)
                    {
                        objCustomerShip = new CustomerShipToViewModel();
                        objCustomerShip.ShipToNo = item.ShipToNo;
                        objCustomerShip.CustNo = item.CustNo;
                        objCustomerShip.OldShipToNo = item.OldShipToNo;
                        objCustomerShip.CustNm = item.CustNm;
                        objCustomerShip.Addr1 = item.Addr1;
                        // objCustomerShip.SalesTaxCd = item.SalesTaxCd;
                        objCustomerShip.TaxExemptInd = item.TaxExemptInd;
                        objCustomerShip.SalesPersonCd = item.SalesPersonCd;
                        objCustomerShipViewModel.Add(objCustomerShip);
                    }
                    //objCustomerShipViewModel = _mapper.Map<List<CustomerShipToViewModel>>(model);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return objCustomerShipViewModel;
        }
        /// <summary>
        /// /// Get Customer Summary for Viewing Data on the Grid , by Customer Number
        /// </summary
        /// <param name="customerId"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageNumber"></param>
        /// <param name="sortOrder"></param>
        /// <param name="sortColumn"></param>
        /// <returns></returns>
        public async Task<CustomerSummary> GetCustomerSummaryById(long customerId, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn, CustomerSummaryItem filters, bool onlyActive)
        {
            // re-write code after demo to return a single item  (or List which contains a single item)
            CustomerSummary objSummary = new CustomerSummary();
            List<CustomerSummaryItem> lstCustomerSummary = new List<CustomerSummaryItem>();
            var customer = await _customerRepository.GetCustomerById(customerId);
            var shiptoCustomer = await _customerRepository.GetShipToCustomer(customerId);
            if (onlyActive == true)
            {
                customer = customer?.ActiveInd == Constants.ACTIVE_IND_Y ? customer : null;
                shiptoCustomer = shiptoCustomer?.ActiveInd == Constants.ACTIVE_IND_Y ? shiptoCustomer : null;
            }
            var lstSaleResponsibilityCodes = await _customerRepository.GetParamsByParamName(Constants.VALID_PARMS_SALESRESPONSIBILITYCODE);

            if (customer != null)
            {
                CustomerSummaryItem customerSummaryItem = new CustomerSummaryItem()
                {
                    Number = customer.CustNo,
                    Name = customer.CustNm,
                    Address = customer.Addr1,
                    City = customer.CityNm,
                    CustomerType = customer.MasterCustNo == customer.CustNo ? Constants.CUSTOMERTYPE_MASTER : Constants.CUSTOMERTYPE_GENERAL,
                    SICCode = lstSaleResponsibilityCodes.Where(x => x.ParmCd.ToString() == customer.SalesRespCd.ToString()).FirstOrDefault()?.ParmDesc,
                    Keyword = customer.OldCustNo,
                    ActiveInd = customer.ActiveInd
                };
                lstCustomerSummary.Add(customerSummaryItem);
            }
            else if (shiptoCustomer != null)
            {
                var masterCustomer = await _customerRepository.GetCustomerById(shiptoCustomer.CustNo);
                CustomerSummaryItem customerSummaryItem = new CustomerSummaryItem()
                {
                    Number = shiptoCustomer.ShipToNo,
                    Name = shiptoCustomer.CustNm,
                    Address = shiptoCustomer.Addr1,
                    City = shiptoCustomer.CityNm,
                    CustomerType = Constants.CUSTOMERTYPE_SHIPTO,
                    SICCode = lstSaleResponsibilityCodes.Where(x => x.ParmCd.ToString() == shiptoCustomer.salesRespCd.ToString()).FirstOrDefault()?.ParmDesc,
                    Keyword = shiptoCustomer.OldShipToNo,
                    ActiveInd = shiptoCustomer.ActiveInd
                };
                lstCustomerSummary.Add(customerSummaryItem);
            }
            lstCustomerSummary = lstCustomerSummary.Where(x => (x.Keyword != null && filters.Keyword != null && x.Keyword.ToUpper().Contains(filters.Keyword.ToUpper())) || filters.Keyword == null)
                                               .Where(x => (x.Address != null && filters.Address != null && x.Address.ToUpper().Contains(filters.Address.ToUpper())) || filters.Address == null)
                                               .Where(x => (x.City != null && filters.City != null && x.City.ToUpper().Contains(filters.City.ToUpper())) || filters.City == null)
                                               .Where(x => (x.ClosedOrderCount == filters.ClosedOrderCount) || filters.ClosedOrderCount == null)
                                               .Where(x => (x.CustomerType != null && filters.CustomerType != null && x.CustomerType.ToUpper().Contains(filters.CustomerType.ToUpper())) || filters.CustomerType == null)
                                               .Where(x => (x.Name != null && filters.Name != null && x.Name.ToUpper().Contains(filters.Name.ToUpper())) || filters.Name == null)
                                               .Where(x => (x.Number == filters.Number) || filters.Number == 0)
                                               .Where(x => (x.OpenOrderCount) == filters.OpenOrderCount || filters.OpenOrderCount == null)
                                               .Where(x => (x.SICCode != null && filters.SICCode != null && x.SICCode.ToUpper().Contains(filters.SICCode.ToUpper())) || filters.SICCode == null)
                                               .ToList();


            var orderByProperty = typeof(CustomerSummaryItem).GetProperty(sortColumn);
            var pagedData = PagedList<CustomerSummaryItem>.ToPagedList(lstCustomerSummary, pageNumber,
                pageSize, sortOrder, x => orderByProperty.GetValue(x));



            foreach (CustomerSummaryItem item in pagedData)
            {
                var orders = item.CustomerType == Common.Constants.CUSTOMERTYPE_MASTER ? await _customerRepository.GetCustomerOrderByCustomerIdAsync(item.Number) : await _customerRepository.GetCustomerOrderByShipToIdAsync(item.Number); ;
                var historicOrders = item.CustomerType == Common.Constants.CUSTOMERTYPE_MASTER ? await _customerRepository.GetCustomerOrderHistoryByCustomerId(item.Number) : await _customerRepository.GetCustomerOrderHistoryByShipToId(item.Number);
                item.ClosedOrderCount = item.CustomerType == Common.Constants.CUSTOMERTYPE_MASTER ? historicOrders.Where(y => y.CustNo == item.Number).Count() : historicOrders.Where(y => y.ShipToNo == item.Number).Count();
                item.OpenOrderCount = item.CustomerType == Common.Constants.CUSTOMERTYPE_MASTER ? orders.Where(y => y.CustNo == item.Number).Count() : orders.Where(y => y.ShipToNo == item.Number).Count();
            }

            PagingMetadata pagingMetadata = new PagingMetadata()
            {
                CurrentPage = pagedData.CurrentPage,
                HasNext = pagedData.HasNext,
                HasPrevious = pagedData.HasPrevious,
                PageSize = pagedData.PageSize,
                TotalCount = pagedData.TotalCount,
                TotalPages = pagedData.TotalPages
            };
            objSummary.customerList = pagedData;
            objSummary.pagingMetaData = pagingMetadata;
            return objSummary;



        }
        /// <summary>
        /// Get Customer Summary for Viewing Data on the Grid , by Keyword
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageNumber"></param>
        /// <param name="sortOrder"></param>
        /// <param name="sortColumn"></param>
        /// <returns></returns>
        public async Task<CustomerSummary> GetCustomerSummaryByKeyword(string keyword, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn, CustomerSummaryItem filters, bool onlyActive)
        {

            CustomerSummary objSummary = new CustomerSummary();
            List<CustomerSummaryItem> lstCustomerSummary = new List<CustomerSummaryItem>();
            var customers = await _customerRepository.GetCustomersByKeyword(keyword);

            var shipToCustomers = await _customerRepository.GetCustomersShiptoListAsync(keyword);
            if (onlyActive == true)
            {
                customers = customers?.Where(x => x.ActiveInd == Constants.ACTIVE_IND_Y);
                shipToCustomers = shipToCustomers?.Where(x => x.ActiveInd == Constants.ACTIVE_IND_Y);
            }
            var custIds = customers.Select(x => x.CustNo);
            var shipToIds = shipToCustomers.Select(x => x.ShipToNo);
            var lstSaleResponsibilityCodes = await _customerRepository.GetParamsByParamName(Constants.VALID_PARMS_SALESRESPONSIBILITYCODE);

            var lstOrders = await _customerRepository.GetOrdersByShipToNo(shipToIds.ToList());

            var lstClosedOrders = await _orderRepository.GetClosedOrdersByShipToNos(shipToIds.ToList());

            var customerSummaryItems = customers.GroupJoin(lstOrders, Cust => Cust.CustNo, Order => Order.CustNo, (Cust, Order) =>
            new
            {
                customer = Cust,
                openOrderCount = Order.Count()
            }).GroupJoin(lstClosedOrders, Cust => Cust.customer.CustNo, HistOrders => HistOrders.CustNo, (Cust, HistOrders) =>
                 new CustomerSummaryItem()
                 {
                     Number = Cust.customer.CustNo,
                     Name = Cust.customer.CustNm,
                     Address = Cust.customer.Addr1,
                     City = Cust.customer.CityNm,
                     CustomerType = Cust.customer.MasterCustNo == Cust.customer.CustNo ? Constants.CUSTOMERTYPE_MASTER : Constants.CUSTOMERTYPE_GENERAL,
                     SICCode = lstSaleResponsibilityCodes.Where(y => y.ParmCd.ToString() == Cust.customer.SalesRespCd.ToString()).FirstOrDefault()?.ParmDesc,
                     Keyword = Cust.customer.OldCustNo,
                     OpenOrderCount = Cust.openOrderCount,
                     ActiveInd = Cust.customer.ActiveInd,
                     ClosedOrderCount = HistOrders.Count()
                 }).Union(
                    (shipToCustomers.GroupJoin(lstOrders, Cust => Cust.ShipToNo, Order => Order.ShipToNo, (Cust, Order) =>
                      new
                      {
                          shipTocustomer = Cust,
                          openOrderCount = Order.Count()
                      }).GroupJoin(lstClosedOrders, shipTocustomer => shipTocustomer.shipTocustomer.ShipToNo, HistOrders => (long)HistOrders.ShipToNo, (Cust, HistOrders) =>
                           new CustomerSummaryItem()
                           {
                               Number = Cust.shipTocustomer.ShipToNo,
                               Name = Cust.shipTocustomer.CustNm,
                               Address = Cust.shipTocustomer.Addr1,
                               City = Cust.shipTocustomer.CityNm,
                               CustomerType = Constants.CUSTOMERTYPE_SHIPTO,
                               SICCode = lstSaleResponsibilityCodes.Where(y => y.ParmCd.ToString() == Cust.shipTocustomer.salesRespCd.ToString()).FirstOrDefault()?.ParmDesc,
                               Keyword = Cust.shipTocustomer.OldShipToNo,
                               OpenOrderCount = Cust.openOrderCount,
                               ActiveInd = Cust.shipTocustomer.ActiveInd,
                               ClosedOrderCount = HistOrders.Count()
                           }))
                );

            lstCustomerSummary = customerSummaryItems.Where(x => (x.Keyword != null && filters.Keyword != null && x.Keyword.ToUpper().Contains(filters.Keyword.ToUpper())) || filters.Keyword == null)
                                                 .Where(x => (x.Address != null && filters.Address != null && x.Address.ToUpper().Contains(filters.Address.ToUpper())) || filters.Address == null)
                                                 .Where(x => (x.City != null && filters.City != null && x.City.ToUpper().Contains(filters.City.ToUpper())) || filters.City == null)
                                                 .Where(x => (x.ClosedOrderCount == filters.ClosedOrderCount) || filters.ClosedOrderCount == null)
                                                 .Where(x => (x.CustomerType != null && filters.CustomerType != null && x.CustomerType.ToUpper().Contains(filters.CustomerType.ToUpper())) || filters.CustomerType == null)
                                                 .Where(x => (x.Name != null && filters.Name != null && x.Name.ToUpper().Contains(filters.Name.ToUpper())) || filters.Name == null)
                                                 .Where(x => (x.Number == filters.Number) || filters.Number == 0)
                                                 .Where(x => (x.OpenOrderCount) == filters.OpenOrderCount || filters.OpenOrderCount == null)
                                                 .Where(x => (x.SICCode != null && filters.SICCode != null && x.SICCode.ToUpper().Contains(filters.SICCode.ToUpper())) || filters.SICCode == null)
                                                 .ToList();


            var orderByProperty = typeof(CustomerSummaryItem).GetProperty(sortColumn);
            var pagedData = PagedList<CustomerSummaryItem>.ToPagedList(lstCustomerSummary, pageNumber,
                pageSize, sortOrder, x => orderByProperty.GetValue(x));

            PagingMetadata pagingMetadata = new PagingMetadata()
            {
                CurrentPage = pagedData.CurrentPage,
                HasNext = pagedData.HasNext,
                HasPrevious = pagedData.HasPrevious,
                PageSize = pagedData.PageSize,
                TotalCount = pagedData.TotalCount,
                TotalPages = pagedData.TotalPages
            };
            objSummary.customerList = pagedData;
            objSummary.pagingMetaData = pagingMetadata;
            return objSummary;
        }
        /// <summary>
        /// Returns Yes / No for "Y" / "N"
        /// </summary>
        /// <param name="inputValue"></param>
        /// <returns></returns>
        private bool MakeYesNoBool(string inputValue)
        {
            return inputValue == "Y" ? true : false;
        }
        private string MakeYesNoString(string inputValue)
        {
            return inputValue == "Y" ? "Yes" : "No";
        }
        /// <summary>
        /// Gets Spares for a single Customer Id 
        /// </summary>
        /// <param name="customerId"></param>
        /// <returns></returns>
        public async Task<SparesViewModel> GetSpares(long customerId)
        {
            /*SparesViewModel objCustomerViewModel = new SparesViewModel();*/

            var customerModel = await _customerRepository.GetCustomerById(customerId);
            //var shipModel = await _customerRepository.GetCustomersShiptoListAsync(customerId);            
            var shipModel = await _customerRepository.GetShipToCustomersById(customerId);
            //var shipRespon = shipModel?.Where(x => x.OldShipToNo == customerModel.OldCustNo).FirstOrDefault();
            var leadTimes = await _customerRepository.GetParamsByParamName(Constants.VALID_PARMS_ORDER_LEAD_TIME);

            if (customerModel != null)
            {
                SparesViewModel objCustomerViewModel = new SparesViewModel();
                objCustomerViewModel.OrderTypeCd = customerModel.OrderTypeCd;
                objCustomerViewModel.BusAnalystUserIdNo = customerModel.BusAnalystUserIdNo;
                objCustomerViewModel.BillToNo = customerModel.CustNo.ToString();
                objCustomerViewModel.PalletRoundingInd = customerModel.PalletRounding == "Y" ? true : false;
                objCustomerViewModel.InterchgInd = customerModel.InterchgInd == null ? null : customerModel.InterchgInd == "Y" ? true : false;
                objCustomerViewModel.FullSteelRackInd = customerModel.FullSteelRackInd + customerModel.RepackSteelRackInd;
                objCustomerViewModel.LeadTmCd = customerModel.LeadTime;
                objCustomerViewModel.MaxPalletsQty = customerModel.MaxPalletsQty;
                objCustomerViewModel.MaxWeight = customerModel.MaxWeight;
                if (customerModel.LeadTime != null)
                    objCustomerViewModel.LeadTmName = leadTimes.Where(x => x.ParmCd == customerModel.LeadTime.ToString())?.FirstOrDefault()?.ParmDesc;
                objCustomerViewModel.InvoiceByPO = customerModel.InvoiceByPoInd == null ? null : customerModel.InvoiceByPoInd == "Y" ? true : false;
                return objCustomerViewModel;
            }
            else if (shipModel != null)
            {
                var customer = await _customerRepository.GetCustomerById(shipModel.CustNo);
                //var objCustomerViewModel = _mapper.Map<SparesViewModel>(shipModel);
                SparesViewModel objCustomerViewModel = new SparesViewModel();
                objCustomerViewModel.PalletRoundingInd = MakeYesNoBool(shipModel.PalletRoundingInd?.ToUpper());
                objCustomerViewModel.InterchgInd = shipModel.InterchgInd == null ? null : shipModel.InterchgInd == "Y" ? true : false;
                objCustomerViewModel.FullSteelRackInd = shipModel.FullSteelRackInd + shipModel.RepackSteelRackInd;
                objCustomerViewModel.BillToNo = shipModel.BillToNo.ToString();
                objCustomerViewModel.BusAnalystUserIdNo = shipModel?.BusAnalystUserIdNo; //New column need to add on DB
                objCustomerViewModel.OrderTypeCd = shipModel?.OrderTypeCd;
                objCustomerViewModel.MaxPalletsQty = shipModel.MaxPalletQty;
                objCustomerViewModel.MaxWeight = shipModel.MaxWgtQty;
                objCustomerViewModel.LeadTmCd = shipModel.LeadTmCd;
                objCustomerViewModel.CustomerCategory = shipModel.CustomerCategory;
                objCustomerViewModel.InvoiceByPO = shipModel.InvoiceByPoInd == null ? null : shipModel.InvoiceByPoInd == "Y" ? true : false;
                if (shipModel.LeadTmCd != null)
                    objCustomerViewModel.LeadTmName = leadTimes.Where(x => x.ParmCd == shipModel.LeadTmCd.ToString())?.FirstOrDefault()?.ParmDesc;
                return objCustomerViewModel;
            }

            return null;
        }
        /// <summary>
        /// Get the Profile Information for the Customer    
        /// </summary>
        /// <param name="CustomerId"></param>
        /// <returns></returns>
        public async Task<CustomerProfileViewModel> ViewCustomerProfile(long CustomerId)
        {
            //CustomerProfileViewModel custProfile ;
            var customerDetails = await _customerRepository.GetCustomerById(CustomerId);
            var shipToCustomerDetails = await _customerRepository.GetShipToCustomer(CustomerId);
            var lstSaleResponsibilityCodes = await _customerRepository.GetParamsByParamName(Constants.VALID_PARMS_SALESRESPONSIBILITYCODE);
            var lstSalesManName = await _customerRepository.GetParamsByParamName(Constants.VALID_PARMS_SDISALESMANNO);
            var lstCustomerTypes = await _customerRepository.GetParamsByParamName(Constants.VALID_PARMS_CUSTOMERTYPE);
            string custTyperesult = string.Empty;
            if (lstCustomerTypes != null)
            {
                custTyperesult = lstCustomerTypes.Where(x => x.ParmCd == customerDetails?.ArgCustTypeCd).Select(o => o.ParmDesc).FirstOrDefault();
            }
            if (shipToCustomerDetails != null)
            {
                return await ConvertShipToCustomerToCustomerProfileViewModel(shipToCustomerDetails, lstSaleResponsibilityCodes, lstSalesManName);
            }
            else if (customerDetails != null)
            {
                return await ConvertMasterCustomerToCustomerProfileViewModel(customerDetails, lstSaleResponsibilityCodes, lstSalesManName, custTyperesult);
            }
            return null;
        }
        /// <summary>
        /// Converts Data model TL Customer To View Model CustomerProfile
        /// </summary>
        /// <param name="customerProfile"></param>
        /// <param name="lstSaleResponsibilityCodes"></param>
        /// <param name="lstSalesManName"></param>
        /// <returns></returns>
        private async Task<CustomerProfileViewModel> ConvertMasterCustomerToCustomerProfileViewModel(TlCustomer customerProfile, IEnumerable<ValidParm> lstSaleResponsibilityCodes, IEnumerable<ValidParm> lstSalesManName, string cusType)
        {
            CustomerProfileViewModel custDetails = new CustomerProfileViewModel();
            var shipDetails = await _customerRepository.GetCustomersShiptoListAsync(customerProfile.CustNo);
            var res = shipDetails.Where(x => x.CustNo == customerProfile.CustNo).FirstOrDefault();


            custDetails = _mapper.Map<CustomerProfileViewModel>(customerProfile);

            if (customerProfile.ArNo != null)
            {
                var result = await _customerRepository.GetCustomersAcreDetails((int)customerProfile.ArNo);
                custDetails.CreditMgrNm = result?.CreditMgrNm ?? customerProfile.CreditMgrNm;
                custDetails.BillingTerms = result?.CbPaymtTermsCd ?? customerProfile.BillingTerms;
                custDetails.CreditLimit = result?.OverallCreditLimit ?? customerProfile.Credit_Limit;
            }
            else
            {
                custDetails.CreditMgrNm = customerProfile.CreditMgrNm;
                custDetails.BillingTerms = customerProfile.BillingTerms;
                custDetails.CreditLimit = customerProfile.Credit_Limit;
            }

            custDetails.IntlFax = customerProfile.IntlFax; // New Column to be created
            custDetails.IntlPhoneNo = customerProfile.IntlPhone;
            custDetails.RegionCd = customerProfile.ArgGeoZone;
            custDetails.ArgGeoZone = _customerRepository.GetAreaGeoZoneByRegionId(customerProfile.ArgGeoZone).Result.ToList().FirstOrDefault()?.RegionName;
            custDetails.AreaCd = customerProfile.ArgGeoArea;// New Column to be created           
            custDetails.ArgGeoArea = _customerRepository.GetAreaGeoAreaByRegionId(customerProfile.ArgGeoArea).Result.ToList().FirstOrDefault()?.AreaName;// New Column to be created
            custDetails.InvoiceCd = customerProfile.InvoiceFormatCd;
            custDetails.InvoiceFormatCd = _customerRepository.GetInvoiceFormatByparmCd(customerProfile.InvoiceFormatCd, Constants.VALID_PARMS_TL_INVOICE_FORMAT_CD).Result.ToList().FirstOrDefault()?.ParmDesc; // New Column to be created
            if (customerProfile.BranchGeoArea != "null")
            {
                custDetails.LocNo = customerProfile.BranchGeoArea;
                custDetails.BranchGeoArea = _customerRepository.GetBranchGeoAreaByAreaNo(Convert.ToInt32(customerProfile.BranchGeoArea)).Result.FirstOrDefault()?.LocName; // New Column to be created
            }
            custDetails.CreditRatingCd = customerProfile.CreditRatingCd; // New Column to be created            
            custDetails.TopsCodes = customerProfile.TopsCode; // New Column to be created
            custDetails.alternateContact = customerProfile.AltContact;// New Column to be created
            custDetails.AddtionalFax = customerProfile.AltFax; // New Column to be created
            custDetails.AddtionalIntlFax = customerProfile.AltIntlFax; // New Column to be created
            custDetails.AddtionalPhoneNo = customerProfile.AltPhoneNo; // New Column to be created
            custDetails.AddtionalEmailAddr = customerProfile.AltEmailAddr; // New Column to be created
            custDetails.AddtionalIntlPhoneNo = customerProfile.AltIntlPhone; // New Column to be created
            if (!string.IsNullOrEmpty(customerProfile.InforBpNo))
                custDetails.InforBpNo = customerProfile.InforBpNo; // New Column to be created
            if (!string.IsNullOrEmpty(customerProfile.InforAddrNo))
                custDetails.InforAddrNo = customerProfile.InforAddrNo; // New Column to be created

            return custDetails;
        }
        /// <summary>
        /// Converts Data model TLCustomerShipTo To View Model CustomerProfile
        /// </summary>
        /// <param name="shipToCustomerProfile"></param>
        /// <param name="lstSaleResponsibilityCodes"></param>
        /// <param name="lstSalesManName"></param>
        /// <returns></returns>
        private async Task<CustomerProfileViewModel> ConvertShipToCustomerToCustomerProfileViewModel(TlCustomerShipto shipToCustomerProfile, IEnumerable<ValidParm> lstSaleResponsibilityCodes, IEnumerable<ValidParm> lstSalesManName)
        {
            CustomerProfileViewModel custDetails = new CustomerProfileViewModel();
            var masterCustDetails = await _customerRepository.GetCustomerById(shipToCustomerProfile.CustNo);
            var exportInfo = await _customerRepository.GetCustomersExportDetails(shipToCustomerProfile.ShipToNo);
            var custType = lstSaleResponsibilityCodes.Where(x => x.ParmCd.ToString() == shipToCustomerProfile.salesRespCd.ToString()).FirstOrDefault()?.ParmDesc;

            custDetails = _mapper.Map<CustomerProfileViewModel>(shipToCustomerProfile);

            if (custType == "EXPORT")
            {
                custDetails.AddressType = exportInfo?.AddressType;
                custDetails = _mapper.Map<CustomerProfileViewModel>(exportInfo);
                custDetails.PrimaryLocNo = shipToCustomerProfile.PrimaryLocNo;
            }

            if (masterCustDetails != null && masterCustDetails.ArNo != null)
            {
                var result = await _customerRepository.GetCustomersAcreDetails((int)masterCustDetails.ArNo);
                custDetails.BillingTerms = result?.CbPaymtTermsCd ?? masterCustDetails.BillingTerms;
                custDetails.CreditMgrNm = result?.CreditMgrNm ?? masterCustDetails.CreditMgrNm;
                custDetails.CreditLimit = result?.OverallCreditLimit ?? masterCustDetails.Credit_Limit;

            }
            else if (masterCustDetails != null)
            {
                custDetails.CreditMgrNm = masterCustDetails.CreditMgrNm;
                custDetails.BillingTerms = masterCustDetails.BillingTerms;
                custDetails.CreditLimit = masterCustDetails.Credit_Limit;
            }

            custDetails.StateName = _customerRepository.GetStateByCode(custDetails.StateCd).Result.FirstOrDefault()?.StateNm;
            custDetails.CountryCd = _customerRepository.GetCountryByName(custDetails.CountryNm).Result.FirstOrDefault()?.CountryId.ToString();
            custDetails.IntlFax = shipToCustomerProfile.IntlFax; // New Column to be created
            custDetails.RegionCd = shipToCustomerProfile.ArgGeoZone;
            custDetails.ArgGeoZone = _customerRepository.GetAreaGeoZoneByRegionId(shipToCustomerProfile.ArgGeoZone).Result.ToList().FirstOrDefault()?.RegionName;  // New Column to be created            
            custDetails.AreaCd = shipToCustomerProfile.ArgGeoArea;
            custDetails.ArgGeoArea = _customerRepository.GetAreaGeoAreaByRegionId(shipToCustomerProfile.ArgGeoArea).Result.ToList().FirstOrDefault()?.AreaName;// New Column to be created
            custDetails.InvoiceCd = shipToCustomerProfile.InvoiceFormatCd;
            custDetails.InvoiceFormatCd = _customerRepository.GetInvoiceFormatByparmCd(shipToCustomerProfile.InvoiceFormatCd, Constants.VALID_PARMS_TL_INVOICE_FORMAT_CD).Result.ToList().FirstOrDefault()?.ParmDesc; // New Column to be created
            if (shipToCustomerProfile.BranchGeoArea != "null")
            {
                custDetails.LocNo = shipToCustomerProfile.BranchGeoArea;
                custDetails.BranchGeoArea = _customerRepository.GetBranchGeoAreaByAreaNo(Convert.ToInt32(shipToCustomerProfile.BranchGeoArea)).Result.FirstOrDefault()?.LocName; // New Column to be created
            }
            custDetails.CreditRatingCd = shipToCustomerProfile.CreditRating; // New Column to be created
            custDetails.IntlPhoneNo = shipToCustomerProfile.IntlPhone;
            custDetails.PhoneNo = shipToCustomerProfile.PhoneNo;
            custDetails.EmailAddr = shipToCustomerProfile.EmailAddr;

            custDetails.TopsCodes = shipToCustomerProfile.TopsCode; // New Column to be created
            custDetails.ContainerType = exportInfo?.ContainerType; // New Column to be created
            custDetails.FreightPayment = exportInfo?.FreightPayment; // New Column to be created
            custDetails.IntIncoterm = exportInfo?.IntIncoterm; // New Column to be created
            custDetails.IntIncotermDescription = exportInfo?.IntIncotermDesc; // New Column to be created
            custDetails.FinalIncoterm = exportInfo?.FinalIncoterm; // New Column to be created
            custDetails.FinalIncotermDescription = exportInfo?.FinalIncotermDesc; // New Column to be created
            custDetails.Contact = shipToCustomerProfile.Contact;
            custDetails.CsrInits = shipToCustomerProfile.CsrInits;

            custDetails.alternateContact = shipToCustomerProfile.AltContact;// New Column to be created
            custDetails.AddtionalFax = shipToCustomerProfile.AltFax; // New Column to be created
            custDetails.AddtionalIntlFax = shipToCustomerProfile.AltIntlFax; // New Column to be created
            custDetails.AddtionalPhoneNo = shipToCustomerProfile.AltPhoneNo; // New Column to be created
            custDetails.AddtionalIntlPhoneNo = shipToCustomerProfile.AltIntlPhone; // New Column to be created
            custDetails.AddtionalEmailAddr = shipToCustomerProfile.AltEmailAddr; // New Column to be created
            if (!string.IsNullOrEmpty(shipToCustomerProfile.InforBpNo))
                custDetails.InforBpNo = shipToCustomerProfile.InforBpNo;
            if (!string.IsNullOrEmpty(shipToCustomerProfile.InforAddrNo))
                custDetails.InforAddrNo = shipToCustomerProfile.InforAddrNo;

            return custDetails;
        }
        /// <summary>
        /// Search for ship To customers for a master customer along with ship To Id
        /// </summary>
        /// <param name="masterCustomerId"></param>
        /// <param name="shipTOcustomerId"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageNumber"></param>
        /// <param name="sortOrder"></param>
        /// <param name="sortColumn"></param>
        /// <returns></returns>
        public async Task<CustomerSummary> GetShipToSummary(long masterCustomerId, long shipTOcustomerId, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn, CustomerSummaryItem filters)
        {
            CustomerSummary objSummary = new CustomerSummary();
            List<CustomerSummaryItem> lstCustomerSummary = new List<CustomerSummaryItem>();
            var shipToCustomers = await _customerRepository.GetShipToCustomer(masterCustomerId, shipTOcustomerId);
            var generalCustomer = await _customerRepository.GetGeneralCustomerByMasterCustomerId(masterCustomerId, shipTOcustomerId);
            var shipToIds = shipToCustomers.Select(x => x.ShipToNo);
            var lstOrders = await _customerRepository.GetOrdersByShipToNo(shipToIds.ToList());
            var lstClosedOrders = await _orderRepository.GetClosedOrdersByShipToNos(shipToIds.ToList());
            var lstSaleResponsibilityCodes = await _customerRepository.GetParamsByParamName(Constants.VALID_PARMS_SALESRESPONSIBILITYCODE);
            var customerSummaryItems = generalCustomer.GroupJoin(lstOrders, Cust => Cust.CustNo, Order => Order.CustNo, (Cust, Order) =>
            new
            {
                customer = Cust,
                openOrderCount = Order.Count()
            }).GroupJoin(lstClosedOrders, Cust => Cust.customer.CustNo, HistOrders => HistOrders.CustNo, (Cust, HistOrders) =>
                 new CustomerSummaryItem()
                 {
                     Number = Cust.customer.CustNo,
                     Name = Cust.customer.CustNm,
                     Address = Cust.customer.Addr1,
                     City = Cust.customer.CityNm,
                     CustomerType = Cust.customer.MasterCustNo == Cust.customer.CustNo ? Constants.CUSTOMERTYPE_MASTER : Constants.CUSTOMERTYPE_GENERAL,
                     SICCode = lstSaleResponsibilityCodes.Where(y => y.ParmCd.ToString() == Cust.customer.SalesRespCd.ToString()).FirstOrDefault()?.ParmDesc,
                     Keyword = Cust.customer.OldCustNo,
                     OpenOrderCount = Cust.openOrderCount,
                     ClosedOrderCount = HistOrders.Count(),
                     ActiveInd = Cust.customer.ActiveInd
                 }).Union(
                    (shipToCustomers.GroupJoin(lstOrders, Cust => Cust.ShipToNo, Order => Order.ShipToNo, (Cust, Order) =>
                      new
                      {
                          shipTocustomer = Cust,
                          openOrderCount = Order.Count()
                      }).GroupJoin(lstClosedOrders, shipTocustomer => shipTocustomer.shipTocustomer.ShipToNo, HistOrders => (long)HistOrders.ShipToNo, (Cust, HistOrders) =>
                           new CustomerSummaryItem()
                           {
                               Number = Cust.shipTocustomer.ShipToNo,
                               Name = Cust.shipTocustomer.CustNm,
                               Address = Cust.shipTocustomer.Addr1,
                               City = Cust.shipTocustomer.CityNm,
                               CustomerType = Constants.CUSTOMERTYPE_SHIPTO,
                               SICCode = lstSaleResponsibilityCodes.Where(y => y.ParmCd.ToString() == Cust.shipTocustomer.salesRespCd.ToString()).FirstOrDefault()?.ParmDesc,
                               Keyword = Cust.shipTocustomer.OldShipToNo,
                               OpenOrderCount = Cust.openOrderCount,
                               ClosedOrderCount = HistOrders.Count(),
                               ActiveInd = Cust.shipTocustomer.ActiveInd
                           }))
                );

            lstCustomerSummary = customerSummaryItems.Where(x => (x.Keyword != null && filters.Keyword != null && x.Keyword.ToUpper().Contains(filters.Keyword.ToUpper())) || filters.Keyword == null)
                                              .Where(x => (x.Address != null && filters.Address != null && x.Address.ToUpper().Contains(filters.Address.ToUpper())) || filters.Address == null)
                                              .Where(x => (x.City != null && filters.City != null && x.City.ToUpper().Contains(filters.City.ToUpper())) || filters.City == null)
                                              .Where(x => (x.ClosedOrderCount == filters.ClosedOrderCount) || filters.ClosedOrderCount == null)
                                              .Where(x => (x.CustomerType != null && filters.CustomerType != null && x.CustomerType.ToUpper().Contains(filters.CustomerType.ToUpper())) || filters.CustomerType == null)
                                              .Where(x => (x.Name != null && filters.Name != null && x.Name.ToUpper().Contains(filters.Name.ToUpper())) || filters.Name == null)
                                              .Where(x => (x.Number == filters.Number) || filters.Number == 0)
                                              .Where(x => (x.OpenOrderCount) == filters.OpenOrderCount || filters.OpenOrderCount == null)
                                              .Where(x => (x.SICCode != null && filters.SICCode != null && x.SICCode.ToUpper().Contains(filters.SICCode.ToUpper())) || filters.SICCode == null)
                                              .ToList();


            var orderByProperty = typeof(CustomerSummaryItem).GetProperty(sortColumn);
            var pagedData = PagedList<CustomerSummaryItem>.ToPagedList(lstCustomerSummary, pageNumber,
                pageSize, sortOrder, x => orderByProperty.GetValue(x));
            if (pagedData.Count() > 0)
            {
                PagingMetadata pagingMetadata = new PagingMetadata()
                {
                    CurrentPage = pagedData.CurrentPage,
                    HasNext = pagedData.HasNext,
                    HasPrevious = pagedData.HasPrevious,
                    PageSize = pagedData.PageSize,
                    TotalCount = pagedData.TotalCount,
                    TotalPages = pagedData.TotalPages
                };
                objSummary.customerList = pagedData;
                objSummary.pagingMetaData = pagingMetadata;
                return objSummary;
            }
            return null;

        }
        /// <summary>
        /// Search for ship To customers for a master customer along with ship To keyword
        /// </summary>
        /// <param name="masterCustomerId"></param>
        /// <param name="keyword"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageNumber"></param>
        /// <param name="sortOrder"></param>
        /// <param name="sortColumn"></param>
        /// <returns></returns>
        public async Task<CustomerSummary> GetShipToSummary(long masterCustomerId, string keyword, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn, CustomerSummaryItem filters)
        {
            CustomerSummary objSummary = new CustomerSummary();
            List<CustomerSummaryItem> lstCustomerSummary = new List<CustomerSummaryItem>();
            var shipToCustomers = await _customerRepository.GetShipToCustomer(masterCustomerId, keyword.ToUpper());
            var lstSaleResponsibilityCodes = await _customerRepository.GetParamsByParamName(Constants.VALID_PARMS_SALESRESPONSIBILITYCODE);
            var generalCustomer = await _customerRepository.GetGeneralCustomerByMasterCustomerId(masterCustomerId, keyword);
            var shipToIds = shipToCustomers.Select(x => x.ShipToNo);
            var lstOrders = await _customerRepository.GetOrdersByShipToNo(shipToIds.ToList());
            var lstClosedOrders = await _orderRepository.GetClosedOrdersByShipToNos(shipToIds.ToList());

            var customerSummaryItems = generalCustomer.GroupJoin(lstOrders, Cust => Cust.CustNo, Order => Order.CustNo, (Cust, Order) =>
            new
            {
                customer = Cust,
                openOrderCount = Order.Count()
            }).GroupJoin(lstClosedOrders, Cust => Cust.customer.CustNo, HistOrders => HistOrders.CustNo, (Cust, HistOrders) =>
                 new CustomerSummaryItem()
                 {
                     Number = Cust.customer.CustNo,
                     Name = Cust.customer.CustNm,
                     Address = Cust.customer.Addr1,
                     City = Cust.customer.CityNm,
                     CustomerType = Cust.customer.MasterCustNo == Cust.customer.CustNo ? Constants.CUSTOMERTYPE_MASTER : Constants.CUSTOMERTYPE_GENERAL,
                     SICCode = lstSaleResponsibilityCodes.Where(y => y.ParmCd.ToString() == Cust.customer.SalesRespCd.ToString()).FirstOrDefault()?.ParmDesc,
                     Keyword = Cust.customer.OldCustNo,
                     OpenOrderCount = Cust.openOrderCount,
                     ClosedOrderCount = HistOrders.Count(),
                     ActiveInd = Cust.customer.ActiveInd

                 }).Union(
                    (shipToCustomers.GroupJoin(lstOrders, Cust => Cust.ShipToNo, Order => Order.ShipToNo, (Cust, Order) =>
                      new
                      {
                          shipTocustomer = Cust,
                          openOrderCount = Order.Count()
                      }).GroupJoin(lstClosedOrders, shipTocustomer => shipTocustomer.shipTocustomer.ShipToNo, HistOrders => (long)HistOrders.ShipToNo, (Cust, HistOrders) =>
                           new CustomerSummaryItem()
                           {
                               Number = Cust.shipTocustomer.ShipToNo,
                               Name = Cust.shipTocustomer.CustNm,
                               Address = Cust.shipTocustomer.Addr1,
                               City = Cust.shipTocustomer.CityNm,
                               CustomerType = Constants.CUSTOMERTYPE_SHIPTO,
                               SICCode = lstSaleResponsibilityCodes.Where(y => y.ParmCd.ToString() == Cust.shipTocustomer.salesRespCd.ToString()).FirstOrDefault()?.ParmDesc,
                               Keyword = Cust.shipTocustomer.OldShipToNo,
                               OpenOrderCount = Cust.openOrderCount,
                               ClosedOrderCount = HistOrders.Count(),
                               ActiveInd = Cust.shipTocustomer.ActiveInd
                           }))
                );

            lstCustomerSummary = customerSummaryItems.Where(x => (x.Keyword != null && filters.Keyword != null && x.Keyword.ToUpper().Contains(filters.Keyword.ToUpper())) || filters.Keyword == null)
                                             .Where(x => (x.Address != null && filters.Address != null && x.Address.ToUpper().Contains(filters.Address.ToUpper())) || filters.Address == null)
                                             .Where(x => (x.City != null && filters.City != null && x.City.ToUpper().Contains(filters.City.ToUpper())) || filters.City == null)
                                             .Where(x => (x.ClosedOrderCount == filters.ClosedOrderCount) || filters.ClosedOrderCount == null)
                                             .Where(x => (x.CustomerType != null && filters.CustomerType != null && x.CustomerType.ToUpper().Contains(filters.CustomerType.ToUpper())) || filters.CustomerType == null)
                                             .Where(x => (x.Name != null && filters.Name != null && x.Name.ToUpper().Contains(filters.Name.ToUpper())) || filters.Name == null)
                                             .Where(x => (x.Number == filters.Number) || filters.Number == 0)
                                             .Where(x => (x.OpenOrderCount) == filters.OpenOrderCount || filters.OpenOrderCount == null)
                                             .Where(x => (x.SICCode != null && filters.SICCode != null && x.SICCode.ToUpper().Contains(filters.SICCode.ToUpper())) || filters.SICCode == null)
                                             .ToList();


            var orderByProperty = typeof(CustomerSummaryItem).GetProperty(sortColumn);
            var pagedData = PagedList<CustomerSummaryItem>.ToPagedList(lstCustomerSummary, pageNumber,
                pageSize, sortOrder, x => orderByProperty.GetValue(x));
            if (pagedData.Count() > 0)
            {
                PagingMetadata pagingMetadata = new PagingMetadata()
                {
                    CurrentPage = pagedData.CurrentPage,
                    HasNext = pagedData.HasNext,
                    HasPrevious = pagedData.HasPrevious,
                    PageSize = pagedData.PageSize,
                    TotalCount = pagedData.TotalCount,
                    TotalPages = pagedData.TotalPages
                };
                objSummary.customerList = pagedData;
                objSummary.pagingMetaData = pagingMetadata;
                return objSummary;
            }

            return null;
        }
        public async Task<IEnumerable<SICCodeViewModel>> GetSICList()
        {
            List<SICCodeViewModel> objSICCodelist = new List<SICCodeViewModel>();
            var customerSICList = await _customerRepository.GetAllParamsList();
            var result = customerSICList.Where(o => o.ParmNm == Constants.VALID_PARMS_SALESRESPONSIBILITYCODE)
               .Select(x =>
              new SICCodeViewModel()
              {
                  Id = Convert.ToInt32(x.ParmCd),
                  SICName = x.ParmDesc
              }
           );
            if (result != null && result.Count() > 0)
            {
                return result;
            }
            return null;
        }
        public async Task<IEnumerable<SalesPersonViewModel>> GetSalesManNumberList()
        {
            List<SalesPersonViewModel> objSICCodelist = new List<SalesPersonViewModel>();
            var customerSICList = await _customerRepository.GetAllParamsList();

            var result = customerSICList.Where(o => o.ParmNm == Constants.VALID_PARMS_SDISALESMANNO && !o.ParmCd.Contains("*"))
                .Select(x =>
               new SalesPersonViewModel()
               {
                   salesPersonCd = Convert.ToInt32(x.ParmCd),
                   salesPersonName = x.ParmDesc
               }
            );

            // var ss = result.Where().ToArray();

            //objSICCodelist = customerSICList.Select(x => new SICCodeViewModel
            //{

            //    ParmNm = x.ParmNm
            //}).ToList();

            if (result != null && result.Count() > 0)
            {
                return result;
            }
            return null;
        }
        public async Task<IEnumerable<LeadTimeViewModel>> GetLeadTimeList()
        {
            var customerLeadTimeList = await _customerRepository.GetAllParamsList();
            var result = customerLeadTimeList.Where(o => o.ParmNm == Constants.VALID_PARMS_ORDER_LEAD_TIME).Select(x => new LeadTimeViewModel() { LeadTime = x.ParmDesc, LeadTimeCd = int.Parse(x.ParmCd) }); // Check the conversion.

            if (result != null && result.Count() > 0)
            {
                return result;
            }
            return null;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<CountryViewModel>> GetCountryList()
        {
            var countryList = await _customerRepository.GetCountryList();
            return _mapper.Map<IList<CountryViewModel>>(countryList.OrderBy(x => x.CountryNm)).ToList();

        }
        /// <summary>
        /// Get the all statelist list by country id from truckload schema
        /// </summary>
        /// <param name="countryId"></param>
        /// <returns></returns>
        public async Task<List<StateViewModel>> GetStateList(string countryCd)
        {
            var countryDetails = await _customerRepository.GetCountryByCd(countryCd);
            var stateList = await _customerRepository.GetStateList(countryDetails.FirstOrDefault().CountryId);
            var objStateList = _mapper.Map<IList<StateViewModel>>(stateList.OrderBy(x => x.StateNm)).ToList();
            if (objStateList == null || objStateList.Count == 0)
            {
                List<StateViewModel> emptyCountry = new List<StateViewModel>();
                emptyCountry.Add(new StateViewModel()
                {
                    StateId = -1,
                    StateCode = "XX",
                    StateNm = "XX"
                });
                return emptyCountry;
            }
            return objStateList;

        }
        public async Task<List<TaxRateCodeViewModel>> GetTaxRateCodeList()
        {
            List<TaxRateCodeViewModel> objList = new List<TaxRateCodeViewModel>();

            //Static Values
            objList.Add(new TaxRateCodeViewModel { TaxRateCode = 90 });
            objList.Add(new TaxRateCodeViewModel { TaxRateCode = 0 });
            return objList;
        }
        public async Task<List<StateTaxViewModel>> GetStateForTaxList()
        {
            List<StateTaxViewModel> objList = new List<StateTaxViewModel>();

            //Static Values
            objList.Add(new StateTaxViewModel { SateTaxCode = 90 });

            return objList;
        }
        public async Task<List<AltTaxCodeViewModel>> GetAltTaxCodeList()
        {
            List<AltTaxCodeViewModel> objList = new List<AltTaxCodeViewModel>();

            //Static Values
            objList.Add(new AltTaxCodeViewModel { AltTaxCode = 90 });

            return objList;
        }
        public async Task<List<AltExemptViewModel>> GetAltExemptCodeList()
        {
            List<AltExemptViewModel> objList = new List<AltExemptViewModel>();

            //Static Values
            objList.Add(new AltExemptViewModel { AltExemptCode = 90 });

            return objList;
        }
        public async Task<List<TaxableFlagViewModel>> GetTaxableFlag()
        {
            List<TaxableFlagViewModel> objList = new List<TaxableFlagViewModel>();

            //Static Values
            objList.Add(new TaxableFlagViewModel { taxableFlag = 0 });
            objList.Add(new TaxableFlagViewModel { taxableFlag = 2 });

            return objList;
        }
        public async Task<List<ExemptRateCodeViewModel>> GetExemptRateCodeList()
        {
            List<ExemptRateCodeViewModel> objList = new List<ExemptRateCodeViewModel>();

            //Static Values
            objList.Add(new ExemptRateCodeViewModel { ExemptRateCode = 90 });

            return objList;
        }
        public async Task<List<FreightPaymentViewModel>> GetFreightPayments()
        {
            List<FreightPaymentViewModel> freightPayments = new List<FreightPaymentViewModel>();
            var freightPaymentsList = await _customerRepository.GetAllParamsList();
            var freightPaymentViewModels = freightPaymentsList.Where(o => o.ParmNm == Constants.VALID_PARMS_TLFREIGHTPAYMENT && o.ParmDesc != null).Distinct();
            if (freightPaymentViewModels != null && freightPaymentViewModels.Count() > 0)
            {
                freightPayments = freightPaymentViewModels.Select(x => new FreightPaymentViewModel()
                {
                    FreightPaymentId = Convert.ToInt32(x.ParmCd),
                    FreightPaymentType = x.ParmDesc
                }).ToList();
            }
            return freightPayments;
        }
        public async Task<List<ContainerTypeViewModel>> GetContainerTypes()
        {
            List<ContainerTypeViewModel> containerTypes = new List<ContainerTypeViewModel>();
            var containerTypesList = await _customerRepository.GetParamsByParamName(Constants.VALID_PARMS_TLCONTAINERTYPE);
            var containerTypeViewModels = containerTypesList.Where(o => o.ParmDesc != null).Distinct();
            if (containerTypeViewModels != null && containerTypeViewModels.Count() > 0)
            {
                containerTypes = containerTypeViewModels.Select(x => new ContainerTypeViewModel()
                {
                    ContainerId = Convert.ToInt32(x.ParmCd),
                    ContainerName = x.ParmDesc
                }).ToList();
            }
            return containerTypes;

        }
        public async Task<List<CustomerTypeViewModel>> GetCustomerType()
        {
            var customerTypeList = await _customerRepository.GetAllParamsList();
            var customerTypeViewModels = customerTypeList.Where(o => o.ParmNm == Constants.VALID_PARMS_TLCUSTOMERTYPE && o.ParmDesc != null).Distinct();
            List<CustomerTypeViewModel> customerTypes = new List<CustomerTypeViewModel>();
            if (customerTypeViewModels != null && customerTypeViewModels.Count() > 0)
            {
                customerTypes = customerTypeViewModels.Select(x => (new CustomerTypeViewModel()
                {
                    CustomerTypeId = Convert.ToInt32(x.ParmCd),
                    CustomerType = x.ParmDesc
                })).ToList();
            }
            return customerTypes;
        }
        public async Task<IEnumerable<string>> GetOrderTypeList()
        {
            try
            {
                var customerOrderTypeList = await _customerRepository.GetAllParamsList();
                var result = customerOrderTypeList.Where(o => o.ParmNm == Constants.VALID_PARMS_ORDER_TYPE && o.ParmDesc != null).Distinct();

                if (result != null && result.Count() > 0)
                {
                    return result.Select(a => a.ParmDesc);
                }
            }
            catch (Exception)
            {
                throw;
            }

            return null;
        }
        public async Task<string> SaveCustomerDetails(CustomerViewModel oCusttDetails)
        {
            //string retValue = null;
            if (oCusttDetails != null)
            {
                oCusttDetails.CustNo = await GenerateNewCustomerNumber();
                oCusttDetails.MasterCustNo = oCusttDetails.MasterCustNo != null ? oCusttDetails.MasterCustNo : oCusttDetails.CustNo; // we will not be creating general Customers.
                                                                                                                                     //"CANADA BRANCH" =2   Export= 7                                                 
                if ((oCusttDetails.SalesRespCd != null) ||
                        (oCusttDetails.CanadianCountryNm != null && oCusttDetails.CanadianStateCd != null && oCusttDetails.CanadianCityNm != null))
                {
                    bool Isvalidated = await ValidateCustomer(oCusttDetails);
                    if (Isvalidated)
                    {
                        var result = _mapper.Map<TlCustomer>(oCusttDetails);
                        result.CustNm = _validate.ReplaceSpecialChar(oCusttDetails.CustNm);
                        result.Addr1 = _validate.ReplaceSpecialChar(oCusttDetails.Addr1);
                        result.Addr2 = _validate.ReplaceSpecialChar(oCusttDetails.Addr2);
                        result.AltContact = oCusttDetails.customerProfile.alternateContact;
                        result.AltFax = oCusttDetails.customerProfile.AddtionalFax;
                        result.AltIntlPhone = oCusttDetails.customerProfile.AddtionalIntlPhoneNo;
                        result.AltIntlFax = oCusttDetails.customerProfile.AddtionalIntlFax;
                        result.AltPhoneNo = oCusttDetails.customerProfile.AddtionalPhoneNo;
                        result.AltEmailAddr = oCusttDetails.customerProfile.AddtionalEmailAddr;
                        result.BillToOnlyInd = "Y";
                        result.TestInd = "N";
                        result.PriceCountryCd = (oCusttDetails.SalesRespCd == 2 || oCusttDetails.SalesRespCd == 3) ? "CA" : "US";
                        result.ArgCustTypeCd = oCusttDetails.SalesRespCd == 1 ? "B" : oCusttDetails.SalesRespCd == 0 ? "F" :
                                oCusttDetails.SalesRespCd == 7 ? "I" : oCusttDetails.SalesRespCd == 3 ? "R" : oCusttDetails.OldCustNo.Contains("DUPL") ? "C" :
                                oCusttDetails.OldCustNo.Contains("PPGC") ? "H" : string.Empty;

                        if (result.SalesRespCd == Constants.SIC_CANADA_BRANCH || result.SalesRespCd == Constants.SIC_CANADA_FACTORY_BUYER || result.SalesRespCd == Constants.SIC_PPG_CANADA)//Canadian 
                        {
                            result.ProvinceCd = oCusttDetails.StateCd;
                            //NILA - ADDR3 ISSUE
                            // result.Addr3 = result.CityNm + "/" + result.ProvinceCd + "/" + result.ZipCd;
                            result.Addr3 = result.Addr3Text1 + "/" + result.Addr3Text2 + "/" + result.Addr3Text3;
                        }
                        if (result.SalesRespCd == Constants.SIC_EXPORT)//Export
                        {
                            // result.Addr3 = result.CityNm + "/" + result.CountryNm + "/" + result.ZipCd;
                            result.Addr3 = result.Addr3Text1 + "/" + result.Addr3Text2 + "/" + result.Addr3Text3;
                        }
                        var parameters = new OracleParameter("result", OracleDbType.Decimal, null, System.Data.ParameterDirection.Output);
                        result.PriceNo = Convert.ToInt32(await _orderRepository.GetPriceNextSequenceValue(parameters));
                        if (oCusttDetails.customerProfile?.ArNo != null)
                        {
                            var arData = await _customerRepository.GetCustomersAcreDetails((int)oCusttDetails.customerProfile.ArNo);
                            if (arData != null)
                            {
                                result.PaymtTermsCd = arData.PaymtTermsCd;
                                result.BillingTerms = arData.CbPaymtTermsCd ?? oCusttDetails?.customerProfile?.BillingTerms;
                                result.CreditMgrNm = arData.CreditMgrNm ?? oCusttDetails?.customerProfile?.CreditMgrNm;
                                result.Credit_Limit = arData.OverallCreditLimit ?? oCusttDetails?.customerProfile?.CreditLimit;
                            }
                            else
                            {

                                result.BillingTerms = oCusttDetails?.customerProfile?.BillingTerms;
                                result.CreditMgrNm = oCusttDetails?.customerProfile?.CreditMgrNm;
                                result.Credit_Limit = oCusttDetails?.customerProfile?.CreditLimit;
                            }
                        }
                        result.UserId = _userId;
                        result.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                        var retValue = await _customerRepository.SaveCustomerDetails(result);
                        return retValue == true ? "" : "Problem occurs while saving data";
                    }
                    else
                        return "Customer Keyword already exist";
                }
            }
            return "";

        }
        public async Task<long> GenerateNewCustomerNumber()
        {
            var maxCustNumber = await _customerRepository.GetMaxCustNo();

            long custNo = Int64.Parse(maxCustNumber.ToString().Remove(maxCustNumber.ToString().Length - 3)) + 1;
            maxCustNumber = Int64.Parse(custNo.ToString() + "000");

            //if (maxCustNumber % 10000 != 0)
            //{
            //    maxCustNumber = maxCustNumber + 1;  /// IN This case max Cust Number is for a general Account which would have last digitsending in 999 / 9999 . We can increment by 1 
            //}
            //else
            //{

            //maxCustNumber = maxCustNumber + 10000;
            //}
            return maxCustNumber;
        }
        public async Task<long> GenerateNewShipToNumber(long masterCustomerId)
        {
            var maxCustNumber = await _customerRepository.GetMaxShipToNo(masterCustomerId);
            maxCustNumber = maxCustNumber == 0 ? masterCustomerId + 1 : maxCustNumber + 1;
            return maxCustNumber;
        }
        public async Task<IEnumerable<ReDirectTOPSCodeViewModel>> GetTOPSCodeList()
        {

            List<ReDirectTOPSCodeViewModel> topsCode = new List<ReDirectTOPSCodeViewModel>();
            topsCode.Add(new ReDirectTOPSCodeViewModel() { TOPSCodeId = 1, TOPSCodeName = "ATGHCA" });
            topsCode.Add(new ReDirectTOPSCodeViewModel() { TOPSCodeId = 2, TOPSCodeName = "PPGWOG" });
            topsCode.Add(new ReDirectTOPSCodeViewModel() { TOPSCodeId = 3, TOPSCodeName = "WISIM" });

            return topsCode;
        }
        public async Task<IEnumerable<RedirectListViewModel>> GetReDirectListDetails(long shipToNo)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            if (shipToNo != 0)
            {
                var custDetails = await _customerRepository.GetReDirectListByShiptoNo(shipToNo);
                var redirectList = _mapper.Map<IEnumerable<RedirectListViewModel>>(custDetails);
                return redirectList;
            }
            return null;
        }
        public async Task<RedirectSummary> GetReDirectListDetails(long shipToNo, SortingOrderEnum sortOrder, string sortColumn)
        {
            RedirectSummary oSummary = new RedirectSummary();
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            if (shipToNo != 0)
            {
                var custDetails = await _customerRepository.GetReDirectListByShiptoNo(shipToNo);
                var redirectList = _mapper.Map<IEnumerable<RedirectListViewModel>>(custDetails);
                var orderByProperty = typeof(RedirectListViewModel).GetProperty(sortColumn);
                var pagedData = PagedList<RedirectListViewModel>.ToPagedList(redirectList, 1,
                    redirectList.Count(), sortOrder, x => orderByProperty.GetValue(x));

                oSummary.redirectList = pagedData;

                return oSummary;
            }
            return null;
        }
        public async Task<bool> SaveReDirectList(RedirectListViewModel oCusttList, bool Isvalid)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            if (oCusttList != null)
            {
                var savedRedirect = await _customerRepository.GetReDirectListByShiptoNo(oCusttList.ShipToNo);
                // NILA ON MARCH 5, 2026 - CHANGE REDIRECT NAME VALIDATION TO REDIRECT_ADR_1 & CITY & ZIPCD

                if (!savedRedirect.Any(x => x.RedirectAddr1?.Trim().ToUpper() == oCusttList.RedirectAddr1?.Trim().ToUpper() 
                                        && x.RedirectCityNm?.Trim().ToUpper() == oCusttList.RedirectCityNm?.Trim().ToUpper() 
                                        && x.RedirectZipCd?.Trim().ToUpper() == oCusttList.RedirectZipCd?.Trim().ToUpper()))
                {
                    var shiptoCustomer = await _customerRepository.GetShipToCustomer(oCusttList.ShipToNo);
                    if (shiptoCustomer?.ShipToNo != null)
                    {
                        var result = _mapper.Map<TlCustomerRedirect>(oCusttList);
                        result.UserId = _userId;
                        result.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                        return await _customerRepository.SaveReDirectListDetails(result);
                    }
                }
                else
                    return false;
            }
            else
                return false;
            return false;
        }
        public async Task<bool> UpdateReDirectListDetails(RedirectListViewModel reDirectDetails)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            if (reDirectDetails != null)
            {
                var savedRedirect = await _customerRepository.GetReDirectListByShiptoNo(reDirectDetails.ShipToNo);
                //if (!savedRedirect.Any(x => x.RedirectName.Trim().ToUpper() == reDirectDetails.RedirectName.Trim().ToUpper() && x.CustRedirectId != reDirectDetails.CustRedirectId))
                // NILA ON MARCH 5, 2026 - CHANGE REDIRECT NAME VALIDATION TO REDIRECT_ADR_1 & CITY & ZIPCD
                savedRedirect.ToList().RemoveAll(x => x.CustRedirectId == reDirectDetails.CustRedirectId);
                if (!savedRedirect.Any(x => x.RedirectAddr1?.Trim().ToUpper() == reDirectDetails.RedirectAddr1?.Trim().ToUpper()
                                        && x.RedirectCityNm?.Trim().ToUpper() == reDirectDetails.RedirectCityNm?.Trim().ToUpper()
                                        && x.RedirectZipCd?.Trim().ToUpper() == reDirectDetails.RedirectZipCd?.Trim().ToUpper()))
                {
                    var result = _mapper.Map<TlCustomerRedirect>(reDirectDetails);
                    result.UpdateUserId = _userId;
                    result.UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                    return await _customerRepository.UpdateReDirectList(result);
                }
                else
                    return false;
            }
            return false;
        }
        public async Task<bool> DeleteReDirectListDetails(RedirectListViewModel reDirectDetails)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            if (reDirectDetails != null)
            {
                var result = _mapper.Map<TlCustomerRedirect>(reDirectDetails);
                return await _customerRepository.DeleteReDirectList(result);
            }
            return false;
        }
        public async Task<IEnumerable<CustomerNotesTypeListViewModel>> GetCustomerNotesTypeList()
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            var custDetails = await _customerRepository.GetAllCustomerNoteTypeList();
            var result = _mapper.Map<IEnumerable<CustomerNotesTypeListViewModel>>(custDetails);
            if (result != null)
            {
                return result;
            }
            return null;
        }
        public async Task<CustomerNoteSummary> GetCustomerNotes(long custNo, CustomerNotesSummaryItem filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            CustomerNoteSummary objCustomerNoteSummary = new CustomerNoteSummary();
            if (custNo != 0)
            {
                var custNotemasterDetails = await _customerRepository.GetCustomerNoteMasterDetails(custNo);
                var custNoteList = await _customerRepository.GetCustomerNoteDetails();
                var custNoteTypeList = await _customerRepository.GetAllCustomerNoteTypeList();
                var result = custNoteList.Join(custNotemasterDetails, custNote => custNote.CustNoteId, noteXref => noteXref.CustNoteId,
                             (custNote, noteXref) => new { custNote, noteXref }).
                             Join(custNoteTypeList, r => r.custNote.NoteTypeId, ro => ro.NoteTypeId, (r, ro) => new { r, ro })
                             .Where(m => m.r.noteXref.CustNo == custNo || m.r.noteXref.ShipToNo == custNo)
                             .Select(m => new CustomerNoteViewModel
                             {
                                 DateInsertView = m.r.custNote.DateInsert?.ToString("yyyy-MM-dd"),
                                 CustNo = m.r.noteXref.CustNo,
                                 ShiptoNo = m.r.noteXref.ShipToNo,
                                 NoteType = m.ro.NoteType,
                                 CustNoteId = m.r.noteXref.CustNoteId,
                                 NoteTypeId = m.r.custNote.NoteTypeId,
                                 Note = m.r.custNote.Note
                             }).ToList();

                // Filters applied only on these columns 
                var filteredResults = result.Where(x => (x.DateInsertView != null && filters.DateInsert.HasValue == true && x.DateInsertView == filters.DateInsert.Value.Date.ToString("yyyy-MM-dd")) || filters.DateInsert == null)
                                            .Where(x => (x.NoteType != null && filters.NoteType != null && x.NoteType.ToUpper().Contains(filters.NoteType.ToUpper())) || filters.NoteType == null)
                                            .Where(x => (x.Note != null && filters.Note != null && x.Note.ToUpper().Contains(filters.Note.ToUpper())) || filters.Note == null);

                //var redirectList = _mapper.Map<IEnumerable<CustomerNoteViewModel>>(custDetails);
                var orderByProperty = typeof(CustomerNoteViewModel).GetProperty(sortColumn);
                var pagedData = PagedList<CustomerNoteViewModel>.ToPagedList(filteredResults, pageNumber,
                    pageSize, sortOrder, x => orderByProperty.GetValue(x));
                PagingMetadata pagingMetadata = new PagingMetadata()
                {
                    CurrentPage = pagedData.CurrentPage,
                    HasNext = pagedData.HasNext,
                    HasPrevious = pagedData.HasPrevious,
                    PageSize = pagedData.PageSize,
                    TotalCount = pagedData.TotalCount,
                    TotalPages = pagedData.TotalPages
                };
                objCustomerNoteSummary.NoteList = pagedData;
                objCustomerNoteSummary.pagingMetaData = pagingMetadata;
                if (objCustomerNoteSummary.NoteList.Count > 0)
                    return objCustomerNoteSummary;
            }
            return null;
        }
        public async Task<bool> SaveCustomerNotes(CustomerNoteViewModel oCustNote)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");

            if (oCustNote != null)
            {
                TlCustomerNotes otl = new TlCustomerNotes();
                TlCustomerNoteXref xrefNote = new TlCustomerNoteXref();
                var oCustomer = await _customerRepository.GetCustomerById((long)oCustNote.CustNo);
                var objShipto = await _customerRepository.GetShipToCustomer((long)oCustNote.ShiptoNo);

                if (oCustomer != null || objShipto != null)
                {

                    otl.NoteTypeId = oCustNote.NoteTypeId;
                    otl.Note = oCustNote.Note;
                    otl.DateInsert = Convert.ToDateTime(oCustNote.DateInsert.Value.ToUniversalTime().ToString("MM/dd/yy"));
                    otl.UserId = _userId;
                    otl.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                    //var result = _mapper.Map<TlCustomerNote>(oCustomer);
                    bool res = await _customerRepository.SaveCustomerNotes(otl);
                    if (res == true)
                    {
                        var custNoteList = await _customerRepository.GetCustomerNoteDetails();
                        var resp = custNoteList.Select(x => x.CustNoteId).Max();
                        if (oCustNote.CustNo != 0)
                            xrefNote.CustNo = oCustNote.CustNo;
                        else
                            xrefNote.ShipToNo = oCustNote.ShiptoNo;
                        xrefNote.CustNoteId = resp;
                        xrefNote.UserId = _userId;
                        xrefNote.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                        return await _customerRepository.SaveCustomerNotesXref(xrefNote);
                    }

                }
            }
            else
                return false;

            return false;
        }
        public async Task<bool> UpdateCutomerNotes(CustomerNoteViewModel custNotes)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            if (custNotes != null)
            {
                var result = _mapper.Map<TlCustomerNotes>(custNotes);
                result.UpdateUserId = _userId;
                result.UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                result.DateInsert = Convert.ToDateTime(custNotes.DateInsert.Value.ToUniversalTime().ToString("MM/dd/yy"));
                return await _customerRepository.UpdateCustomerNotes(result);
            }
            return true;
        }
        public async Task<bool> DeleteCustomerNotes(CustomerNoteViewModel custNotes)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            if (custNotes != null)
            {
                TlCustomerNoteXref objNoteXreff = new TlCustomerNoteXref();
                var custNotemasterDetails = await _customerRepository.GetCustomerNoteMasterDetailsByCustNoteId((long)custNotes.CustNoteId);
                if (custNotemasterDetails != null)
                {
                    objNoteXreff = custNotemasterDetails.FirstOrDefault();
                    bool res = await _customerRepository.DeleteCustomerNoteXref(objNoteXreff);
                    if (res == true)
                    {
                        var result = _mapper.Map<TlCustomerNotes>(custNotes);
                        return await _customerRepository.DeleteCustomerNote(result);
                    }
                }
            }
            return true;
        }
        public async Task<CustomerAversionSummary> GetCustomerAversion(long custNo, CustomerAversionFilterViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            CustomerAversionSummary oSummary = new CustomerAversionSummary();
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            if (custNo != 0)
            {
                var custaversionDetails = await _customerRepository.GetCustomerAversionMasterDetails(custNo);
                if (custaversionDetails.Count() > 0)
                {
                    var custAversionList = await _customerRepository.GetCustomerAversionDetails(custaversionDetails.Select(x => x.CustAversionId).ToList());
                    var result = custAversionList.Select(x => new CustAversionViewModel()
                    {
                        CustAversionId = x.CustAversionId,
                        NagsPrefix = x.NagsPrefix,
                        NagsNo = x.NagsNo,
                        Color = x.Color,
                        Hardware = x.Hardware,
                        Vendor = x.Vendor,
                        DotNumber = x.DotNumber,
                        SundryMarket = x.SundryMarket,
                        Notes = x.Notes,
                        ActiveStatus = x.ActiveStatus,
                        MarketingBrand = x.MarketingBrand,
                        PartType = x.PartType
                    }).ToList();

                    var aversionList = _mapper.Map<IEnumerable<CustAversionViewModel>>(result);

                    var filteredList = aversionList.Where(x => (x.NagsNo != null && filters.NagsNumber != null && x.NagsNo.ToUpper().Contains(filters.NagsNumber.ToUpper())) || filters.NagsNumber == null)
                                                     .Where(x => (x.NagsPrefix != null && filters.NagsPrefix != null && x.NagsPrefix.ToUpper().Contains(filters.NagsPrefix.ToUpper())) || filters.NagsPrefix == null)
                                                     .Where(x => (x.Color != null && filters.Color != null && x.Color.ToUpper().Contains(filters.Color.ToUpper())) || filters.Color == null)
                                                     .Where(x => (x.Hardware != null && filters.Hardware != null && x.Hardware.ToUpper().Contains(filters.Hardware.ToUpper())) || filters.Hardware == null)
                                                     .Where(x => (x.Vendor != null && filters.Vendor != null && x.Vendor.ToUpper().Contains(filters.Vendor.ToUpper())) || filters.Vendor == null)
                                                     .Where(x => (x.DotNumber != null && filters.DotNumber != null && x.DotNumber.ToUpper().Contains(filters.DotNumber.ToUpper())) || filters.DotNumber == null)
                                                     .Where(x => (x.SundryMarket != null && filters.SundryMarketBrand != null && x.SundryMarket.ToUpper().Contains(filters.SundryMarketBrand.ToUpper())) || filters.SundryMarketBrand == null)
                                                     .Where(x => (x.MarketingBrand != null && filters.MarketingBrand != null && x.MarketingBrand.ToUpper().Contains(filters.MarketingBrand.ToUpper())) || filters.MarketingBrand == null)
                                                     .ToList();


                    var orderByProperty = typeof(CustAversionViewModel).GetProperty(sortColumn);
                    var pagedData = PagedList<CustAversionViewModel>.ToPagedList(filteredList, pageNumber,
                        pageSize, sortOrder, x => orderByProperty.GetValue(x));

                    PagingMetadata pagingMetadata = new PagingMetadata()
                    {
                        CurrentPage = pagedData.CurrentPage,
                        HasNext = pagedData.HasNext,
                        HasPrevious = pagedData.HasPrevious,
                        PageSize = pagedData.PageSize,
                        TotalCount = pagedData.TotalCount,
                        TotalPages = pagedData.TotalPages
                    };
                    oSummary.custAversionList = pagedData;
                    oSummary.pagingMetaData = pagingMetadata;
                    return oSummary;
                }


            }
            return null;
        }
        public async Task<string> SaveCustomerAversion(CustAversionViewModel oCustAverson)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            string validated = "";
            if (oCustAverson != null)
            {
                validated = await ValidateAversion(oCustAverson);
                if (validated == "")
                {
                    TlCustomerAversion oAversion = new TlCustomerAversion();
                    TlCustomerAversionXref xrefNote = new TlCustomerAversionXref();
                    var oCustomer = await _customerRepository.GetCustomerById(oCustAverson.CustNo);
                    var objShipto = await _customerRepository.GetShipToCustomer(oCustAverson.ShiptoNo);

                    if (oCustomer != null || objShipto != null)
                    {
                        oAversion.NagsPrefix = oCustAverson.NagsPrefix;
                        oAversion.NagsNo = oCustAverson.NagsNo;
                        oAversion.Color = oCustAverson.Color;
                        oAversion.Hardware = oCustAverson.Hardware;
                        oAversion.Vendor = oCustAverson.Vendor;
                        oAversion.DotNumber = oCustAverson.DotNumber;
                        oAversion.MarketingBrand = oCustAverson.MarketingBrand;
                        oAversion.SundryMarket = oCustAverson.SundryMarket;
                        oAversion.Notes = oCustAverson.Notes;
                        oAversion.PartType = oCustAverson.PartType;
                        if (oCustAverson.ActiveStatus == "string")
                            oAversion.ActiveStatus = "Y";
                        else
                            oAversion.ActiveStatus = oCustAverson.ActiveStatus;
                        oAversion.UserId = _userId;
                        oAversion.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                        //var result = _mapper.Map<TlCustomerNote>(oCustomer);
                        bool res = await _customerRepository.SaveCustomerAversion(oAversion);
                        if (res == true)
                        {
                            var custaversionList = await _customerRepository.GetCustomerAversionDetails();
                            var resp = custaversionList.Select(x => x.CustAversionId).Max();
                            if (oCustAverson.CustNo != 0)
                                xrefNote.CustNo = oCustAverson.CustNo;
                            else
                                xrefNote.ShipToNo = oCustAverson.ShiptoNo;
                            xrefNote.CustAversionId = resp;
                            xrefNote.UserId = _userId;
                            xrefNote.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                            var result = await _customerRepository.SaveCustomerAversionXref(xrefNote);
                            return result ? "" : "Could not save Aversion";
                        }

                    }
                }
            }
            return validated;
        }
        private async Task<string> ValidateAversion(CustAversionViewModel oCustAverson)
        {
            PartType? partType = oCustAverson.PartType.ToUpper() == "GLASSPART" ? PartType.GlassPart : oCustAverson.PartType.ToUpper() == "SUNDRYPART" ? PartType.SundryPart : null;
            List<VwTlPartVendorDot> DOTCodeParts = new List<VwTlPartVendorDot>();
            List<TlVendorPart> vendorParts = new List<TlVendorPart>();


            if (oCustAverson.DotNumber != null)
            {
                var DotParts = await _customerRepository.GetPartsByDOTCode(oCustAverson.DotNumber);
                DOTCodeParts = DotParts.ToList();
            }
            if (oCustAverson.Vendor != null)
            {
                var parts = await _customerRepository.GetVendorParts(oCustAverson.Vendor);
                vendorParts = parts.ToList();

            }
            string ValidationMessage = ""; // Return an empty string if Validation is true.  Retrun error Message if falese
            if (partType == PartType.GlassPart)
            {
                if (oCustAverson.NagsNo != null || oCustAverson.NagsPrefix != null || oCustAverson.Vendor != null || oCustAverson.Color != null || oCustAverson.Hardware != null || oCustAverson.MarketingBrand != null)
                {
                    var parts = await _customerRepository.GetGlassParts(oCustAverson.NagsNo, oCustAverson.NagsPrefix, oCustAverson.Color, oCustAverson.Hardware, oCustAverson.Vendor, oCustAverson.MarketingBrand);
                    if (parts.Count() == 0 && vendorParts.Count == 0)
                    {
                        ValidationMessage = "Cannot add Aversion. Part Not Found";
                        return ValidationMessage;
                    }
                }
            }
            else if (partType == PartType.SundryPart)
            {
                if (oCustAverson.DotNumber != null || oCustAverson.Vendor != null || oCustAverson.SundryMarket != null)
                {
                    var parts = await _customerRepository.GetSundryParts(oCustAverson.SundryMarket, oCustAverson.DotNumber, oCustAverson.Vendor);
                    if (parts.Count() == 0 && vendorParts.Count == 0 && DOTCodeParts.Count == 0)
                    {
                        ValidationMessage = "Cannot add Aversion. Part Not Found";
                        return ValidationMessage;
                    }
                }
            }
            return ValidationMessage;
        }
        public async Task<string> UpdateCutomerAversion(CustAversionViewModel custAversion)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            string validated = "";
            if (custAversion != null)
            {
                validated = await ValidateAversion(custAversion);
                if (validated == "")
                {
                    var custaversionDetails = await _customerRepository.GetCustomerAversionDetails(custAversion.CustAversionId);
                    if (custaversionDetails != null)
                    {
                        if (custAversion.ActiveStatus == custaversionDetails.ActiveStatus)
                        {
                            custaversionDetails.NagsNo = custAversion.NagsNo;
                            custaversionDetails.NagsPrefix = custAversion.NagsPrefix;
                            custaversionDetails.Notes = custAversion.Notes;
                            custaversionDetails.Color = custAversion.Color;
                            custaversionDetails.Hardware = custAversion.Hardware;
                            custaversionDetails.Vendor = custAversion.Vendor;
                            custaversionDetails.DotNumber = custAversion.DotNumber;
                            custaversionDetails.SundryMarket = custAversion.SundryMarket;
                            custaversionDetails.MarketingBrand = custAversion.MarketingBrand;
                            custaversionDetails.PartType = custAversion.PartType;
                            var result = _mapper.Map<TlCustomerAversion>(custaversionDetails);
                            result.UpdateUserId = _userId;
                            result.UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                            var retValueship = await _customerRepository.UpdateCustomerAversion(result);
                            return retValueship == true ? "Aversion Updated Successfully" : "";
                        }
                        else
                        {
                            custaversionDetails.ActiveStatus = custAversion.ActiveStatus;
                            var result = _mapper.Map<TlCustomerAversion>(custaversionDetails);
                            result.UpdateUserId = _userId;
                            result.UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                            var retValueship = await _customerRepository.UpdateCustomerAversion(result);
                            if (custaversionDetails.ActiveStatus == "Y")
                                return retValueship == true ? "Aversion Status Activated Successfully" : "";
                            else if (custaversionDetails.ActiveStatus == "N")
                                return retValueship == true ? "Aversion Status Deactivated Successfully" : "";
                        }
                    }
                }
            }
            return validated;
        }
        public async Task<bool> DeleteCustomerAversion(CustAversionViewModel avrson)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            if (avrson != null)
            {

                TlCustomerAversionXref objNoteXreff = new TlCustomerAversionXref();
                var custAversionmasterDetails = await _customerRepository.GetCustomerAversionMasterDetailsByCustAversionId((long)avrson.CustAversionId);
                if (custAversionmasterDetails != null)
                {
                    objNoteXreff = custAversionmasterDetails.FirstOrDefault();
                    bool res = await _customerRepository.DeleteCustomerAvesionXref(objNoteXreff);
                    if (res == true)
                    {
                        var result = _mapper.Map<TlCustomerAversion>(avrson);
                        return await _customerRepository.DeleteCustomerAversion(result);
                    }
                }
            }
            return false;
        }
        public async Task<IEnumerable<NagsPrefixViewModel>> GetNagsPrefixList(string VendorCd)
        {
            List<string> NagsprefixfromParts = new List<string>();
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            if (VendorCd != "")
            {
                var lstVendorParts = await _customerRepository.GetVendorParts(VendorCd);
                var lstVendorPartNos = lstVendorParts.Select(x => x.PartUidNo).Distinct().ToList();
                var lstGlassParts = await _customerRepository.GetGlassParts(lstVendorPartNos);
                NagsprefixfromParts = lstGlassParts.Select(x => x.NagsNo.ToString().Remove(2)).ToList();
            }

            var NagsPrefixList = await _customerRepository.GetParamsByParamName(Constants.VALID_PARMS_NAGS_PREFIX_DESCRIPTION);
            NagsPrefixList = NagsprefixfromParts.Count > 0 ? NagsPrefixList.Where(x => NagsprefixfromParts.Contains(x.ParmCd)) : NagsPrefixList;
            return _mapper.Map<IList<NagsPrefixViewModel>>(NagsPrefixList).ToList();
        }
        public async Task<IEnumerable<string>> GetNagsNumbers(string NagsPrefix, string VendorCd)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            var lstGlassParts = await _customerRepository.GetGlassParts(NagsPrefix);
            if (VendorCd != "")
            {
                var lstVendorParts = await _customerRepository.GetVendorParts(VendorCd);
                var lstVendorPartNos = lstVendorParts.Select(x => x.PartUidNo).Distinct().ToList();
                lstGlassParts = lstGlassParts.Where(x => lstVendorPartNos.Contains(x.PartUidNo));
            }
            return lstGlassParts.Select(x => x.NagsNo.Remove(0, 2)).OrderBy(x => x).Distinct();
        }
        public async Task<IEnumerable<ColorViewModel>> GetColorList(string NagsNo, string NagsPrefix, string VendorCd = "")
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            var lstGlassParts = await _customerRepository.GetGlassParts(NagsPrefix, NagsNo);
            if (VendorCd != "")
            {
                var lstVendorParts = await _customerRepository.GetVendorParts(VendorCd);
                var lstVendorPartNos = lstVendorParts.Select(x => x.PartUidNo).Distinct().ToList();
                lstGlassParts = lstGlassParts.Where(x => lstVendorPartNos.Contains(x.PartUidNo));
            }
            var lstGlassColors = await _customerRepository.GetParamsByParamName(Constants.VALID_PARMS_NAGS_GLASS_COLORS);
            var lstGlassColorsFromParts = lstGlassParts.Select(x => x.ColorCd).Distinct();
            lstGlassColors = lstGlassColors.Where(x => lstGlassColorsFromParts.Contains(x.ParmCd));
            List<ColorViewModel> lstColors = _mapper.Map<IList<ColorViewModel>>(lstGlassColors).ToList();
            return lstColors;
        }
        public async Task<IEnumerable<HardWareViewModel>> GetHardwareList(string NagsPrefix, string NagsNumber, string ColorCd, string VendorCd)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            var lstGlassParts = await _customerRepository.GetGlassParts(NagsPrefix, NagsNumber, ColorCd);
            if (VendorCd != "")
            {
                var lstVendorParts = await _customerRepository.GetVendorParts(VendorCd);
                var lstVendorPartNos = lstVendorParts.Select(x => x.PartUidNo).Distinct().ToList();
                lstGlassParts = lstGlassParts.Where(x => lstVendorPartNos.Contains(x.PartUidNo));
            }
            //var lstHardwareParts = await _customerRepository.GetParamsByParamName(Constants.VALID_PARMS_HARDWARE_PART_CODES); // Keep commented for now.  
            var lstGlassHardwareFromParts = lstGlassParts.Select(x => x.HdweInd).Distinct();
            // lstHardwareParts = lstHardwareParts.Where(x => lstGlassHardwareFromParts.Contains(x.ParmCd)); // Keep commented for now.  
            List<HardWareViewModel> lstHardware = _mapper.Map<IList<HardWareViewModel>>(lstGlassHardwareFromParts).ToList();
            return lstHardware;
        }
        public async Task<IEnumerable<MarketingBrandViewModel>> GetMarketingBrandList(string NagsPrefix, string NagsNumber, string ColorCd, string HardwareInd, string VendorCd)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            var lstGlassParts = await _customerRepository.GetGlassParts(NagsPrefix, NagsNumber, ColorCd, HardwareInd);
            if (VendorCd != "")
            {
                var lstVendorParts = await _customerRepository.GetVendorParts(VendorCd);
                var lstVendorPartNos = lstVendorParts.Select(x => x.PartUidNo).Distinct().ToList();
                lstGlassParts = lstGlassParts.Where(x => lstVendorPartNos.Contains(x.PartUidNo));
            }
            var lstMarketingBrands = lstGlassParts.Select(x => x.MrktBrandCd).Distinct();
            List<MarketingBrandViewModel> lstMarketingCodes = _mapper.Map<IList<MarketingBrandViewModel>>(lstMarketingBrands).ToList();
            return lstMarketingCodes;
        }
        public async Task<IEnumerable<VendorViewModel>> GetVendorList(PartType partType, string NagsPrefix, string NagsNumber, string ColorCd, string HardwareInd, string MarketingBrand, string SundryPartNo)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            var lstVendors = await _customerRepository.GetVendors();
            List<VendorViewModel> lstVendorNames = new List<VendorViewModel>();
            if (partType == PartType.GlassPart)
            {
                string PartNo = NagsPrefix + NagsNumber + " " + ColorCd + HardwareInd + MarketingBrand;
                if (PartNo.Trim() != "")
                {
                    var lstParts = await _orderRepository.GetPartNo(PartNo.Trim());
                    var lstVendorParts = await _customerRepository.GetVendorParts(lstParts.Select(x => x.PartUidNo).ToList());
                    var lstFilteredVendors = lstVendorParts.Select(x => x.VendorCd).ToList().Distinct();
                    lstVendors = lstVendors.Where(x => lstFilteredVendors.Contains(x.VendorCd));
                }
                lstVendorNames = _mapper.Map<IList<VendorViewModel>>(lstVendors.Where(x => x.SupplyGlassInd == Constants.ACTIVE_IND_Y)).OrderBy(x => x.VendorCd).ToList();
            }
            else if (partType == PartType.SundryPart)
            {
                var lstSundryParts = await _customerRepository.GetSundryParts(SundryPartNo);
                var lstSundryVendorCodes = lstSundryParts.Select(x => x.MfgCd).ToList().Distinct();
                lstVendors = lstVendors.Where(x => lstSundryVendorCodes.Contains(x.VendorCd));
                lstVendorNames = _mapper.Map<IList<VendorViewModel>>(lstVendors.Where(x => x.SupplySundryInd == Constants.ACTIVE_IND_Y)).OrderBy(x => x.VendorCd).ToList();
            }
            return lstVendorNames;
        }
        public async Task<IEnumerable<DOTNumberViewModel>> GetDOTNumberList()
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            List<DOTNumberViewModel> dotNumber = new List<DOTNumberViewModel>();
            var dotNumbers = await _customerRepository.GetDOTNumbers();
            return _mapper.Map<IEnumerable<DOTNumberViewModel>>(dotNumbers.OrderBy(x => x.DotNo)).ToList();
        }
        public async Task<IEnumerable<SundryMarketViewModel>> GetSundryMarketList(string SundryPart, string VendorCd = "")
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            var sundryParts = await _customerRepository.GetSundryParts(SundryPart);
            if (VendorCd != "")
            {
                var lstVendorParts = await _customerRepository.GetVendorParts(VendorCd);
                var lstVendorPartNos = lstVendorParts.Select(x => x.PartUidNo).Distinct().ToList();
                sundryParts = sundryParts.Where(x => lstVendorPartNos.Contains(x.PartUidNo));
            }
            return _mapper.Map<IEnumerable<SundryMarketViewModel>>(sundryParts).ToList();

        }
        public async Task<IEnumerable<ZipCodeViewModel>> GetZipcodeStates(string zipCode)
        {
            if (zipCode.Contains("-") && zipCode.Length == 10) /// Specific case for US Zip Codes with format  XXXXX-XXXX
            {
                zipCode = zipCode.Substring(0, 5); // Takes the first 5 digits , if it is with US.
            }
            var zipStates = await _customerRepository.GetZipcodeByID(zipCode);

            if (zipStates != null && zipStates.Count() > 0)
            {
                var states = await _customerRepository.GetStates(zipStates.Select(x => x.StateCd).ToList());
                List<ZipCodeViewModel> oZipCodeViewModel = new List<ZipCodeViewModel>();
                oZipCodeViewModel.AddRange(zipStates.Select(x => new ZipCodeViewModel()
                {
                    CountryCd = x.CountryCd,
                    ZipCd = x.ZipCd,
                    StateCd = x.StateCd,
                    CityCd = x.CityCd,
                    CityNm = x.CityNm,
                    StateName = states.Where(y => y.StateCode == x.StateCd).FirstOrDefault().StateNm

                }).ToList());
                return oZipCodeViewModel;
            }
            return null;
        }
        public async Task<bool> UpdateCustomerDetails(CustomerViewModel customerDetails)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            if (customerDetails != null)
            {
                var result = await _customerRepository.GetCustomerById(customerDetails.CustNo);
                //Before mapping add the default value.
                //customerDetails.InforAddrNo = result.InforAddrNo;
                customerDetails.BillToOnlyInd = result.BillToOnlyInd;
                customerDetails.CurrencyCd = result.CurrencyCd;
                customerDetails.RejObsInd = result.RejObsInd;
                customerDetails.PartSplitInd = result.PartSplitInd;
                customerDetails.MexicoInd = result.MexicoInd;
                customerDetails.InvoiceSortCd = result.InvoiceSortCd;
                customerDetails.SentToOracleInd = result.SentToOracleInd;
                customerDetails.TestInd = result.TestInd;
                customerDetails.PriceNo = result.PriceNo;
                _mapper.Map(customerDetails, result);
                //var result = _mapper.Map<TlCustomer>(customerDetails);
                //Customer Profile
                result.ArgCustTypeCd = customerDetails.SalesRespCd == 1 ? "B" : customerDetails.SalesRespCd == 0 ? "F" :
                           customerDetails.SalesRespCd == 7 ? "I" : customerDetails.SalesRespCd == 3 ? "R" : customerDetails.OldCustNo.Contains("DUPL") ? "C" :
                           customerDetails.OldCustNo.Contains("PPGC") ? "H" : string.Empty;
                result.PriceCountryCd = (customerDetails.SalesRespCd == 2 || customerDetails.SalesRespCd == 3) ? "CA" : "US";

                if (result.SalesRespCd == Constants.SIC_CANADA_BRANCH || result.SalesRespCd == Constants.SIC_CANADA_FACTORY_BUYER || result.SalesRespCd == Constants.SIC_PPG_CANADA)//Canadian 
                {
                    result.ProvinceCd = customerDetails.StateCd;
                    // result.Addr3 = result.CityNm + "/" + result.ProvinceCd + "/" + result.ZipCd;
                    result.Addr3 = result.Addr3Text1 + "/" + result.Addr3Text2 + "/" + result.Addr3Text3;
                }
                if (result.SalesRespCd == Constants.SIC_EXPORT)//Export
                {
                    result.Addr3 = result.Addr3Text1 + "/" + result.Addr3Text2 + "/" + result.Addr3Text3;
                    //if (customerDetails.CountryCd == "US")
                    //{
                    //    //NILA -- ADDR3 ISSUE
                    //    // result.Addr3 = result.CityNm + "/" + result.CountryCd + "/" + result.ZipCd;

                    //}
                    //else
                    //    result.Addr3 = result.CityNm + "/" + result.CountryNm + "/" + result.ZipCd;

                }
                result.ArNo = customerDetails.customerProfile.ArNo;
                result.CsrInits = customerDetails.customerProfile.CsrInits;
                result.Contact = customerDetails.customerProfile.Contact;
                result.FaxPhoneNo = customerDetails.FaxPhoneNo;
                result.IntlPhone = customerDetails.customerProfile.IntlPhoneNo;
                result.IntlFax = customerDetails.customerProfile.IntlFax;
                result.PhoneNo = customerDetails.PhoneNo;
                result.EmailAddr = customerDetails.customerProfile.EmailAddr;
                result.AltContact = customerDetails.customerProfile.alternateContact;
                result.AltFax = customerDetails.customerProfile.AddtionalFax;
                result.AltIntlPhone = customerDetails.customerProfile.AddtionalIntlPhoneNo;
                result.AltIntlFax = customerDetails.customerProfile.AddtionalIntlFax;
                result.AltPhoneNo = customerDetails.customerProfile.AddtionalPhoneNo;
                result.AltEmailAddr = customerDetails.customerProfile.AddtionalEmailAddr;
                result.ArgGeoZone = customerDetails.customerProfile.ArgGeoZone;
                result.ArgGeoArea = customerDetails.customerProfile.ArgGeoArea;
                result.InvoiceFormatCd = customerDetails.customerProfile.InvoiceFormatCd;
                result.BranchGeoArea = customerDetails.customerProfile.BranchGeoArea;
                result.CreditRatingCd = customerDetails.customerProfile.CreditRatingCd;
                result.CreditMgrNm = customerDetails.customerProfile.CreditMgrNm;
                result.TopsCode = customerDetails.customerProfile.TopsCodes;
                result.MasterCustNo = customerDetails.MasterCustNo;
                if(!string.IsNullOrEmpty(customerDetails.InforBpNo))
                    result.InforBpNo = customerDetails.InforBpNo;
                if (!string.IsNullOrEmpty(customerDetails.InforAddrNo))
                    result.InforAddrNo = customerDetails.InforAddrNo;
                result.CustNm = _validate.ReplaceSpecialChar(customerDetails.CustNm);
                result.Addr1 = _validate.ReplaceSpecialChar(customerDetails.Addr1);
                result.Addr2 = _validate.ReplaceSpecialChar(customerDetails.Addr2);
                if (result.SalesRespCd == Constants.SIC_CANADA_BRANCH || result.SalesRespCd == Constants.SIC_CANADA_FACTORY_BUYER)
                {
                    result.ProvinceCd = customerDetails.StateCd;
                }
                if (customerDetails.customerProfile?.ArNo != null)
                {
                    var arData = await _customerRepository.GetCustomersAcreDetails((int)customerDetails.customerProfile.ArNo);
                    if (arData != null)
                    {
                        result.PaymtTermsCd = arData.PaymtTermsCd;
                        result.Credit_Limit = arData.OverallCreditLimit ?? customerDetails?.customerProfile?.CreditLimit;
                        result.CreditMgrNm = arData.CreditMgrNm ?? customerDetails?.customerProfile?.CreditMgrNm;
                        result.BillingTerms = arData.CbPaymtTermsCd ?? customerDetails?.customerProfile?.BillingTerms;
                    }
                    else
                    {
                        result.Credit_Limit = customerDetails?.customerProfile?.CreditLimit;
                        result.CreditMgrNm = customerDetails?.customerProfile?.CreditMgrNm;
                        result.BillingTerms = customerDetails?.customerProfile?.BillingTerms;
                    }
                }
                result.UpdateUserIdNo = _userId;
                result.UpdateDt = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                return await _customerRepository.UpdateCustomer(result);
            }
            return true;
        }
        public async Task<string> SaveShiptoCustomerDetails(CustomerShipToViewModel oCusttDetails)
        {
            bool retValueship = false;
            bool retDuplate = false;
            string retValue = "";
            if (oCusttDetails != null)
            {
                oCusttDetails.ShipToNo = await GenerateNewShipToNumber(oCusttDetails.CustNo);
                bool Isvalidated = await ValidateShiptoCustomer(oCusttDetails);
                if (Isvalidated)
                {
                    if ((oCusttDetails.salesRespCd != 7 && oCusttDetails.salesRespCd != 2) ||              //  7	EXPORT,  2- CANADA BRANCH
                        (oCusttDetails.Addr3Text1 != null && oCusttDetails.Addr3Text2 != null && oCusttDetails.Addr3Text3 != null))
                    {
                        var result = _mapper.Map<TlCustomerShipto>(oCusttDetails);
                        result.CustNm = _validate.ReplaceSpecialChar(oCusttDetails.CustNm);
                        result.Addr1 = _validate.ReplaceSpecialChar(oCusttDetails.Addr1);
                        result.Addr2 = _validate.ReplaceSpecialChar(oCusttDetails.Addr2);
                        result.FaxPhoneNo = oCusttDetails.FaxPhoneNo;
                        result.UserId = _userId;
                        result.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                        //NILA - TL-WMS CUSTOMER CHANGES - 18 JUN 2024
                        result.CustomerCategory = oCusttDetails.CustomerCategory;
                        result.PrimaryLocNo = oCusttDetails.PrimaryLocNo;
                        result.SentToWMSInd = Constants.COMMON_NO;
                        result.LastTransactionCd = Constants.WMS_ADD_TRANSACTION_CD;
                        if (result.salesRespCd == Constants.SIC_CANADA_BRANCH || result.salesRespCd == Constants.SIC_CANADA_FACTORY_BUYER || result.salesRespCd == Constants.SIC_PPG_CANADA)//Canadian 
                        {
                            result.ProvinceCd = oCusttDetails.StateCd;
                            result.Addr3 = result.CityNm + "/" + result.ProvinceCd + "/" + result.ZipCd;
                        }
                        if (result.salesRespCd == Constants.SIC_EXPORT)//Export
                        {
                            result.Addr3 = result.CityNm + "/" + result.CountryNm + "/" + result.ZipCd;
                        }
                        if (result.salesRespCd == Constants.SIC_CANADA_BRANCH || result.salesRespCd == Constants.SIC_CANADA_FACTORY_BUYER)
                        {
                            result.ProvinceCd = oCusttDetails.StateCd;
                            retValueship = await _customerRepository.SaveShiptoCustomerDetails(result);// saving Ship TO Customer
                            result.OldShipToNo = GetDuplateKeyword(result.OldShipToNo);
                            result.ShipToNo = await GenerateNewShipToNumber(result.ShipToNo);
                            result.salesRespCd = 8;  // this needs to be got from VALID_PARMS. Change later.                             
                            retDuplate = await _customerRepository.SaveShiptoCustomerDetails(result); // Saving DUPLATE Customer 
                            retValue = retValueship && retDuplate == true ? "" : "Problem occured while saving Duplate Customer";
                        }
                        else
                        {
                            retValueship = await _customerRepository.SaveShiptoCustomerDetails(result);
                            retValue = retValueship == true ? "" : "Problem occured while saving ShipTo Data";
                        }

                        if (oCusttDetails.customerProfile != null)
                        {
                            var exportResult = _mapper.Map<TlCustomerExport>(oCusttDetails.customerProfile);
                            exportResult.ShipToNo = oCusttDetails.ShipToNo;
                            exportResult.OldShipToNo = result.OldShipToNo;
                            exportResult.UserIdNo = _userId;
                            exportResult.InsertDt = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                            retValueship = await _customerRepository.SaveShiptoExportCustomerDetails(exportResult);
                            retValue = retValueship == true ? "" : "Problem occurs while saving Export Data";

                            return retValue;
                        }
                    }

                    else
                        return null;
                }
                else
                    return "Customer Shipto Keyword already exist";
            }
            return "";
        }
        public async Task<bool> ValidateCustomer(CustomerViewModel ocust)
        {
            if (ocust.OldCustNo != null)
            {
                var customers = await _customerRepository.GetCustomersByKeyword(ocust?.OldCustNo);
                if (customers != null && customers.Count() > 0)
                {
                    return false;
                }
            }
            return true;
        }
        public async Task<bool> ValidateShiptoCustomer(CustomerShipToViewModel ocust)
        {
            if (ocust.OldShipToNo != null)
            {
                var customers = await _customerRepository.GetCustomersShiptoListAsync(ocust?.OldShipToNo);
                if (customers != null && customers.Count() > 0)
                {
                    return false;
                }
            }
            return true;
        }
        public async Task<bool> UpdateCustomerShipToDetails(CustomerShipToViewModel oCusttDetails)
        {
            if (oCusttDetails != null)
            {
                var result = await _customerRepository.GetShipToCustomersById(oCusttDetails.ShipToNo);
                oCusttDetails.CustNo = result.CustNo;
                oCusttDetails.SentToOracleInd = result.SentToOracleInd;
                oCusttDetails.LastTransactionCd = result.LastTransactionCd;
                oCusttDetails.SentToWMSInd = result.SentToWMSInd;
                // check LAST_TRANSASACTION_CD VALUE HERE BEFORE MAPPING - NILA - TL- WMS CHANGES 18 JUN 2024
                if (oCusttDetails.LastTransactionCd == Constants.WMS_ADD_TRANSACTION_CD && oCusttDetails.SentToWMSInd == Constants.COMMON_NO)
                    oCusttDetails.LastTransactionCd = Constants.WMS_ADD_TRANSACTION_CD;
                else
                    oCusttDetails.LastTransactionCd = Constants.WMS_UPDATE_TRANSACTION_CD;

                _mapper.Map(oCusttDetails, result);
                result.FaxPhoneNo = oCusttDetails.FaxPhoneNo;
                result.ArgGeoArea = oCusttDetails.customerProfile.ArgGeoArea;
                result.ArgGeoZone = oCusttDetails.customerProfile.ArgGeoZone;
                result.InvoiceFormatCd = oCusttDetails.customerProfile.InvoiceFormatCd;
                result.BranchGeoArea = oCusttDetails.customerProfile.BranchGeoArea;
                result.TopsCode = oCusttDetails.customerProfile.TopsCodes;
                result.Contact = oCusttDetails.customerProfile.Contact;
                result.CsrInits = oCusttDetails.customerProfile.CsrInits;
                result.IntlFax = oCusttDetails.customerProfile.IntlFax;
                result.EmailAddr = oCusttDetails.customerProfile.EmailAddr;
                result.PhoneNo = oCusttDetails.PhoneNo;
                result.IntlPhone = oCusttDetails.customerProfile.IntlPhoneNo;
                result.AltContact = oCusttDetails.customerProfile.alternateContact;
                result.AltFax = oCusttDetails.customerProfile.AddtionalFax;
                result.AltIntlPhone = oCusttDetails.customerProfile.AddtionalIntlPhoneNo;
                result.AltIntlFax = oCusttDetails.customerProfile.AddtionalIntlFax;
                result.AltPhoneNo = oCusttDetails.customerProfile.AddtionalPhoneNo;
                result.AltEmailAddr = oCusttDetails.customerProfile.AddtionalEmailAddr;
                result.CreditRating = oCusttDetails.customerProfile.CreditRatingCd;
                if (!string.IsNullOrEmpty(oCusttDetails.InforBpNo))
                    result.InforBpNo = oCusttDetails.InforBpNo;
                if (!string.IsNullOrEmpty(oCusttDetails.InforAddrNo))
                    result.InforAddrNo = oCusttDetails.InforAddrNo;
                result.CustNm = _validate.ReplaceSpecialChar(oCusttDetails.CustNm);
                result.Addr1 = _validate.ReplaceSpecialChar(oCusttDetails.Addr1);
                result.Addr2 = _validate.ReplaceSpecialChar(oCusttDetails.Addr2);
                result.UpdateUserIdNo = _userId;
                result.UpdateDt = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                //check if state_cd is always 2 chars, UI is sending the wrong state_Cd at times
                /* if(oCusttDetails.StateCd.Length > 2)
                 {
                       var stateDetails = await _customerRepository.GetStateCdByName(oCusttDetails.StateCd);
                     if (stateDetails.Any())
                         oCusttDetails.StateCd = stateDetails.FirstOrDefault().StateCode;
                     else
                         oCusttDetails.StateCd = "XX";

                 }*/
                if (result.salesRespCd == Constants.SIC_CANADA_BRANCH || result.salesRespCd == Constants.SIC_CANADA_FACTORY_BUYER || result.salesRespCd == Constants.SIC_PPG_CANADA)//Canadian 
                {
                    result.ProvinceCd = oCusttDetails.StateCd;
                    result.Addr3 = result.CityNm + "/" + result.ProvinceCd + "/" + result.ZipCd;
                }
                if (result.salesRespCd == Constants.SIC_EXPORT)//Export
                {
                    result.Addr3 = result.CityNm + "/" + result.CountryNm + "/" + result.ZipCd;
                }

                result.DiscountPer = oCusttDetails.DiscountPer;
                //NILA - TL -WMS CUSTOMER CHANGES - 18 JUN 2024
                result.SentToWMSInd = Constants.COMMON_NO;
                result.CustomerCategory = oCusttDetails.CustomerCategory;

                var response = await _customerRepository.UpdateShipToCustomer(result);
                if (response)
                {
                    var export = await _customerRepository.GetCustomersExportDetails(oCusttDetails.ShipToNo);

                    if (export == null)
                    {
                        var exportDetails = _mapper.Map<TlCustomerExport>(oCusttDetails.customerProfile);
                        exportDetails.ShipToNo = oCusttDetails.ShipToNo;
                        exportDetails.OldShipToNo = result.OldShipToNo;
                        exportDetails.UserIdNo = _userId;
                        exportDetails.InsertDt = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                        return await _customerRepository.SaveShiptoExportCustomerDetails(exportDetails);
                    }
                    else
                    {
                        _mapper.Map(oCusttDetails.customerProfile, export);
                        export.OldShipToNo = result.OldShipToNo;
                        export.UpdateUserIdNo = _userId;
                        export.UpdateDt = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                        return await _customerRepository.UpdateShiptoExportCustomerDetails(export);
                    }
                }

            }
            return true;
        }
        public async Task<ActiveDeactiveCustomerValidationViewModel> ActiveDeactiveCustValidation(long custId, int shipTocustomerId = 0)
        {
            ActiveDeactiveCustomerValidationViewModel oDeactive = new ActiveDeactiveCustomerValidationViewModel();

            var shipToCustomers = await _customerRepository.GetShipToCustomer(custId, shipTocustomerId);
            var masterCustomer = await _customerRepository.GetCustomerById(custId);
            var generalCustomer = await _customerRepository.GetGeneralCustomerByMasterCustomerId(custId, shipTocustomerId);
            var orderDetails = await _customerRepository.GetOrdersByCustNo(custId);
            if (shipToCustomers != null && shipToCustomers.Count() > 0)
            {
                oDeactive.ShiptoCustomer = new List<ShiptoCustomers>();
                foreach (var item in shipToCustomers)
                {
                    ShiptoCustomers oship = new ShiptoCustomers();
                    oship.ShiptoId = item.ShipToNo;
                    oship.ShiptoName = item.CustNm;
                    oDeactive.ShiptoCustomer.Add(oship);
                }
            }
            if (generalCustomer != null && generalCustomer.Count() > 0)
            {
                oDeactive.GeneralCustomer = new List<GeneralCustomers>();
                foreach (var item in generalCustomer)
                {
                    GeneralCustomers oGeneral = new GeneralCustomers();
                    oGeneral.CustomerId = item.MasterCustNo;
                    oGeneral.CustomerName = item.CustNm;
                    oDeactive.GeneralCustomer.Add(oGeneral);
                }
            }
            oDeactive.MasterCustomer = masterCustomer?.CustNm;

            if (orderDetails != null && orderDetails.Count() > 0)
            {
                oDeactive.OpenOrder = new List<OpenOrders>();
                foreach (var item in orderDetails)
                {
                    OpenOrders oOpenOrders = new OpenOrders();
                    oOpenOrders.OrderId = item.OrderNo;
                    oOpenOrders.OrderStatus = item.OrderStatusCd;
                    oDeactive.OpenOrder.Add(oOpenOrders);
                }
            }
            return oDeactive;
        }
        public async Task<UpdateResponse> UpdateDeactivateStatus(int custId, StatusFlag isActive)
        {
            if (custId != 0)
            {
                string userId = _userId;
                _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
                var customerObj = await _customerRepository.GetCustomerById(custId);
                if (customerObj != null)
                {
                    customerObj.UpdateUserIdNo = userId;
                    customerObj.UpdateDt = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                    customerObj.ActiveInd = isActive == StatusFlag.Yes ? "Y" : "N";
                    await _customerRepository.UpdateCustomerStatus(customerObj);
                    if (isActive == StatusFlag.No)
                    {
                        //Deactivate Ship TO Customers also
                        var shipToCustomers = await _customerRepository.GetShipToCustomer(customerObj.CustNo, 0);
                        shipToCustomers.ToList().ForEach(x => { x.ActiveInd = "N"; x.UpdateUserIdNo = userId; x.UpdateDt = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result; });
                        await _customerRepository.UpdateShiptoStatus(shipToCustomers);
                    }
                    return new UpdateResponse
                    {
                        Message = "This customer" + (isActive == StatusFlag.Yes ? " has been Activated" : " as well it's ShipTo customers have been Deactivated"),
                        Type = "Master"
                    };
                    //return "Customer is" + (isActive == StatusFlag.Yes ? " Activated" : " Deactivated, as well it's ShipTo Customers");
                }
                else
                {
                    var shiptoObj = await _customerRepository.GetShipToCustomer(custId);
                    shiptoObj.UpdateUserIdNo = userId;
                    shiptoObj.UpdateDt = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                    if (shiptoObj != null)
                    {
                        if (isActive == StatusFlag.Yes)
                        {
                            var customer = await _customerRepository.GetCustomerById(shiptoObj.CustNo);
                            if (customer != null)
                            {
                                if (customer.ActiveInd == "Y")
                                {
                                    // Activate a Ship To , Only if the Master is Active. 
                                    shiptoObj.ActiveInd = isActive == StatusFlag.Yes ? "Y" : "N";
                                    await _customerRepository.UpdateShiptoStatus(shiptoObj);
                                    return new UpdateResponse
                                    {
                                        Message = "Ship TO Customer is Activated",
                                        Type = "ShipTo"
                                    };
                                    //return "Ship TO Customer is Activated";
                                }
                                else
                                {
                                    return new UpdateResponse
                                    {
                                        Message = "Master Customer Needs to be Active to Activate ShipTo Customer",
                                        Type = "ShipTo"
                                    };
                                    //return "Master Customer Needs to be Active to Activate ShipTo Customer";
                                }
                            }
                        }
                        else
                        {
                            shiptoObj.ActiveInd = isActive == StatusFlag.Yes ? "Y" : "N";
                            await _customerRepository.UpdateShiptoStatus(shiptoObj);
                            return new UpdateResponse
                            {
                                Message = "Ship to customer is deactivated",
                                Type = "ShipTo"
                            };
                            //return "Shipto Customer Deactivated";
                        }

                    }
                }
            }
            return null;
        }
        public async Task<DuplateCustomerPromptViewModel> CheckCustomerKeyword(string keyword, bool IsDuplateCheck)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            DuplateCustomerPromptViewModel duplateCustomerCheck = new DuplateCustomerPromptViewModel();
            var customer = await _customerRepository.GetCustomersByKeyword(keyword);
            var shipToCustomer = await _customerRepository.GetCustomersShiptoListAsync(keyword);
            string duplateKeyword = GetDuplateKeyword(keyword);
            if (customer.Count() > 0 || shipToCustomer.Count() > 0)
            {
                duplateCustomerCheck.isValidKeyword = false;
            }
            else
            {
                duplateCustomerCheck.isValidKeyword = true;
            }
            if (IsDuplateCheck)
            {
                var duplateshipToCustomer = await _customerRepository.GetCustomersShiptoListAsync(duplateKeyword);
                if (duplateshipToCustomer.Count() > 0)
                {
                    duplateCustomerCheck.isValidKeyword = false;
                }
            }
            // providing a suggested Keyword.  
            if (duplateCustomerCheck.isValidKeyword == false && IsDuplateCheck)
            {
                var customers = await _customerRepository.GetShipToCustomersByKeyword(keyword, duplateKeyword);
                int maxnumber = Convert.ToInt32(customers.Select(x => x.OldShipToNo.Substring(4)).Max()) + 1;
                duplateCustomerCheck.SuggestedKeyword = keyword.Substring(0, 4) + new String('0', 4 - maxnumber.ToString().Length) + maxnumber.ToString();
            }
            return duplateCustomerCheck;
        }
        private string GetDuplateKeyword(string keyword)
        {
            return Constants.DUPLATE_CUSTOMER_PREFIX + keyword.Substring(4);
        }
        public async Task<bool> CheckCustomerCanBeActivated(int custId)
        {
            var masterCustomer = await _customerRepository.GetCustomerById(custId);
            var shipToCustomers = await _customerRepository.GetCustomersShiptoListAsync(custId);


            if (masterCustomer != null)
            {
                return true;
            }
            else if (shipToCustomers != null && shipToCustomers?.Count() > 0)
            {
                foreach (TlCustomerShipto shipToCustomer in shipToCustomers)
                {
                    var parentCustomer = await _customerRepository.GetCustomerById(shipToCustomer.CustNo);
                    if (parentCustomer.ActiveInd == "Y")
                    {
                        return true;
                    }
                    else
                    { return false; }
                }
            }
            return false;
        }
        public async Task<IEnumerable<ActiveBranchesViewModel>> GetActiveBranches()
        {
            try
            {
                var activeBranchesList = await _customerRepository.GetActiveBranches();
                return _mapper.Map<IEnumerable<ActiveBranchesViewModel>>(activeBranchesList.OrderBy(x => x.LocNo)).ToList();
            }

            catch (Exception)
            {
                throw;
            }
        }
        public async Task<IEnumerable<AreaRegionViewModel>> GetAreaRegion()
        {
            try
            {
                var areaRegion = await _customerRepository.GetAreaRegion();
                return _mapper.Map<IEnumerable<AreaRegionViewModel>>(areaRegion.OrderBy(x => x.AreaCd)).ToList();
            }

            catch (Exception)
            {
                throw;
            }
        }
        public async Task<IEnumerable<AreaViewModel>> GetArea()
        {
            try
            {
                var areaRegion = await _customerRepository.GetArea();
                return _mapper.Map<IEnumerable<AreaViewModel>>(areaRegion.OrderBy(x => x.AreaCd)).ToList();
            }

            catch (Exception)
            {
                throw;
            }
        }
        public async Task<IEnumerable<InvoiceFormatParmViewModel>> GetInvoiceFormat()
        {
            try
            {
                var invoiceFormatParmDetails = await _customerRepository.GetParamsByParamName(Constants.VALID_PARMS_TL_INVOICE_FORMAT_CD);
                return _mapper.Map<IEnumerable<InvoiceFormatParmViewModel>>(invoiceFormatParmDetails).ToList();
            }
            catch (Exception)
            {

                throw;
            }
        }
        public async Task<AcreViewModel> ARNoDetails(long arNo)
        {
            var ArNo = await _customerRepository.GetARNo(arNo);
            if (ArNo != null)
            {
                AcreViewModel ret = _mapper.Map<AcreViewModel>(ArNo);
                return ret;
            }
            return null;
        }
        public async Task<List<ValidParm>> GetValidParmValues(string keyword, string searchParameter)
        {
            var valiParmLst = await _customerRepository.GetValidParmValues(keyword, searchParameter);
            return valiParmLst == null ? null : valiParmLst.ToList();
        }
        public async Task<CustomerComments> GetCustomerComments(long shipToNo)
        {
            var customerComments = await _customerRepository.GetCustomerComments(shipToNo);
            TlCustomerComments comments = customerComments?.FirstOrDefault();
            CustomerComments result = new CustomerComments();
            return _mapper.Map(comments, result);
        }
        public async Task<bool> SaveCustomerComments(CustomerComments custComments)
        {
            TlCustomerComments tlComments = new TlCustomerComments();
            DateTime easterDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;

            Func<string?, string> IsNull = d => d == null ? "" : d;
            if (custComments != null)
            {

                CustomerComments existingComments = await GetCustomerComments(custComments.ShipToNo);
                if (existingComments == null)
                {
                    _mapper.Map(custComments, tlComments);
                    tlComments.ActiveInd = Constants.ACTIVE_IND_Y;
                    tlComments.InsertDt = easterDate;
                    tlComments.UserID = _userId;
                    tlComments.SentToWMSInd = Constants.COMMON_NO;
                    tlComments.LastTransactionCd = Constants.WMS_ADD_TRANSACTION_CD;
                    if (!string.IsNullOrEmpty(tlComments.ShipInstr))
                    {
                        tlComments.LastShipInstrDt = easterDate;
                        tlComments.LastShipUser = _userId;
                    }
                    if (!string.IsNullOrEmpty(tlComments.CarrierInstr))
                    {
                        tlComments.LastCarrierInstrDt = easterDate;
                        tlComments.LastCarrierUser = _userId;
                    }
                    if (!string.IsNullOrEmpty(tlComments.LoadInstr))
                    {
                        tlComments.LastLoadInstrDt = easterDate;
                        tlComments.LastLoadUser = _userId;
                    }
                    if (!string.IsNullOrEmpty(tlComments.PackInstr))
                    {
                        tlComments.LastPackInstrDt = easterDate;
                        tlComments.LastPackUser = _userId;
                    }
                    return await _customerRepository.SaveCustomerComments(tlComments);

                }
                else
                {
                    _mapper.Map(existingComments, tlComments);
                    tlComments.LastUpdateDt = easterDate;
                    tlComments.LastUpdateUserId = _userId;
                    tlComments.SentToWMSInd = Constants.COMMON_NO;
                    tlComments.ActiveInd = Constants.ACTIVE_IND_Y;
                    tlComments.ShipInstr = custComments.ShipInstr;
                    tlComments.CarrierInstr = custComments.CarrierInstr;
                    tlComments.PackInstr = custComments.PackInstr;
                    tlComments.LoadInstr = custComments.LoadInstr;

                    if (existingComments.SentToWMSInd == Constants.COMMON_NO && existingComments.LastTransactionCd == Constants.WMS_ADD_TRANSACTION_CD)
                        tlComments.LastTransactionCd = Constants.WMS_ADD_TRANSACTION_CD;
                    else
                        tlComments.LastTransactionCd = Constants.WMS_UPDATE_TRANSACTION_CD;

                    if (IsNull(existingComments.ShipInstr) != IsNull(custComments.ShipInstr))
                    {
                        tlComments.LastShipInstrDt = easterDate;
                        tlComments.LastShipUser = _userId;
                    }
                    if (IsNull(existingComments.CarrierInstr) != IsNull(custComments.CarrierInstr))
                    {
                        tlComments.LastCarrierInstrDt = easterDate;
                        tlComments.LastCarrierUser = _userId;
                    }
                    if (IsNull(existingComments.LoadInstr) != IsNull(custComments.LoadInstr))
                    {
                        tlComments.LastLoadInstrDt = easterDate;
                        tlComments.LastLoadUser = _userId;
                    }
                    if (IsNull(existingComments.PackInstr) != IsNull(custComments.PackInstr))
                    {
                        tlComments.LastPackInstrDt = easterDate;
                        tlComments.LastPackUser = _userId;
                    }
                    return await _customerRepository.UpdateCustomerComments(tlComments);
                }
            }
            return false;

        }
    }
}
