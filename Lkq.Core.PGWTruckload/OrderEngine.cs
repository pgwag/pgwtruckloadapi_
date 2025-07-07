using AutoMapper;
using Lkq.Core.PGWTruckload.Common;
using Lkq.Core.PGWTruckload.Enum;
using Lkq.Core.PGWTruckload.Interfaces;
using Lkq.Core.PGWTruckload.Services;
using Lkq.Data.PGWTruckload.Interfaces;
using Lkq.Models.PGWTruckload;
using Lkq.Utilities.PGWTruckload;
using Lkq.Utilities.PGWTruckload.Interface;
using Lkq.Utilities.PGWTruckload.Paging;
using Lkq.ViewModel.PGWTruckload;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Lkq.Data.PGWTruckload;
using DocumentFormat.OpenXml.Office2016.Drawing;

namespace Lkq.Core.PGWTruckload
{
    public class OrderEngine : IOrderEngine
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ICacheService _cacheService;
        private readonly IUserService _userService;
        private readonly ILogger<OrderEngine> _logger;
        private readonly IValidate _validate;
        private readonly IOptions<MailSettings> _mailSettings;
        private readonly IUserEngine _userEngine;
        private readonly IConvertDate _convertDate;
        public IConfiguration _configuration { get; }
        /// <summary>
        /// CTOR
        /// </summary>
        /// <param name="mapper"></param>
        /// <param name="customerRepository"></param>
        /// <param name="logger"></param>       
        public OrderEngine(IMapper mapper, IOrderRepository orderRepository, ICacheService cacheService, IUserService userService, ILogger<OrderEngine> logger, ICustomerRepository customerRepository, IHttpContextAccessor httpContextAccessor, IOptions<MailSettings> mailSettings, IValidate validate, IUserEngine userEngine, IConvertDate convertDate, IConfiguration config)
        {
            this._orderRepository = orderRepository;
            this._customerRepository = customerRepository;
            this._mapper = mapper;
            this._httpContextAccessor = httpContextAccessor;
            this._cacheService = cacheService;
            this._userService = userService;
            this._logger = logger;
            this._validate = validate;
            _mailSettings = mailSettings;
            _userEngine = userEngine;
            _convertDate = convertDate;
            _configuration = config;

        }
        public async Task<OrderSummary> GetOrdersListAsync(int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            OrderViewModel objCustomerOrderViewModel = new OrderViewModel();
            var orderDetails = await _orderRepository.GetOrdersListAsync();
            List<OrderViewModel> lstOrderDetails = new List<OrderViewModel>();
            var objOrderViewModel = new OrderSummary();
            foreach (TlCustOrder orderDetail in orderDetails)
            {
                objCustomerOrderViewModel = _mapper.Map<OrderViewModel>(orderDetail);
                lstOrderDetails.Add(objCustomerOrderViewModel);
            }

            orderDetails = ResultFilter<TlCustOrder>(orderDetails);
            var orderByProperty = typeof(OrderViewModel).GetProperty(sortColumn.ToUpper());
            var pagedData = PagedList<OrderViewModel>.ToPagedList(lstOrderDetails, pageNumber,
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
            objOrderViewModel.orderList = pagedData;
            objOrderViewModel.pagingMetaData = pagingMetadata;
            if (objOrderViewModel.orderList.Count > 0)
                return objOrderViewModel;
            else
                return null;

        }
        public async Task<OrderSummary> SearchByOrderNo(int locNo, string orderNo, OrderFilterViewModel filters, Status status, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            if (orderNo != null)
            {
                OrderViewModel objCustomerOrderViewModel = new OrderViewModel();
                string status_str = status.ToString().ToUpper();
                if (status_str == "ADD_ON")
                {
                    status_str = "ADD-ON";
                }
                var orderDetails = await _orderRepository.GetOrdersByOrderNo(orderNo, status_str);
                orderDetails = orderDetails.Where(x => x.LocNo == locNo);
                orderDetails = ResultFilter<TlCustOrder>(orderDetails);
                List<OrderViewModel> lstOrderDetails = new List<OrderViewModel>();
                var objCustomerOrder = new OrderSummary();
                foreach (TlCustOrder orderDetail in orderDetails)
                {
                    objCustomerOrderViewModel = _mapper.Map<OrderViewModel>(orderDetail);
                    lstOrderDetails.Add(objCustomerOrderViewModel);
                }
                if (filters.order_No != null || filters.orderStatus != null || filters.orderDt != null || filters.cust_PO_NO != null || filters.keyword != null || filters.custName != null || filters.city != null || filters.pallets != null)
                {
                    lstOrderDetails = lstOrderDetails.Where(x => filters.order_No != null && x.ORDERNO != null && x.ORDERNO.Contains(filters.order_No) || filters.order_No == null)
                       .Where(x => filters.orderStatus != null && x.ORDERSTATUSCD != null && x.ORDERSTATUSCD.Contains(filters.orderStatus.ToUpper()) || filters.orderStatus == null)
                       .Where(x => filters.orderDt != null && x.ORDERDT != null && Convert.ToDateTime(x.ORDERDT).ToShortDateString() == filters.orderDt || filters.orderDt == null)
                       .Where(x => filters.cust_PO_NO != null && x.CUSTPONO != null && x.CUSTPONO.Contains(filters.cust_PO_NO.ToUpper()) || filters.cust_PO_NO == null)
                       .Where(x => filters.keyword != null && x.OLDSHIPTONO != null && x.OLDSHIPTONO.Contains(filters.keyword.ToUpper()) || filters.keyword == null)
                       .Where(x => filters.custName != null && x.SHIPTOCUSTNM != null && x.SHIPTOCUSTNM.Contains(filters.custName.ToUpper()) || filters.custName == null)
                       .Where(x => filters.city != null && x.SHIPTOCITYNM != null && x.SHIPTOCITYNM.Contains(filters.city.ToUpper()) || filters.city == null)
                       .Where(x => filters.pallets != null && x.ORDERPALLETQTY != null && x.ORDERPALLETQTY == filters.pallets || filters.pallets == null)
                       .ToList();
                }
                var orderByProperty = typeof(OrderViewModel).GetProperty(sortColumn.ToUpper());
                var pagedData = PagedList<OrderViewModel>.ToPagedList(lstOrderDetails, pageNumber,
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
                pagedData.Select(x =>
                {
                    x.ORDERINFO = GetOrderInfo(x.ORDERNO, "OPEN").Result.ToList();
                    return x;
                }).ToList();
                objCustomerOrder.orderList = pagedData;
                objCustomerOrder.pagingMetaData = pagingMetadata;
                //if (objCustomerOrder.orderList.Count > 0)
                return objCustomerOrder;
            }
            else
                return null;
        }
        // Get Order Information
        public async Task<OrderDetailsViewModel> GetOrderInfoByOrderNo(string orderNo, string orderType)
        {
            OrderDetailsViewModel objCustomerOrderViewModel = new OrderDetailsViewModel();
            var orderDetail = await _orderRepository.GetOrderByOrderNo(orderNo);
            List<OrderDetailsViewModel> lstOrderDetails = new List<OrderDetailsViewModel>();
            var lstSalesManName = await _customerRepository.GetParamsByParamName(Constants.VALID_PARMS_SDISALESMANNO);
            if (orderType?.ToUpper() == "CLOSED")
            {
                var ClosedorderDetails = await _orderRepository.GetClosedOrderInfo(orderNo);
                foreach (TlCustOrderHist ClosedorderDetail in ClosedorderDetails)
                {

                    objCustomerOrderViewModel.InvoiceNo = ClosedorderDetail.InvoiceNo;
                    objCustomerOrderViewModel.InvoiceDt = ClosedorderDetail.InvoiceDt;
                    objCustomerOrderViewModel.ShipDt = ClosedorderDetail.ShipDt;
                    objCustomerOrderViewModel.CreditMemoReasonCd = ClosedorderDetail.CreditMemoReasonCd;

                    objCustomerOrderViewModel = _mapper.Map<OrderDetailsViewModel>(ClosedorderDetail);
                    objCustomerOrderViewModel.CustNm = ClosedorderDetail.ShipToCustNm;
                    if (ClosedorderDetail.CreditMemoCd?.ToUpper() == "Y" && ClosedorderDetail.CreditMemoReasonCd != null)
                        objCustomerOrderViewModel.CreditDebitInd = "C";
                    else if (ClosedorderDetail.CreditMemoCd?.ToUpper() == "N" && ClosedorderDetail.CreditMemoReasonCd != null)
                        objCustomerOrderViewModel.CreditDebitInd = "D";
                    if (objCustomerOrderViewModel.CreditMemoReasonCd != null)
                        objCustomerOrderViewModel.CreditMemoReasonDesc = await GetCreditMemoReasonDesc(objCustomerOrderViewModel.CreditMemoReasonCd);

                    var custDetail = await _customerRepository.GetShipToCustomersById((long)ClosedorderDetail.ShipToNo);
                    var countryByCdDetails = await _customerRepository.GetCountryByCd(ClosedorderDetail.ShipToCountryCd);
                    objCustomerOrderViewModel.ShipToCountryNm = countryByCdDetails.FirstOrDefault()?.CountryNm.ToString();
                    var countryCdIsNumeric = int.TryParse(ClosedorderDetail.ShipToCountryCd, out _);
                    if (objCustomerOrderViewModel.ShipToCountryNm == null && countryCdIsNumeric)
                    {
                        var countryByIdDetails = await _customerRepository.GetCountryById(Convert.ToInt32(ClosedorderDetail.ShipToCountryCd));
                        objCustomerOrderViewModel.ShipToCountryNm = countryByIdDetails.FirstOrDefault()?.CountryNm.ToString();
                    }
                    objCustomerOrderViewModel.SalesmanNm = lstSalesManName.FirstOrDefault(x => x.ParmCd.ToString() == custDetail.SalesPersonCd?.ToString())?.ParmDesc;
                    var stateByCdDetails = await _customerRepository.GetStateByCode(ClosedorderDetail.ShipToStateCd);
                    objCustomerOrderViewModel.StateName = ClosedorderDetail.ShipToStateCd == "XX" ? "XX" : stateByCdDetails.FirstOrDefault()?.StateNm;
                    lstOrderDetails.Add(objCustomerOrderViewModel);
                }
            }
            else if (orderType?.ToUpper() == "OPEN" && orderDetail != null)
            {

                objCustomerOrderViewModel.InvoiceNo = orderDetail.InvoiceNo;
                objCustomerOrderViewModel.InvoiceDt = orderDetail.InvoiceDt;
                objCustomerOrderViewModel.ShipDt = orderDetail.ShipDt;
                objCustomerOrderViewModel.CreditMemoReasonCd = orderDetail.CreditMemoReasonCd;

                var custDetail = await _customerRepository.GetShipToCustomersById((long)orderDetail.ShipToNo);
                objCustomerOrderViewModel = _mapper.Map<OrderDetailsViewModel>(orderDetail);
                objCustomerOrderViewModel.CustNm = orderDetail.ShipToCustNm;
                //cHECK FOR CREDIT/DEBIT MEMO
                if (orderDetail.CreditMemoCd?.ToUpper() == "Y" && orderDetail.CreditMemoReasonCd != null)
                    objCustomerOrderViewModel.CreditDebitInd = "C";
                else if (orderDetail.CreditMemoCd?.ToUpper() == "N" && orderDetail.CreditMemoReasonCd != null)
                    objCustomerOrderViewModel.CreditDebitInd = "D";
                if (objCustomerOrderViewModel.CreditMemoReasonCd != null)
                    objCustomerOrderViewModel.CreditMemoReasonDesc = await GetCreditMemoReasonDesc(objCustomerOrderViewModel.CreditMemoReasonCd);

                var countryByCdDetails = await _customerRepository.GetCountryByCd(orderDetail.ShipToCountryCd);
                if (countryByCdDetails.Any())
                    objCustomerOrderViewModel.ShipToCountryNm = countryByCdDetails.FirstOrDefault().CountryNm.ToString();

                var countryCdIsNumeric = int.TryParse(orderDetail.ShipToCountryCd, out _);
                if (objCustomerOrderViewModel.ShipToCountryNm == null && countryCdIsNumeric)
                {
                    var countryByIdDetails = await _customerRepository.GetCountryById(Convert.ToInt32(orderDetail.ShipToCountryCd));
                    objCustomerOrderViewModel.ShipToCountryNm = countryByIdDetails.FirstOrDefault().CountryNm.ToString();
                }
                objCustomerOrderViewModel.SalesmanNm = lstSalesManName.FirstOrDefault(x => x.ParmCd.ToString() == custDetail.SalesPersonCd?.ToString())?.ParmDesc;
                var stateByCdDetails = await _customerRepository.GetStateByCode(orderDetail.ShipToStateCd);
                if (orderDetail.ShipToStateCd != null)
                    objCustomerOrderViewModel.StateName = orderDetail.ShipToStateCd == "XX" ? "XX" : stateByCdDetails?.FirstOrDefault().StateNm;
                lstOrderDetails.Add(objCustomerOrderViewModel);
            }
            if (lstOrderDetails != null && lstOrderDetails.Count != 0)
            {
                return objCustomerOrderViewModel;
            }
            else
            {
                return null;
            }
        }
        public async Task<AltHeaderViewModel> GetAltHeaderInfo(string orderNo, string orderType)
        {
            AltHeaderViewModel objCustomerOrderViewModel = new AltHeaderViewModel();
            var orderDetail = await _orderRepository.GetOrderByOrderNo(orderNo);
            var LeadTimeResult = await _customerRepository.GetParamsByParamName(Constants.VALID_PARMS_ORDER_LEAD_TIME);
            var CustomerTypeResult = await _customerRepository.GetParamsByParamName(Constants.VALID_PARMS_CUSTOMERTYPE);
            List<AltHeaderViewModel> lstOrderDetails = new List<AltHeaderViewModel>();
            if (orderType.ToUpper() == "CLOSED")
            {
                var ClosedorderDetails = await _orderRepository.GetClosedOrderInfo(orderNo);
                foreach (TlCustOrderHist ClosedorderDetail in ClosedorderDetails)
                {
                    var custShipToDetails = await _orderRepository.GetAltHeaderInfo(ClosedorderDetail.ShipToNo);
                    foreach (TlCustomerShipto custshiptoDetail in custShipToDetails)
                    {
                        objCustomerOrderViewModel.FullSteelRackInd = custshiptoDetail.FullSteelRackInd == null && custshiptoDetail.RepackSteelRackInd == null ? string.Empty : custshiptoDetail.FullSteelRackInd + custshiptoDetail.RepackSteelRackInd;
                        if (custshiptoDetail.LeadTmCd != null)
                        {
                            var LeadTimeDesc = LeadTimeResult.Where(p => p.ParmCd == custshiptoDetail.LeadTmCd.ToString()).Select(p => p.ParmDesc);
                            objCustomerOrderViewModel.LeadTimeDsc = LeadTimeDesc == null ? string.Empty : LeadTimeDesc.FirstOrDefault().ToString();
                        }
                        objCustomerOrderViewModel.OrderSourceCd = ClosedorderDetail.OrderSourceCd == null ? string.Empty : ClosedorderDetail.OrderSourceCd;
                        objCustomerOrderViewModel.OrderTypeCd = custshiptoDetail.OrderTypeCd == null ? string.Empty : custshiptoDetail.OrderTypeCd;
                        objCustomerOrderViewModel.ProgramId = ClosedorderDetail.ProgramId == null ? string.Empty : ClosedorderDetail.ProgramId;
                        objCustomerOrderViewModel.OtherARNo = custshiptoDetail.OtherArNo == null ? 0 : custshiptoDetail.OtherArNo;
                        objCustomerOrderViewModel.CustomerType = custshiptoDetail.CustomerType == null ? string.Empty : custshiptoDetail.CustomerType;
                        objCustomerOrderViewModel.ProgramOrderId = ClosedorderDetail.ProgramOrderId == null ? string.Empty : ClosedorderDetail.ProgramOrderId;
                        //objCustomerOrderViewModel.CustomerType = custshiptoDetail.CustomerType == null ? string.Empty : CustomerTypeResult.Where(p => p.ParmCd == custshiptoDetail.CustomerType.ToString()).Select(p => p.ParmDesc).FirstOrDefault().ToString();
                    }

                    lstOrderDetails.Add(objCustomerOrderViewModel);

                }
            }

            else if (orderType.ToUpper() == "OPEN" && orderDetail != null)
            {
                var custShipToDetails = await _orderRepository.GetAltHeaderInfo(orderDetail.ShipToNo);
                foreach (TlCustomerShipto custshiptoDetail in custShipToDetails)
                {
                    objCustomerOrderViewModel.FullSteelRackInd = orderDetail.FullSteelRackInd == null ? string.Empty : orderDetail.FullSteelRackInd;
                    if (orderDetail.LeadTimeDays != null)
                    {
                        var LeadTimeDesc = LeadTimeResult.Where(p => p.ParmCd == orderDetail.LeadTimeDays.ToString()).Select(p => p.ParmDesc);
                        objCustomerOrderViewModel.LeadTimeDsc = LeadTimeDesc == null ? string.Empty : LeadTimeDesc.FirstOrDefault().ToString();
                    }
                    objCustomerOrderViewModel.OrderSourceCd = orderDetail.OrderSourceCd == null ? string.Empty : orderDetail.OrderSourceCd;
                    objCustomerOrderViewModel.OrderTypeCd = orderDetail.OrderTypeCd == null ? string.Empty : orderDetail.OrderTypeCd;
                    objCustomerOrderViewModel.ProgramId = orderDetail.ProgramId == null ? string.Empty : orderDetail.ProgramId;
                    objCustomerOrderViewModel.OtherARNo = custshiptoDetail.OtherArNo == null ? 0 : custshiptoDetail.OtherArNo;
                    objCustomerOrderViewModel.CustomerType = custshiptoDetail.CustomerType == null ? string.Empty : custshiptoDetail.CustomerType;
                    objCustomerOrderViewModel.ProgramOrderId = orderDetail.ProgramOrderId == null ? string.Empty : orderDetail.ProgramOrderId;
                    //objCustomerOrderViewModel.CustomerType = custshiptoDetail.CustomerType == null ? string.Empty : CustomerTypeResult.Where(p => p.ParmCd == custshiptoDetail.CustomerType.ToString()).Select(p => p.ParmDesc).FirstOrDefault().ToString();
                }

                lstOrderDetails.Add(objCustomerOrderViewModel);
            }
            if (lstOrderDetails != null && lstOrderDetails.Count != 0)
            {
                return objCustomerOrderViewModel;
            }
            else
            {
                return null;
            }
        }
        public async Task<LogisticsViewModel> GetLogisticsInfo(string orderNo, string orderType)
        {
            LogisticsViewModel objCustomerOrderViewModel = new LogisticsViewModel();
            var orderDetail = await _orderRepository.GetOrderByOrderNo(orderNo);
            List<LogisticsViewModel> lstOrderDetails = new List<LogisticsViewModel>();
            var abvNames = await _orderRepository.GetCustomerAbvName();

            if (orderType.ToUpper() == "CLOSED")
            {
                var ClosedorderDetails = await _orderRepository.GetClosedOrderInfo(orderNo);
                if (ClosedorderDetails != null)
                {
                    foreach (TlCustOrderHist ClosedorderDetail in ClosedorderDetails)
                    {
                        objCustomerOrderViewModel = _mapper.Map<LogisticsViewModel>(ClosedorderDetail);
                        //objCustomerOrderViewModel.ScheduleTime = ClosedorderDetail.ScheduleTime?.ToString("hh:mm:ss");
                        if (abvNames != null)
                            objCustomerOrderViewModel.CustAbvName = abvNames.Where(y => y.OrderNo == ClosedorderDetail?.OrderNo).FirstOrDefault()?.CustAbvName;
                        lstOrderDetails.Add(objCustomerOrderViewModel);
                    }
                }
            }
            else if (orderType.ToUpper() == "OPEN" && orderDetail != null)
            {
                objCustomerOrderViewModel = _mapper.Map<LogisticsViewModel>(orderDetail);
                objCustomerOrderViewModel.ScheduleTime = orderDetail.ScheduleTime?.ToString("hh:mm:ss");
                if (abvNames != null)
                    objCustomerOrderViewModel.CustAbvName = abvNames.Where(y => y.OrderNo == orderDetail?.OrderNo).FirstOrDefault()?.CustAbvName;
                lstOrderDetails.Add(objCustomerOrderViewModel);
            }

            if (lstOrderDetails != null && lstOrderDetails.Count != 0)
            {
                return objCustomerOrderViewModel;
            }
            else
            {
                return null;
            }
        }

        public async Task<OrderSummary> SearchByCustNo(int locNo, int? custNo, OrderFilterViewModel filters, Status status, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            if (custNo != null)
            {
                OrderViewModel objCustomerOrderViewModel = new OrderViewModel();
                string status_str = status.ToString().ToUpper();
                if (status_str == "ADD_ON")
                {
                    status_str = "ADD-ON";
                }
                var orderDetails = await _orderRepository.GetOrdersByCustNo(custNo, status_str);
                orderDetails = orderDetails.Where(x => x.LocNo == locNo);
                orderDetails = ResultFilter<TlCustOrder>(orderDetails);
                List<OrderViewModel> lstOrderDetails = new List<OrderViewModel>();
                var objCustomerOrder = new OrderSummary();
                foreach (TlCustOrder orderDetail in orderDetails)
                {
                    objCustomerOrderViewModel = _mapper.Map<OrderViewModel>(orderDetail);
                    lstOrderDetails.Add(objCustomerOrderViewModel);
                }
                if (filters.order_No != null || filters.orderStatus != null || filters.orderDt != null || filters.cust_PO_NO != null || filters.keyword != null || filters.custName != null || filters.city != null || filters.pallets != null)
                {
                    lstOrderDetails = lstOrderDetails.Where(x => filters.order_No != null && x.ORDERNO != null && x.ORDERNO.Contains(filters.order_No) || filters.order_No == null)
                       .Where(x => filters.orderStatus != null && x.ORDERSTATUSCD != null && x.ORDERSTATUSCD.Contains(filters.orderStatus.ToUpper()) || filters.orderStatus == null)
                       .Where(x => filters.orderDt != null && x.ORDERDT != null && Convert.ToDateTime(x.ORDERDT).ToShortDateString() == filters.orderDt || filters.orderDt == null)
                       .Where(x => filters.cust_PO_NO != null && x.CUSTPONO != null && x.CUSTPONO.Contains(filters.cust_PO_NO.ToUpper()) || filters.cust_PO_NO == null)
                       .Where(x => filters.keyword != null && x.OLDSHIPTONO != null && x.OLDSHIPTONO.Contains(filters.keyword.ToUpper()) || filters.keyword == null)
                       .Where(x => filters.custName != null && x.SHIPTOCUSTNM != null && x.SHIPTOCUSTNM.Contains(filters.custName.ToUpper()) || filters.custName == null)
                       .Where(x => filters.city != null && x.SHIPTOCITYNM != null && x.SHIPTOCITYNM.Contains(filters.city.ToUpper()) || filters.city == null)
                       .Where(x => filters.pallets != null && x.ORDERPALLETQTY != null && x.ORDERPALLETQTY == filters.pallets || filters.pallets == null)
                       .ToList();
                }
                var orderByProperty = typeof(OrderViewModel).GetProperty(sortColumn.ToUpper());
                var pagedData = PagedList<OrderViewModel>.ToPagedList(lstOrderDetails, pageNumber,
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
                pagedData.Select(x =>
                {
                    x.ORDERINFO = GetOrderInfo(x.ORDERNO, "OPEN").Result.ToList();
                    return x;
                }).ToList();
                objCustomerOrder.orderList = pagedData;
                objCustomerOrder.pagingMetaData = pagingMetadata;
                //if (objCustomerOrder.orderList.Count > 0)
                return objCustomerOrder;
            }
            else
                return null;
        }
        public async Task<OrderSummary> SearchByKeyword(int locNo, string keyword, OrderFilterViewModel filters, Status status, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            if (keyword != null)
            {
                OrderViewModel objCustomerOrderViewModel = new OrderViewModel();
                string status_str = status.ToString().ToUpper();
                if (status_str == "ADD_ON")
                {
                    status_str = "ADD-ON";
                }
                var orderDetails = await _orderRepository.GetOrdersByKeyword(keyword, status_str);
                orderDetails = orderDetails.Where(x => x.LocNo == locNo);
                orderDetails = ResultFilter<TlCustOrder>(orderDetails);
                List<OrderViewModel> lstOrderDetails = new List<OrderViewModel>();
                var objCustomerOrder = new OrderSummary();
                foreach (TlCustOrder orderDetail in orderDetails)
                {
                    objCustomerOrderViewModel = _mapper.Map<OrderViewModel>(orderDetail);
                    lstOrderDetails.Add(objCustomerOrderViewModel);
                }
                if (filters.order_No != null || filters.orderStatus != null || filters.orderDt != null || filters.cust_PO_NO != null || filters.keyword != null || filters.custName != null || filters.city != null || filters.pallets != null)
                {
                    lstOrderDetails = lstOrderDetails.Where(x => filters.order_No != null && x.ORDERNO != null && x.ORDERNO.Contains(filters.order_No) || filters.order_No == null)
                       .Where(x => filters.orderStatus != null && x.ORDERSTATUSCD != null && x.ORDERSTATUSCD.Contains(filters.orderStatus.ToUpper()) || filters.orderStatus == null)
                       .Where(x => filters.orderDt != null && x.ORDERDT != null && Convert.ToDateTime(x.ORDERDT).ToShortDateString() == filters.orderDt || filters.orderDt == null)
                       .Where(x => filters.cust_PO_NO != null && x.CUSTPONO != null && x.CUSTPONO.Contains(filters.cust_PO_NO.ToUpper()) || filters.cust_PO_NO == null)
                       .Where(x => filters.keyword != null && x.OLDSHIPTONO != null && x.OLDSHIPTONO.Contains(filters.keyword.ToUpper()) || filters.keyword == null)
                       .Where(x => filters.custName != null && x.SHIPTOCUSTNM != null && x.SHIPTOCUSTNM.Contains(filters.custName.ToUpper()) || filters.custName == null)
                       .Where(x => filters.city != null && x.SHIPTOCITYNM != null && x.SHIPTOCITYNM.Contains(filters.city.ToUpper()) || filters.city == null)
                       .Where(x => filters.pallets != null && x.ORDERPALLETQTY != null && x.ORDERPALLETQTY == filters.pallets || filters.pallets == null)
                       .ToList();
                }
                var orderByProperty = typeof(OrderViewModel).GetProperty(sortColumn.ToUpper());
                var pagedData = PagedList<OrderViewModel>.ToPagedList(lstOrderDetails, pageNumber,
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
                pagedData.Select(x =>
                {
                    x.ORDERINFO = GetOrderInfo(x.ORDERNO, "OPEN").Result.ToList();
                    return x;
                }).ToList();
                objCustomerOrder.orderList = pagedData;
                objCustomerOrder.pagingMetaData = pagingMetadata;
                //if (objCustomerOrder.orderList.Count > 0)
                return objCustomerOrder;
            }
            else
                return null;
        }
        public async Task<OrderSummary> GetOrdersByStatus(int locNo, Status status, OrderFilterViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            if (!string.IsNullOrEmpty(status.ToString()))
            {
                OrderViewModel objCustomerOrderViewModel = new OrderViewModel();
                string status_str = status.ToString().ToUpper();
                if (status_str == "ADD_ON")
                {
                    status_str = "ADD-ON";
                }
                // NILA - LOC_NO CHANGE
                var orderDetails = await _orderRepository.GetOrdersByStatus(status_str);
                orderDetails = orderDetails.Where(x => x.LocNo == locNo);
                orderDetails = ResultFilter<TlCustOrder>(orderDetails);
                List<OrderViewModel> lstOrderDetails = new List<OrderViewModel>();
                var objCustomerOrder = new OrderSummary();
                foreach (TlCustOrder orderDetail in orderDetails.OrderByDescending(x => x.OrderNo))
                {
                    objCustomerOrderViewModel = _mapper.Map<OrderViewModel>(orderDetail);
                    lstOrderDetails.Add(objCustomerOrderViewModel);
                }
                if (filters.order_No != null || filters.orderStatus != null || filters.orderDt != null || filters.cust_PO_NO != null || filters.keyword != null || filters.custName != null || filters.city != null || filters.pallets != null)
                {
                    lstOrderDetails = lstOrderDetails.Where(x => filters.order_No != null && x.ORDERNO != null && x.ORDERNO.Contains(filters.order_No) || filters.order_No == null)
                       .Where(x => filters.orderStatus != null && x.ORDERSTATUSCD != null && x.ORDERSTATUSCD.Contains(filters.orderStatus.ToUpper()) || filters.orderStatus == null)
                       .Where(x => filters.orderDt != null && x.ORDERDT != null && Convert.ToDateTime(x.ORDERDT).ToShortDateString() == filters.orderDt || filters.orderDt == null)
                       .Where(x => filters.cust_PO_NO != null && x.CUSTPONO != null && x.CUSTPONO.Contains(filters.cust_PO_NO.ToUpper()) || filters.cust_PO_NO == null)
                       .Where(x => filters.keyword != null && x.OLDSHIPTONO != null && x.OLDSHIPTONO.Contains(filters.keyword.ToUpper()) || filters.keyword == null)
                       .Where(x => filters.custName != null && x.SHIPTOCUSTNM != null && x.SHIPTOCUSTNM.Contains(filters.custName.ToUpper()) || filters.custName == null)
                       .Where(x => filters.city != null && x.SHIPTOCITYNM != null && x.SHIPTOCITYNM.Contains(filters.city.ToUpper()) || filters.city == null)
                       .Where(x => filters.pallets != null && x.ORDERPALLETQTY != null && x.ORDERPALLETQTY == filters.pallets || filters.pallets == null)
                       .ToList();
                }
                var orderByProperty = typeof(OrderViewModel).GetProperty(sortColumn.ToUpper());
                var pagedData = PagedList<OrderViewModel>.ToPagedList(lstOrderDetails, pageNumber,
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
                pagedData.Select(x =>
                {
                    x.ORDERINFO = GetOrderInfo(x.ORDERNO, "OPEN").Result.ToList();
                    return x;
                }).ToList();
                objCustomerOrder.orderList = pagedData;
                objCustomerOrder.pagingMetaData = pagingMetadata;
                //if (objCustomerOrder.orderList.Count > 0)
                return objCustomerOrder;
            }
            else
                return null;
        }
        public async Task<OrderSummary> SearchByPartNo(int locNo, string partNo, OrderFilterViewModel filters, Status status, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            if (partNo != null)
            {
                OrderViewModel objCustOrderPartViewModel = new OrderViewModel();
                IEnumerable<TlCustOrder> orderDetailData;
                string status_str = status.ToString().ToUpper();
                int partUid = -999;
                if (status_str == "ADD_ON")
                {
                    status_str = "ADD-ON";
                }
                var objCustomerOrder = new OrderSummary();
                IEnumerable<TlCustOrderPart> partDetails;
                if (partNo.All(char.IsNumber))
                {
                    partUid = Convert.ToInt32(partNo);
                    partDetails = await _orderRepository.GetOrdersbyPartUid(partUid);
                }
                else
                    partDetails = await _orderRepository.GetOrdersByPartNo(partNo);
                var partResult = partDetails.GroupBy(x => x.OrderNo).Select(x => new OrderViewModel
                { ORDERNO = x.FirstOrDefault().OrderNo, PartNo = x.FirstOrDefault().PartNo, PartUidNo = x.FirstOrDefault().PartUidNo, ORDERQTY = x.Sum(c => c.OrderQty), ORIGORDERQTY = x.Sum(c => c.OrigOrderQty) }).ToList();

                //Some order having duplicate part number.So we will avoid duplicate
                // partDetails = partDetails.GroupBy(x => x.OrderNo).Select(x => x.FirstOrDefault()).ToList();
                var orderDetails = await _orderRepository.GetOrdersbyLocNo(locNo);
                if (partNo.All(char.IsNumber))
                {
                    orderDetailData = from pd in partResult
                                      join od in orderDetails on pd.ORDERNO equals od.OrderNo
                                      where pd.PartUidNo == partUid && od.OrderStatusCd == (status_str != "ALLSTATUS" ? status_str : od.OrderStatusCd)
                                      select od;
                }
                else
                {
                    orderDetailData = from pd in partResult
                                      join od in orderDetails on pd.ORDERNO equals od.OrderNo
                                      where pd.PartNo.StartsWith(partNo) && od.OrderStatusCd == (status_str != "ALLSTATUS" ? status_str : od.OrderStatusCd)
                                      select od;
                }

                List<OrderViewModel> lstOrders = new List<OrderViewModel>();
                foreach (TlCustOrder orderDetail in orderDetailData.ToList())
                {
                    objCustOrderPartViewModel = _mapper.Map<OrderViewModel>(orderDetail);
                    var partQty = partResult.Where(x => x.ORDERNO == orderDetail.OrderNo).Select(y => y).FirstOrDefault();
                    objCustOrderPartViewModel.ORDERQTY = partQty.ORDERQTY;
                    objCustOrderPartViewModel.ORIGORDERQTY = partQty.ORIGORDERQTY;
                    lstOrders.Add(objCustOrderPartViewModel);
                }
                if (filters.order_No != null || filters.orderStatus != null || filters.orderDt != null || filters.cust_PO_NO != null || filters.keyword != null || filters.custName != null || filters.city != null || filters.pallets != null || filters.orderQty != null || filters.origOrderQty != null)
                {
                    lstOrders = lstOrders.Where(x => filters.order_No != null && x.ORDERNO != null && x.ORDERNO.Contains(filters.order_No) || filters.order_No == null)
                          .Where(x => filters.orderStatus != null && x.ORDERSTATUSCD != null && x.ORDERSTATUSCD.Contains(filters.orderStatus.ToUpper()) || filters.orderStatus == null)
                          .Where(x => filters.orderDt != null && x.ORDERDT != null && Convert.ToDateTime(x.ORDERDT).ToShortDateString() == filters.orderDt || filters.orderDt == null)
                          .Where(x => filters.cust_PO_NO != null && x.CUSTPONO != null && x.CUSTPONO.Contains(filters.cust_PO_NO.ToUpper()) || filters.cust_PO_NO == null)
                          .Where(x => filters.keyword != null && x.OLDSHIPTONO != null && x.OLDSHIPTONO.Contains(filters.keyword.ToUpper()) || filters.keyword == null)
                          .Where(x => filters.custName != null && x.SHIPTOCUSTNM != null && x.SHIPTOCUSTNM.Contains(filters.custName.ToUpper()) || filters.custName == null)
                          .Where(x => filters.city != null && x.SHIPTOCITYNM != null && x.SHIPTOCITYNM.Contains(filters.city.ToUpper()) || filters.city == null)
                          .Where(x => filters.orderQty != null && x.ORDERQTY != null && x.ORDERQTY == filters.orderQty || filters.orderQty == null)
                          .Where(x => filters.pallets != null && x.ORDERPALLETQTY != null && x.ORDERPALLETQTY == filters.pallets || filters.pallets == null)
                          .Where(x => filters.origOrderQty != null && x.ORIGORDERQTY != null && x.ORIGORDERQTY == filters.origOrderQty || filters.origOrderQty == null)
                          .ToList();
                }
                var orderByProperty = typeof(OrderViewModel).GetProperty(sortColumn.ToUpper());
                var pagedData = PagedList<OrderViewModel>.ToPagedList(lstOrders, pageNumber,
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
                pagedData.Select(x =>
                {
                    x.ORDERINFO = GetOrderInfo(x.ORDERNO, "OPEN").Result.ToList();
                    return x;
                }).ToList();
                objCustomerOrder.orderList = pagedData;
                objCustomerOrder.pagingMetaData = pagingMetadata;
                //if (objCustomerOrder.orderList.Count > 0)
                return objCustomerOrder;
            }
            else
                return null;
        }
        async public Task<OrderExportProfileViewModel> GetCustOrderExportProfile(string orderNo, string orderType)
        {
            OrderExportProfileViewModel objOrderExportProfile = new OrderExportProfileViewModel();
            var orderDetail = await _orderRepository.GetOrderByOrderNo(orderNo);
            var custShipToDetail = await _customerRepository.GetShipToCustomersById((long)orderDetail.ShipToNo);
            List<OrderExportProfileViewModel> lstPartDetails = new List<OrderExportProfileViewModel>();
            if (orderType.ToUpper() == "CLOSED")
            {
                var ClosedorderDetails = await _orderRepository.GetClosedOrderInfo(orderNo);
                foreach (var ClosedorderDetail in ClosedorderDetails)
                {

                    var custExportDetails = await _orderRepository.GetCustOrderExport(orderNo);
                    if (custExportDetails.Count() == 0)
                    {
                        var custDetails = await _orderRepository.GetCustomerExport((long)ClosedorderDetail.ShipToNo);
                        objOrderExportProfile = _mapper.Map<OrderExportProfileViewModel>(custDetails);
                        objOrderExportProfile.ExportShipToCityNm = custShipToDetail.Addr3Text2 == null ? string.Empty : custShipToDetail.Addr3Text2;
                        objOrderExportProfile.ExportShipToCountryCd = custShipToDetail.Addr3Text1 == null ? string.Empty : custShipToDetail.Addr3Text1;
                        objOrderExportProfile.ExportShipToCountryNm = _customerRepository.GetCountryByCd(ClosedorderDetail.ShipToCountryCd).Result.FirstOrDefault()?.CountryNm.ToString();
                        objOrderExportProfile.ExportShipToStateCd = ClosedorderDetail.ShipToStateCd == null ? string.Empty : ClosedorderDetail.ShipToStateCd;
                        objOrderExportProfile.StateName = ClosedorderDetail.ShipToStateCd == "XX" ? "XX" : _customerRepository.GetStateByCode(ClosedorderDetail.ShipToStateCd).Result.FirstOrDefault()?.StateNm;
                        objOrderExportProfile.ContainerType = custDetails.ContainerType == null ? string.Empty : custDetails.ContainerType;
                        objOrderExportProfile.FreightPayment = custDetails.FreightPayment == null ? string.Empty : custDetails.FreightPayment;
                        objOrderExportProfile.IntIncoterm = custDetails.IntIncoterm == null ? string.Empty : custDetails.IntIncoterm;
                        objOrderExportProfile.IntIncotermDescription = custDetails.IntIncotermDesc == null ? string.Empty : custDetails.IntIncotermDesc;
                        objOrderExportProfile.FinalIncoterm = custDetails.FinalIncoterm == null ? string.Empty : custDetails.FinalIncoterm;
                        objOrderExportProfile.FinalIncotermDescription = custDetails.FinalIncotermDesc == null ? string.Empty : custDetails.FinalIncotermDesc;
                        objOrderExportProfile.ShippingContainerMarking1 = custDetails.ShippingContainer1 == null ? string.Empty : custDetails.ShippingContainer1;
                        objOrderExportProfile.ShippingContainerMarking2 = custDetails.ShippingContainer2 == null ? string.Empty : custDetails.ShippingContainer2;
                        objOrderExportProfile.ShippingContainerMarking3 = custDetails.ShippingContainer3 == null ? string.Empty : custDetails.ShippingContainer3;
                        objOrderExportProfile.ShippingContainerMarking4 = custDetails.ShippingContainer4 == null ? string.Empty : custDetails.ShippingContainer4;
                        objOrderExportProfile.ShippingContainerMarking5 = custDetails.ShippingContainer5 == null ? string.Empty : custDetails.ShippingContainer5;
                    }
                    else
                    {
                        foreach (var custExportDetail in custExportDetails)
                        {
                            objOrderExportProfile = _mapper.Map<OrderExportProfileViewModel>(custExportDetail);
                            objOrderExportProfile.ExportShipToCityNm = custShipToDetail.Addr3Text2 == null ? string.Empty : custShipToDetail.Addr3Text2;
                            objOrderExportProfile.ExportShipToCountryCd = custShipToDetail.Addr3Text1 == null ? string.Empty : custShipToDetail.Addr3Text1;
                            objOrderExportProfile.ExportShipToCountryNm = _customerRepository.GetCountryByCd(custExportDetail.ExportShipToCountryCd).Result.FirstOrDefault()?.CountryNm.ToString();
                            objOrderExportProfile.ExportShipToStateCd = custExportDetail.ExportShipToStateCd == null ? string.Empty : custExportDetail.ExportShipToStateCd;
                            objOrderExportProfile.StateName = custExportDetail.ExportShipToStateCd == "XX" ? "XX" : _customerRepository.GetStateByCode(custExportDetail.ExportShipToStateCd).Result.FirstOrDefault()?.StateNm;
                            objOrderExportProfile.ContainerType = custExportDetail.ContainerType == null ? string.Empty : custExportDetail.ContainerType;
                            objOrderExportProfile.FreightPayment = custExportDetail.FreightPayment == null ? string.Empty : custExportDetail.FreightPayment;
                            objOrderExportProfile.IntIncoterm = custExportDetail.IntIncoterm == null ? string.Empty : custExportDetail.IntIncoterm;
                            objOrderExportProfile.IntIncotermDescription = custExportDetail.IntIncotermDesc == null ? string.Empty : custExportDetail.IntIncotermDesc;
                            objOrderExportProfile.FinalIncoterm = custExportDetail.FinalIncoterm == null ? string.Empty : custExportDetail.FinalIncoterm;
                            objOrderExportProfile.FinalIncotermDescription = custExportDetail.FinalIncotermDesc == null ? string.Empty : custExportDetail.FinalIncotermDesc;
                            objOrderExportProfile.ShippingContainerMarking1 = custExportDetail.ShippingContainer1 == null ? string.Empty : custExportDetail.ShippingContainer1;
                            objOrderExportProfile.ShippingContainerMarking2 = custExportDetail.ShippingContainer2 == null ? string.Empty : custExportDetail.ShippingContainer2;
                            objOrderExportProfile.ShippingContainerMarking3 = custExportDetail.ShippingContainer3 == null ? string.Empty : custExportDetail.ShippingContainer3;
                            objOrderExportProfile.ShippingContainerMarking4 = custExportDetail.ShippingContainer4 == null ? string.Empty : custExportDetail.ShippingContainer4;
                            objOrderExportProfile.ShippingContainerMarking5 = custExportDetail.ShippingContainer5 == null ? string.Empty : custExportDetail.ShippingContainer5;
                        }
                    }
                    lstPartDetails.Add(objOrderExportProfile);
                }
            }
            else if (orderType.ToUpper() == "OPEN" && orderDetail != null)
            {
                var custExportDetails = await _orderRepository.GetCustOrderExport(orderNo);
                if (custExportDetails.Count() == 0)
                {
                    var custDetails = await _orderRepository.GetCustomerExport((long)orderDetail.ShipToNo);
                    objOrderExportProfile = _mapper.Map<OrderExportProfileViewModel>(custDetails);
                    objOrderExportProfile.ExportShipToCityNm = custShipToDetail.Addr3Text2 == null ? string.Empty : custShipToDetail.Addr3Text2;
                    objOrderExportProfile.ExportShipToCountryCd = custShipToDetail.Addr3Text1 == null ? string.Empty : custShipToDetail.Addr3Text1;
                    objOrderExportProfile.ExportShipToCountryNm = _customerRepository.GetCountryByCd(orderDetail.ShipToCountryCd).Result.FirstOrDefault()?.CountryNm.ToString();
                    objOrderExportProfile.ExportShipToStateCd = orderDetail.ShipToStateCd == null ? string.Empty : orderDetail.ShipToStateCd;
                    objOrderExportProfile.StateName = orderDetail.ShipToStateCd == "XX" ? "XX" : _customerRepository.GetStateByCode(orderDetail.ShipToStateCd).Result.FirstOrDefault()?.StateNm;
                    objOrderExportProfile.ContainerType = custDetails.ContainerType == null ? string.Empty : custDetails.ContainerType;
                    objOrderExportProfile.FreightPayment = custDetails.FreightPayment == null ? string.Empty : custDetails.FreightPayment;
                    objOrderExportProfile.IntIncoterm = custDetails.IntIncoterm == null ? string.Empty : custDetails.IntIncoterm;
                    objOrderExportProfile.IntIncotermDescription = custDetails.IntIncotermDesc == null ? string.Empty : custDetails.IntIncotermDesc;
                    objOrderExportProfile.FinalIncoterm = custDetails.FinalIncoterm == null ? string.Empty : custDetails.FinalIncoterm;
                    objOrderExportProfile.FinalIncotermDescription = custDetails.FinalIncotermDesc == null ? string.Empty : custDetails.FinalIncotermDesc;
                    objOrderExportProfile.ShippingContainerMarking1 = custDetails.ShippingContainer1 == null ? string.Empty : custDetails.ShippingContainer1;
                    objOrderExportProfile.ShippingContainerMarking2 = custDetails.ShippingContainer2 == null ? string.Empty : custDetails.ShippingContainer2;
                    objOrderExportProfile.ShippingContainerMarking3 = custDetails.ShippingContainer3 == null ? string.Empty : custDetails.ShippingContainer3;
                    objOrderExportProfile.ShippingContainerMarking4 = custDetails.ShippingContainer4 == null ? string.Empty : custDetails.ShippingContainer4;
                    objOrderExportProfile.ShippingContainerMarking5 = custDetails.ShippingContainer5 == null ? string.Empty : custDetails.ShippingContainer5;
                }
                else
                {
                    foreach (var custExportDetail in custExportDetails)
                    {
                        objOrderExportProfile = _mapper.Map<OrderExportProfileViewModel>(custExportDetail);
                        objOrderExportProfile.ExportShipToCityNm = custShipToDetail.Addr3Text2 == null ? string.Empty : custShipToDetail.Addr3Text2;
                        objOrderExportProfile.ExportShipToCountryCd = custShipToDetail.Addr3Text1 == null ? string.Empty : custShipToDetail.Addr3Text1;
                        objOrderExportProfile.ExportShipToCountryNm = _customerRepository.GetCountryByCd(custExportDetail.ExportShipToCountryCd).Result.FirstOrDefault()?.CountryNm.ToString();
                        objOrderExportProfile.ExportShipToStateCd = custExportDetail.ExportShipToStateCd == null ? string.Empty : custExportDetail.ExportShipToStateCd;
                        objOrderExportProfile.StateName = custExportDetail.ExportShipToStateCd == "XX" ? "XX" : _customerRepository.GetStateByCode(custExportDetail.ExportShipToStateCd).Result.FirstOrDefault()?.StateNm;
                        objOrderExportProfile.ContainerType = custExportDetail.ContainerType == null ? string.Empty : custExportDetail.ContainerType;
                        objOrderExportProfile.FreightPayment = custExportDetail.FreightPayment == null ? string.Empty : custExportDetail.FreightPayment;
                        objOrderExportProfile.IntIncoterm = custExportDetail.IntIncoterm == null ? string.Empty : custExportDetail.IntIncoterm;
                        objOrderExportProfile.IntIncotermDescription = custExportDetail.IntIncotermDesc == null ? string.Empty : custExportDetail.IntIncotermDesc;
                        objOrderExportProfile.FinalIncoterm = custExportDetail.FinalIncoterm == null ? string.Empty : custExportDetail.FinalIncoterm;
                        objOrderExportProfile.FinalIncotermDescription = custExportDetail.FinalIncotermDesc == null ? string.Empty : custExportDetail.FinalIncotermDesc;
                        objOrderExportProfile.ShippingContainerMarking1 = custExportDetail.ShippingContainer1 == null ? string.Empty : custExportDetail.ShippingContainer1;
                        objOrderExportProfile.ShippingContainerMarking2 = custExportDetail.ShippingContainer2 == null ? string.Empty : custExportDetail.ShippingContainer2;
                        objOrderExportProfile.ShippingContainerMarking3 = custExportDetail.ShippingContainer3 == null ? string.Empty : custExportDetail.ShippingContainer3;
                        objOrderExportProfile.ShippingContainerMarking4 = custExportDetail.ShippingContainer4 == null ? string.Empty : custExportDetail.ShippingContainer4;
                        objOrderExportProfile.ShippingContainerMarking5 = custExportDetail.ShippingContainer5 == null ? string.Empty : custExportDetail.ShippingContainer5;
                    }
                }
                lstPartDetails.Add(objOrderExportProfile);
            }
            if (lstPartDetails != null && lstPartDetails.Count > 0)
                return objOrderExportProfile;
            else
                return null;
        }
        // get customer order profile
        async public Task<CustOrderProfileViewModel> GetCustOrderProfile(string orderNo, string orderType)
        {
            CustOrderProfileViewModel objOrderExportProfile = new CustOrderProfileViewModel();
            var orderDetail = await _orderRepository.GetOrderByOrderNo(orderNo);
            List<CustOrderProfileViewModel> lstPartDetails = new List<CustOrderProfileViewModel>();
            if (orderType.ToUpper() == "CLOSED")
            {
                var ClosedorderDetails = await _orderRepository.GetClosedOrderInfo(orderNo);
                foreach (var ClosedorderDetail in ClosedorderDetails)
                {
                    var CustomerDetail = await _orderRepository.GetCustOrderProfileHistById(orderNo);
                    if (CustomerDetail == null)
                    {
                        var CustomerDetails = await _customerRepository.GetCustomerById(ClosedorderDetail.CustNo);
                        objOrderExportProfile = _mapper.Map<CustOrderProfileViewModel>(CustomerDetails);
                        objOrderExportProfile.BillingTerms = ClosedorderDetail.PaymtTermsCd == null ? string.Empty : ClosedorderDetail.PaymtTermsCd;
                        objOrderExportProfile.TOPSCodes = CustomerDetails.TopsCode == null ? string.Empty : CustomerDetails.TopsCode;
                    }
                    else
                    {
                        objOrderExportProfile = _mapper.Map<CustOrderProfileViewModel>(CustomerDetail);
                        objOrderExportProfile.ArNo = ClosedorderDetail.ArNo == null ? 0 : ClosedorderDetail.ArNo;
                        objOrderExportProfile.CsrInits = CustomerDetail.CsrInits == null ? string.Empty : CustomerDetail.CsrInits;
                        objOrderExportProfile.Contact = CustomerDetail.Contact == null ? string.Empty : CustomerDetail.Contact;
                        objOrderExportProfile.InforBpNo = CustomerDetail.PhoneNo == null ? 0 : CustomerDetail.PhoneNo;
                        objOrderExportProfile.FaxPhoneNo = CustomerDetail.FaxPhoneNo == null ? 0 : CustomerDetail.FaxPhoneNo;
                        objOrderExportProfile.IntlPhone = CustomerDetail.IntlPhone == null ? 0 : CustomerDetail.IntlPhone;
                        objOrderExportProfile.IntlFax = CustomerDetail.IntlFax == null ? 0 : CustomerDetail.IntlFax;
                        objOrderExportProfile.EmailAddr = CustomerDetail.EmailAddr == null ? string.Empty : CustomerDetail.EmailAddr;
                        objOrderExportProfile.ArgGeoZone = CustomerDetail.ArgGeoZone == null ? string.Empty : CustomerDetail.ArgGeoZone;
                        objOrderExportProfile.ArgGeoArea = CustomerDetail.ArgGeoArea == null ? string.Empty : CustomerDetail.ArgGeoArea;
                        //objOrderExportProfile.InvoiceFormatCd = CustomerDetail.InvoicingFormat == null ? string.Empty : CustomerDetail.InvoicingFormat;
                        objOrderExportProfile.InvoiceFormatCd = _customerRepository.GetInvoiceFormatByparmCd(CustomerDetail.InvoicingFormat, Constants.VALID_PARMS_TL_INVOICE_FORMAT_CD).Result.ToList().FirstOrDefault()?.ParmDesc; // New Column to be created
                        objOrderExportProfile.BranchGeoArea = CustomerDetail.BranchGeoArea == null ? string.Empty : CustomerDetail.BranchGeoArea;
                        objOrderExportProfile.BranchGeoZone = CustomerDetail.BranchGeoZone == null ? string.Empty : CustomerDetail.BranchGeoZone;
                        objOrderExportProfile.CreditRatingCd = CustomerDetail.CreditRatingCd == null ? string.Empty : CustomerDetail.CreditRatingCd;
                        objOrderExportProfile.CreditMgrNm = CustomerDetail.CreditMgrNm == null ? string.Empty : CustomerDetail.CreditMgrNm;
                        objOrderExportProfile.BillingTerms = ClosedorderDetail.PaymtTermsCd == null ? string.Empty : ClosedorderDetail.PaymtTermsCd;
                        objOrderExportProfile.TOPSCodes = CustomerDetail.TopsCode == null ? string.Empty : CustomerDetail.TopsCode;
                    }
                    lstPartDetails.Add(objOrderExportProfile);
                }
            }
            else if (orderType.ToUpper() == "OPEN")
            {
                var CustomerDetail = await _orderRepository.GetCustOrderProfileById(orderNo);
                if (CustomerDetail == null)
                {
                    var CustomerDetails = await _customerRepository.GetCustomerById(Convert.ToInt64(orderDetail.CustNo));
                    objOrderExportProfile = _mapper.Map<CustOrderProfileViewModel>(CustomerDetails);
                    objOrderExportProfile.BillingTerms = orderDetail.PaymtTermsCd == null ? string.Empty : orderDetail.PaymtTermsCd;
                    objOrderExportProfile.TOPSCodes = CustomerDetails.TopsCode == null ? string.Empty : CustomerDetails.TopsCode;
                }
                else
                {
                    objOrderExportProfile.ArNo = orderDetail.ArNo == null ? 0 : orderDetail.ArNo;
                    objOrderExportProfile.CsrInits = CustomerDetail.CsrInits == null ? string.Empty : CustomerDetail.CsrInits;
                    objOrderExportProfile.Contact = CustomerDetail.Contact == null ? string.Empty : CustomerDetail.Contact;
                    objOrderExportProfile.InforBpNo = CustomerDetail.PhoneNo == null ? 0 : CustomerDetail.PhoneNo;
                    objOrderExportProfile.FaxPhoneNo = CustomerDetail.FaxPhoneNo == null ? 0 : CustomerDetail.FaxPhoneNo;
                    objOrderExportProfile.IntlPhone = CustomerDetail.IntlPhone == null ? 0 : CustomerDetail.IntlPhone;
                    objOrderExportProfile.IntlFax = CustomerDetail.IntlFax == null ? 0 : CustomerDetail.IntlFax;
                    objOrderExportProfile.EmailAddr = CustomerDetail.EmailAddr == null ? string.Empty : CustomerDetail.EmailAddr;
                    objOrderExportProfile.ArgGeoZone = CustomerDetail.ArgGeoZone == null ? string.Empty : CustomerDetail.ArgGeoZone;
                    objOrderExportProfile.ArgGeoArea = CustomerDetail.ArgGeoArea == null ? string.Empty : CustomerDetail.ArgGeoArea;
                    //objOrderExportProfile.InvoiceFormatCd = CustomerDetail.InvoicingFormat == null ? string.Empty : CustomerDetail.InvoicingFormat;
                    objOrderExportProfile.InvoiceFormatCd = _customerRepository.GetInvoiceFormatByparmCd(CustomerDetail.InvoicingFormat, Constants.VALID_PARMS_TL_INVOICE_FORMAT_CD).Result.ToList().FirstOrDefault()?.ParmDesc; // New Column to be created
                    objOrderExportProfile.BranchGeoArea = CustomerDetail.BranchGeoArea == null ? string.Empty : CustomerDetail.BranchGeoArea;
                    objOrderExportProfile.BranchGeoZone = CustomerDetail.BranchGeoZone == null ? string.Empty : CustomerDetail.BranchGeoZone;
                    objOrderExportProfile.CreditRatingCd = CustomerDetail.CreditRatingCd == null ? string.Empty : CustomerDetail.CreditRatingCd;
                    objOrderExportProfile.CreditMgrNm = CustomerDetail.CreditMgrNm == null ? string.Empty : CustomerDetail.CreditMgrNm;
                    objOrderExportProfile.BillingTerms = orderDetail.PaymtTermsCd == null ? string.Empty : orderDetail.PaymtTermsCd;
                    objOrderExportProfile.TOPSCodes = CustomerDetail.TopsCode == null ? string.Empty : CustomerDetail.TopsCode;
                    objOrderExportProfile.AltContact = CustomerDetail.AltContact == null ? string.Empty : CustomerDetail.AltContact;
                    objOrderExportProfile.AltEmailAddr = CustomerDetail.AltEmailAddr == null ? string.Empty : CustomerDetail.AltEmailAddr;
                    objOrderExportProfile.AltFax = CustomerDetail.AltFax == null ? string.Empty : CustomerDetail.AltFax;
                    objOrderExportProfile.AltIntlFax = CustomerDetail.AltIntlFax == null ? string.Empty : CustomerDetail.AltIntlFax;
                    objOrderExportProfile.AltIntlPhone = CustomerDetail.AltIntlPhone == null ? string.Empty : CustomerDetail.AltIntlPhone;
                    objOrderExportProfile.AltPhoneNo = CustomerDetail.AltPhoneNo == null ? string.Empty : CustomerDetail.AltPhoneNo;
                    objOrderExportProfile.BillingTerms = string.Empty;
                }
                lstPartDetails.Add(objOrderExportProfile);
            }
            if (lstPartDetails != null && lstPartDetails.Count > 0)
                return objOrderExportProfile;
            else
                return null;
        }
        //Get Order line details
        async public Task<OrderLinesDetailsSummary> GetOrderLinesInfo(string orderNo, string orderType, OrderLinesFilterViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            var objOrderLinesInfo = new OrderLinesViewModel();
            var objOrderLinesSummary = new OrderLinesDetailsSummary();
            List<OrderLinesViewModel> lstOrderLinesDetails = new List<OrderLinesViewModel>();
            var orderDetail = await _orderRepository.GetOrderByOrderNo(orderNo);
            if (orderType.ToUpper() == "CLOSED")
            {
                var ClosedorderDetails = await _orderRepository.GetClosedOrderInfo(orderNo);
                var ClosedOrderDetail = ClosedorderDetails.FirstOrDefault();
                var custOrderCmnts = await _orderRepository.GetOrderLinesInfoFromCmntHist(orderNo);
                var partDetails = await _orderRepository.GetClosedOrderLinesInfo(orderNo);
                var result = partDetails.GroupJoin(custOrderCmnts, TblCustOrderPart => TblCustOrderPart.OrderNo, TblCustOrderCmnt => TblCustOrderCmnt.OrderNo,
                       (TblCustOrderPart, TblCustOrderCmnt) => new { TblCustOrderPart, TblCustOrderCmnt })
                       .Select(m => new OrderLinesViewModel
                       {
                           PARTNO = m.TblCustOrderPart == null ? string.Empty : m.TblCustOrderPart.PartNo,
                           ORDERQTY = m.TblCustOrderPart == null ? 0 : m.TblCustOrderPart.OrderQty,
                           SHIPQTY = m.TblCustOrderPart == null ? 0 : m.TblCustOrderPart.ShipQty,
                           ORIGORDERQTY = m.TblCustOrderPart == null ? 0 : m.TblCustOrderPart.OrigOrderQty,
                           UOMCD = m.TblCustOrderPart == null ? string.Empty : m.TblCustOrderPart.UomCd,
                           PRISMPRICE = m.TblCustOrderPart == null ? 0 : m.TblCustOrderPart.PrismPrice,
                           TLPRICE = m.TblCustOrderPart == null ? 0 : m.TblCustOrderPart.TlPrice,
                           SELLINGPRICE = m.TblCustOrderPart == null ? 0 : m.TblCustOrderPart.SellingPrice,
                           TRADEMARKCD = m.TblCustOrderPart == null ? string.Empty : m.TblCustOrderPart.TrademarkCd,
                           PROGRAMORDERID = ClosedOrderDetail.ProgramOrderId == null ? string.Empty : ClosedOrderDetail.ProgramOrderId,
                           ITEMPONO = m.TblCustOrderPart == null ? string.Empty : m.TblCustOrderPart.ItemPoNo,
                           PARTDESC = m.TblCustOrderPart == null ? string.Empty : m.TblCustOrderPart.PartDesc,
                           CMNTTEXT = custOrderCmnts.Where(x => x.LineNo == m.TblCustOrderPart.LineNo).Select(x => x.CmntText),
                           LINENO = m.TblCustOrderPart.LineNo,
                           BACKORDERQTY = m.TblCustOrderPart == null ? 0 :
                          (m.TblCustOrderPart.OrigOrderQty == null ? 0 : m.TblCustOrderPart.OrigOrderQty) -
                           (m.TblCustOrderPart.OrderQty == null ? 0 : m.TblCustOrderPart.OrderQty),
                           PartFailedDueto = m.TblCustOrderPart == null ? string.Empty : m.TblCustOrderPart.PartFailedDueto,
                           OEMPARTNO = m.TblCustOrderPart == null ? string.Empty : m.TblCustOrderPart.CustPartNo
                       }).ToList();
                var TOTALPRICE = partDetails.Sum(a => a.TlPrice * a.ShipQty);
                objOrderLinesSummary.TOTALPRICE = TOTALPRICE;
                if (filters.part_No != null || filters.order_Qty != null || filters.ship_qty != null || filters.orig_Order_Qty != null || filters.back_Order_Qty != null || filters.uom != null || filters.price != null || filters.program_Order_Id != null || filters.item_PO_NO != null || filters.tradeMark != null || filters.notes != null)
                {
                    result = result.Where(x => filters.part_No != null && x.PARTNO != null && x.PARTNO.Contains(filters.part_No.ToUpper()) || filters.part_No == null)
                       .Where(x => filters.order_Qty != null && x.ORDERQTY != null && x.ORDERQTY == filters.order_Qty || filters.order_Qty == null)
                       .Where(x => filters.orig_Order_Qty != null && x.ORIGORDERQTY != null && x.ORIGORDERQTY == filters.orig_Order_Qty || filters.orig_Order_Qty == null)
                       .Where(x => filters.back_Order_Qty != null && x.BACKORDERQTY == filters.back_Order_Qty || filters.back_Order_Qty == null)
                       .Where(x => filters.uom != null && x.UOMCD != null && x.UOMCD.Contains(filters.uom.ToUpper()) || filters.uom == null)
                       .Where(x => filters.price != null && x.PRISMPRICE != null && x.PRISMPRICE == filters.price || filters.price == null)
                       .Where(x => filters.selling_price != null && x.SELLINGPRICE != null && x.SELLINGPRICE == filters.selling_price || filters.selling_price == null)
                       .Where(x => filters.program_Order_Id != null && x.PROGRAMORDERID != null && x.PROGRAMORDERID.Contains(filters.program_Order_Id.ToUpper()) || filters.program_Order_Id == null)
                       .Where(x => filters.item_PO_NO != null && x.ITEMPONO != null && x.ITEMPONO.Contains(filters.item_PO_NO.ToUpper()) || filters.item_PO_NO == null)
                       .Where(x => filters.tradeMark != null && x.TRADEMARKCD != null && x.TRADEMARKCD.Contains(filters.tradeMark.ToUpper()) || filters.tradeMark == null)
                       .Where(x => filters.notes != null && x.CMNTTEXT != null && x.CMNTTEXT.Any(x => x.ToUpper().Contains(filters.notes.ToUpper())) || filters.notes == null)
                       .Where(x => filters.ship_qty != null && x.SHIPQTY != null && x.SHIPQTY == filters.ship_qty || filters.ship_qty == null)
                       .Where(x => filters.oem_Part_No != null && x.OEMPARTNO != null && x.OEMPARTNO.Contains(filters.oem_Part_No.ToUpper()) || filters.oem_Part_No == null)
                       .ToList();
                }
                PagedList<OrderLinesViewModel> pagedData = new PagedList<OrderLinesViewModel>(result, result.Count, pageNumber, pageSize);
                var orderByProperty = typeof(OrderLinesViewModel).GetProperty(sortColumn.ToUpper());
                if (orderByProperty.PropertyType.Name != nameof(String) && orderByProperty.PropertyType.GetInterface(nameof(IEnumerable<TlCustOrderCmnt>)) != null)
                {

                    pagedData = PagedList<OrderLinesViewModel>.ToPagedList(result, pageNumber,
                       pageSize, sortOrder, x => ((IEnumerable<string>)orderByProperty.GetValue(x)).FirstOrDefault());
                }
                else
                {
                    pagedData = PagedList<OrderLinesViewModel>.ToPagedList(result, pageNumber,
                        pageSize, sortOrder, x => orderByProperty.GetValue(x));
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
                objOrderLinesSummary.orderList = pagedData;
                objOrderLinesSummary.pagingMetaData = pagingMetadata;
                if (objOrderLinesSummary.orderList.Count > 0)
                    return objOrderLinesSummary;
                else
                    return null;

            }
            else if (orderType.ToUpper() == "OPEN" && orderDetail != null)
            {
                var custOrderCmnts = await _orderRepository.GetOrderLinesInfoFromCmnt(orderDetail.OrderNo);
                var partDetails = await _orderRepository.GetCustOrderPartInfo(orderDetail.OrderNo);
                orderDetail.OrigOrderNo = orderDetail.OrigOrderNo == null ? 0 : orderDetail.OrigOrderNo;
                var result = partDetails.GroupJoin(custOrderCmnts, TblCustOrderPart => TblCustOrderPart.OrderNo, TblCustOrderCmnt => TblCustOrderCmnt.OrderNo,
                       (TblCustOrderPart, TblCustOrderCmnt) => new { TblCustOrderPart, TblCustOrderCmnt })
                       .Select(m => new OrderLinesViewModel
                       {
                           PARTNO = m.TblCustOrderPart == null ? string.Empty : m.TblCustOrderPart.PartNo,
                           ORDERQTY = m.TblCustOrderPart == null ? 0 : m.TblCustOrderPart.OrderQty,
                           ORIGORDERQTY = m.TblCustOrderPart == null ? 0 : m.TblCustOrderPart.OrigOrderQty,
                           UOMCD = m.TblCustOrderPart == null ? string.Empty : m.TblCustOrderPart.UomCd,
                           PRISMPRICE = m.TblCustOrderPart == null ? 0 : m.TblCustOrderPart.PrismPrice,
                           TLPRICE = m.TblCustOrderPart == null ? 0 : m.TblCustOrderPart.TlPrice,
                           SELLINGPRICE = m.TblCustOrderPart == null ? 0 : m.TblCustOrderPart.SellingPrice,
                           TRADEMARKCD = m.TblCustOrderPart == null ? string.Empty : m.TblCustOrderPart.TrademarkCd,
                           PROGRAMORDERID = m.TblCustOrderPart.ItemProgramOrderId == null ? string.Empty : m.TblCustOrderPart.ItemProgramOrderId,
                           ITEMPONO = m.TblCustOrderPart == null ? string.Empty : m.TblCustOrderPart.ItemPoNo,
                           PARTDESC = m.TblCustOrderPart == null ? string.Empty : m.TblCustOrderPart.PartDesc,
                           CMNTTEXT = custOrderCmnts.Where(x => x.LineNo == m.TblCustOrderPart.LineNo).Select(x => x.CmntText),
                           LINENO = m.TblCustOrderPart.LineNo,
                           BACKORDERQTY = orderDetail.AllowBackOrders != null ? orderDetail.AllowBackOrders.ToUpper() == "Y" ? m.TblCustOrderPart.OrigOrderQty - m.TblCustOrderPart.OrderQty : 0 : 0,
                           PartFailedDueto = m.TblCustOrderPart == null ? string.Empty : m.TblCustOrderPart.PartFailedDueto,
                           ShowClosedOrderPopup = (partDetails.Count() >= 1 && orderDetail.CreditMemoReasonCd != null &&
                                                  (orderDetail.OrigOrderNo == 0 || orderDetail.OrigOrderNo == null)) || orderDetail.CreditMemoReasonCd == "Y"
                                                  ? false : true,
                           SelectClosedOrder = partDetails.Count() >= 1 && orderDetail.CreditMemoReasonCd != null && orderDetail.CreditMemoReasonCd != "Y" &&
                                                  orderDetail.OrigOrderNo != 0 ? true : false,
                           SHIPQTY = ((orderDetail?.OrderStatusCd == "SHIPPED" || orderDetail?.OrderStatusCd == "INVOICED") & m.TblCustOrderPart != null) ? m.TblCustOrderPart.ShipQty : 0,
                           OEMPARTNO = m.TblCustOrderPart == null ? string.Empty : m.TblCustOrderPart.CustPartNo,
                       }).ToList();
                var TOTALPRICE = partDetails.Sum(a => a.TlPrice * a.OrderQty);
                objOrderLinesSummary.TOTALPRICE = TOTALPRICE;
                if (filters.part_No != null || filters.order_Qty != null || filters.ship_qty != null || filters.orig_Order_Qty != null || filters.back_Order_Qty != null || filters.uom != null || filters.price != null || filters.program_Order_Id != null || filters.item_PO_NO != null || filters.tradeMark != null || filters.notes != null)
                {
                    result = result.Where(x => filters.part_No != null && x.PARTNO != null && x.PARTNO.Contains(filters.part_No.ToUpper()) || filters.part_No == null)
                       .Where(x => filters.order_Qty != null && x.ORDERQTY != null && x.ORDERQTY == filters.order_Qty || filters.order_Qty == null)
                       .Where(x => filters.orig_Order_Qty != null && x.ORIGORDERQTY != null && x.ORIGORDERQTY == filters.orig_Order_Qty || filters.orig_Order_Qty == null)
                       .Where(x => filters.back_Order_Qty != null && x.BACKORDERQTY == filters.back_Order_Qty || filters.back_Order_Qty == null)
                       .Where(x => filters.uom != null && x.UOMCD != null && x.UOMCD.Contains(filters.uom.ToUpper()) || filters.uom == null)
                       .Where(x => filters.price != null && x.PRISMPRICE != null && x.PRISMPRICE == filters.price || filters.price == null)
                       .Where(x => filters.selling_price != null && x.SELLINGPRICE != null && x.SELLINGPRICE == filters.selling_price || filters.selling_price == null)
                       .Where(x => filters.program_Order_Id != null && x.PROGRAMORDERID != null && x.PROGRAMORDERID.Contains(filters.program_Order_Id.ToUpper()) || filters.program_Order_Id == null)
                       .Where(x => filters.item_PO_NO != null && x.ITEMPONO != null && x.ITEMPONO.Contains(filters.item_PO_NO.ToUpper()) || filters.item_PO_NO == null)
                       .Where(x => filters.tradeMark != null && x.TRADEMARKCD != null && x.TRADEMARKCD.Contains(filters.tradeMark.ToUpper()) || filters.tradeMark == null)
                       .Where(x => filters.notes != null && x.CMNTTEXT != null && x.CMNTTEXT.Any(x => x.ToUpper().Contains(filters.notes.ToUpper())) || filters.notes == null)
                       .Where(x => filters.ship_qty != null && x.SHIPQTY != null && x.SHIPQTY == filters.ship_qty || filters.ship_qty == null)
                       .Where(x => filters.oem_Part_No != null && x.OEMPARTNO != null && x.OEMPARTNO.Contains(filters.oem_Part_No.ToUpper()) || filters.oem_Part_No == null)
                       .ToList();
                }

                PagedList<OrderLinesViewModel> pagedData = new PagedList<OrderLinesViewModel>(result, result.Count, pageNumber, pageSize);
                var orderByProperty = typeof(OrderLinesViewModel).GetProperty(sortColumn.ToUpper());
                if (orderByProperty.PropertyType.Name != nameof(String) && orderByProperty.PropertyType.GetInterface(nameof(IEnumerable<TlCustOrderCmnt>)) != null)
                {
                    pagedData = PagedList<OrderLinesViewModel>.ToPagedList(result, pageNumber,
                       pageSize, sortOrder, x => ((IEnumerable<string>)orderByProperty.GetValue(x)).FirstOrDefault());
                }
                else
                {
                    pagedData = PagedList<OrderLinesViewModel>.ToPagedList(result, pageNumber,
                        pageSize, sortOrder, x => orderByProperty.GetValue(x));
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
                objOrderLinesSummary.orderList = pagedData;
                objOrderLinesSummary.pagingMetaData = pagingMetadata;
                if (objOrderLinesSummary.orderList.Count > 0)
                    return objOrderLinesSummary;
                else
                    return null;
            }
            return null;
        }
        async public Task<AIMBOCSViewModel> GetAIMBOCSInfo(string orderNo, string orderType)
        {
            AIMBOCSViewModel objAIMBOCSViewModel = new AIMBOCSViewModel();
            var orderDetail = await _orderRepository.GetOrderByOrderNo(orderNo);
            var loadOrderDetails = await _orderRepository.GetAIMBOCSDetails(orderNo);

            List<AIMBOCSViewModel> lstOrderDetails = new List<AIMBOCSViewModel>();
            if (orderType.ToUpper() == "CLOSED")
            {
                var ClosedorderDetails = await _orderRepository.GetClosedOrderInfo(orderNo);
                var loadOrderHistDetails = await _orderRepository.GetAIMBOCSFromLoadOrderHist(orderNo);
                foreach (var ClosedorderDetail in ClosedorderDetails)
                {
                    var loadDetails = await _orderRepository.GetAIMBOCSFromTlLoadHist(ClosedorderDetail.LoadNo);
                    foreach (TlLoadOrderHist loadOrderHistDetail in loadOrderHistDetails)
                    {
                        foreach (TlLoadHist loadDetail in loadDetails)
                        {
                            objAIMBOCSViewModel = _mapper.Map<AIMBOCSViewModel>(loadDetail);
                            objAIMBOCSViewModel.OrderNo = ClosedorderDetail.OrderNo;
                            objAIMBOCSViewModel.OrderPalletQty = ClosedorderDetail.OrderPalletQty;
                            objAIMBOCSViewModel.InvoiceNo = ClosedorderDetail.InvoiceNo;
                            objAIMBOCSViewModel.OrderWeight = ClosedorderDetail.OrderWgt;
                            objAIMBOCSViewModel.FullPalletPieces = loadOrderHistDetail.FullPalletPieces;
                            objAIMBOCSViewModel.FullPalletPallets = loadOrderHistDetail.FullPalletPallets;
                            objAIMBOCSViewModel.LAMIREPACK = loadOrderHistDetail.LamiRepackPieces;
                            objAIMBOCSViewModel.LAMIPallets = loadOrderHistDetail.LamiRepackPallets;
                            objAIMBOCSViewModel.TEMPREPACK = loadOrderHistDetail.TempRepackPieces;
                            objAIMBOCSViewModel.TEMPREPACKPALLETS = loadOrderHistDetail.TempRepackPallets;
                            objAIMBOCSViewModel.SundryRepack = loadOrderHistDetail.SundryRepackPieces;
                            objAIMBOCSViewModel.SundryPallet = loadOrderHistDetail.SundryRepackPallets;
                            objAIMBOCSViewModel.CC_Pieces = loadOrderHistDetail.CcPieces;
                            objAIMBOCSViewModel.CC_Pallets = loadOrderHistDetail.CcPallets;
                            objAIMBOCSViewModel.EN_Pieces = loadOrderHistDetail.EnvelopePieces;
                            objAIMBOCSViewModel.EN_Pallets = loadOrderHistDetail.EnvelopePallets;
                            objAIMBOCSViewModel.Yellow_Box_Count = loadOrderHistDetail.YellowPallets;
                            objAIMBOCSViewModel.Top_Stack_Count = loadOrderHistDetail.TopStackCount;
                            lstOrderDetails.Add(objAIMBOCSViewModel);

                        }
                    }
                }
            }
            else if (orderType.ToUpper() == "OPEN" && orderDetail != null)
            {
                var loadDetails = await _orderRepository.GetAIMBOCSFromTlLoad(orderDetail.LoadNo);
                foreach (TlLoadOrder loadOrderDetail in loadOrderDetails)
                {
                    foreach (TlLoad loadDetail in loadDetails)
                    {
                        objAIMBOCSViewModel = _mapper.Map<AIMBOCSViewModel>(loadDetail);
                        objAIMBOCSViewModel.OrderNo = orderDetail.OrderNo;
                        objAIMBOCSViewModel.OrderPalletQty = orderDetail.OrderPalletQty;
                        objAIMBOCSViewModel.InvoiceNo = orderDetail.InvoiceNo;
                        objAIMBOCSViewModel.OrderWeight = orderDetail.OrderWgt;
                        objAIMBOCSViewModel.FullPalletPieces = loadOrderDetail.FullPalletPieces;
                        objAIMBOCSViewModel.FullPalletPallets = loadOrderDetail.FullPalletPallets;
                        objAIMBOCSViewModel.LAMIREPACK = loadOrderDetail.LamiRepackPieces;
                        objAIMBOCSViewModel.LAMIPallets = loadOrderDetail.LamiRepackPallets;
                        objAIMBOCSViewModel.TEMPREPACK = loadOrderDetail.TempRepackPieces;
                        objAIMBOCSViewModel.TEMPREPACKPALLETS = loadOrderDetail.TempRepackPallets;
                        objAIMBOCSViewModel.SundryRepack = loadOrderDetail.SundryRepackPieces;
                        objAIMBOCSViewModel.SundryPallet = loadOrderDetail.SundryRepackPallets;
                        objAIMBOCSViewModel.CC_Pieces = loadOrderDetail.CcPieces;
                        objAIMBOCSViewModel.CC_Pallets = loadOrderDetail.CcPallets;
                        objAIMBOCSViewModel.EN_Pieces = loadOrderDetail.EnvelopePieces;
                        objAIMBOCSViewModel.EN_Pallets = Convert.ToInt32(loadOrderDetail.EnvelopePallets);
                        objAIMBOCSViewModel.Yellow_Box_Count = loadOrderDetail.YellowPallets;
                        objAIMBOCSViewModel.Top_Stack_Count = loadOrderDetail.TopStackCount;
                        objAIMBOCSViewModel.AimbocsProcessing = orderDetail.AimbocsProcessing;
                        if (orderDetail.AimbocsProcessing.ToUpper() == "Y")
                        {
                            objAIMBOCSViewModel.Message = "Not all AIMBOCS information has been updated for the Load.";
                        }
                        //objAIMBOCSViewModel.ARGBolId = orderHdrDetail.ArgBolId;
                        lstOrderDetails.Add(objAIMBOCSViewModel);
                    }
                }
            }
            if (lstOrderDetails != null && lstOrderDetails.Count > 0)
                return objAIMBOCSViewModel;
            else
                return null;
        }
        public async Task<CommentNotesSummary> GetCustOrderCommentsByOrderNo(string orderNo, string orderType, commentsNotesFiltersViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            List<CustOrderCmntViewModel> cmntNotesOrderDetails = new List<CustOrderCmntViewModel>();
            var objCommentNotesViewModel = new CustOrderCmntViewModel();
            var objCmntNoteSummary = new CommentNotesSummary();
            var custOrderComments = await _orderRepository.GetOrderLinesInfoFromCmnt(orderNo);
            var orderLevelcmnts = custOrderComments.Where(x => x.LineNo == 99999);
            if (orderLevelcmnts != null && orderLevelcmnts.Count() > 0)
            {
                var custOrderCmnts = from c in orderLevelcmnts
                                     select new CustOrderCmntViewModel
                                     {
                                         OrderNo = c.OrderNo,
                                         LineNo = c.LineNo,
                                         ExtraLineNo = c.ExtraLineNo,
                                         CMNTTYPECD = c.CmntTypeCd,
                                         CMNTTEXT = c.CmntText,
                                         INSERTDT = c.InsertDate
                                     };
                if (filters.cmntText != null || filters.cmntTypeCd != null)
                {
                    custOrderCmnts = custOrderCmnts.Where(x => filters.cmntText != null && x.CMNTTEXT != null && x.CMNTTEXT.Contains(filters.cmntText.ToUpper()) || filters.cmntText == null)
                           .Where(x => filters.cmntTypeCd != null && x.CMNTTYPECD != null && x.CMNTTYPECD.Contains(filters.cmntTypeCd.ToUpper()) || filters.cmntTypeCd == null)
                           .ToList();
                }
                var orderByProperty = typeof(CustOrderCmntViewModel).GetProperty(sortColumn.ToUpper());
                var pagedData = PagedList<CustOrderCmntViewModel>.ToPagedList(custOrderCmnts, pageNumber,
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
                objCmntNoteSummary.CmntNotesList = pagedData;
                objCmntNoteSummary.pagingMetaData = pagingMetadata;
                //if (objCustomerOrder.orderList.Count > 0)
                return objCmntNoteSummary;
            }
            return null;
        }
        public async Task<CommentNotesSummary> GetCustOrderLineCommentsByOrderNo(string orderNo, int lineNo, string orderType, commentsNotesFiltersViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            List<CustOrderCmntViewModel> cmntNotesOrderDetails = new List<CustOrderCmntViewModel>();
            var objCommentNotesViewModel = new CustOrderCmntViewModel();
            var objCmntNoteSummary = new CommentNotesSummary();
            var custOrderComments = await _orderRepository.GetOrderLinesNotesInfoFromCmnt(orderNo, lineNo);
            if (custOrderComments != null && custOrderComments.Count() > 0)
            {
                var custOrderCmnts = from c in custOrderComments
                                     select new CustOrderCmntViewModel
                                     {
                                         OrderNo = c.OrderNo,
                                         CMNTTYPECD = c.CmntTypeCd,
                                         CMNTTEXT = c.CmntText,
                                         LineNo = c.LineNo,
                                         ExtraLineNo = c.ExtraLineNo,
                                         INSERTDT = c.InsertDate
                                     };
                if (filters.cmntText != null || filters.cmntTypeCd != null)
                {
                    custOrderCmnts = custOrderCmnts.Where(x => filters.cmntText != null && x.CMNTTEXT != null && x.CMNTTEXT.Contains(filters.cmntText.ToUpper()) || filters.cmntText == null)
                           .Where(x => filters.cmntTypeCd != null && x.CMNTTYPECD != null && x.CMNTTYPECD.Contains(filters.cmntTypeCd.ToUpper()) || filters.cmntTypeCd == null)
                           .ToList();
                }
                var orderByProperty = typeof(CustOrderCmntViewModel).GetProperty(sortColumn.ToUpper());
                var pagedData = PagedList<CustOrderCmntViewModel>.ToPagedList(custOrderCmnts, pageNumber,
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
                objCmntNoteSummary.CmntNotesList = pagedData;
                objCmntNoteSummary.pagingMetaData = pagingMetadata;
                //if (objCustomerOrder.orderList.Count > 0)
                return objCmntNoteSummary;
            }
            return null;
        }

        public async Task<OrderHeaderInfoViewModel> GetOrderHeaderInfoByOrderNo(string orderNo, string orderType)
        {
            OrderHeaderInfoViewModel objOrderHeaderInfoViewModel = new OrderHeaderInfoViewModel();
            var orderDetail = await _orderRepository.GetOrderByOrderNo(orderNo);
            List<OrderHeaderInfoViewModel> lstOrderDetails = new List<OrderHeaderInfoViewModel>();
            if (orderType.ToUpper() == "CLOSED")
            {
                var ClosedorderDetails = await _orderRepository.GetClosedOrderInfo(orderNo);
                foreach (var ClosedorderDetail in ClosedorderDetails)
                {
                    //  objOrderHeaderInfoViewModel = _mapper.Map<OrderHeaderInfoViewModel>(ClosedorderDetail);
                    objOrderHeaderInfoViewModel.ORDERTYPECD = ClosedorderDetail.OrderTypeCd == null ? string.Empty : ClosedorderDetail.OrderTypeCd;
                    objOrderHeaderInfoViewModel.ORDERSTATUSCD = ClosedorderDetail.OrderStatusCd == null ? string.Empty : ClosedorderDetail.OrderStatusCd;
                    objOrderHeaderInfoViewModel.ORDERDT = ClosedorderDetail.OrderDt;
                    objOrderHeaderInfoViewModel.ORDERPALLETQTY = ClosedorderDetail.OrderPalletQty == null ? 0 : ClosedorderDetail.OrderPalletQty;
                    objOrderHeaderInfoViewModel.SHIPTONO = ClosedorderDetail.ShipToNo == null ? 0 : ClosedorderDetail.ShipToNo;
                    objOrderHeaderInfoViewModel.WEIGHT = ClosedorderDetail.OrderWgt == null ? 0 : ClosedorderDetail.OrderWgt;
                    objOrderHeaderInfoViewModel.CustName = ClosedorderDetail.ShipToNo == null ? "0" : (ClosedorderDetail.ShipToNo + " / " + ClosedorderDetail.OldShipToNo);
                    objOrderHeaderInfoViewModel.CreditMemoInd = ClosedorderDetail.CreditMemoReasonCd == null ? false : true;
                    objOrderHeaderInfoViewModel.ShipDt = ClosedorderDetail.ShipDt;
                    //objOrderHeaderInfoViewModel.AimbocsProcessing = orderDetail.AimbocsProcessing;
                    var ClosedpartDetails = await _orderRepository.GetClosedOrderLinesInfo(orderNo);
                    var TOTALPRICE = new OrderHeaderInfoViewModel { TOTALPRICE = ClosedpartDetails.Sum(a => a.TlPrice * (a.ShipQty == null ? 0 : a.ShipQty)) };
                    objOrderHeaderInfoViewModel.TOTALPRICE = TOTALPRICE.TOTALPRICE;
                    lstOrderDetails.Add(objOrderHeaderInfoViewModel);
                }
            }
            else if (orderType.ToUpper() == "OPEN" && orderDetail != null)
            {
                //  objOrderHeaderInfoViewModel = _mapper.Map<OrderHeaderInfoViewModel>(orderDetail);
                objOrderHeaderInfoViewModel.ORDERTYPECD = orderDetail.OrderTypeCd == null ? string.Empty : orderDetail.OrderTypeCd;
                objOrderHeaderInfoViewModel.ORDERSTATUSCD = orderDetail.OrderStatusCd == null ? string.Empty : orderDetail.OrderStatusCd;
                objOrderHeaderInfoViewModel.ORDERDT = orderDetail.OrderDt;
                objOrderHeaderInfoViewModel.ORDERPALLETQTY = orderDetail.OrderPalletQty == null ? 0 : orderDetail.OrderPalletQty;
                objOrderHeaderInfoViewModel.SHIPTONO = orderDetail.ShipToNo == null ? 0 : orderDetail.ShipToNo;
                objOrderHeaderInfoViewModel.WEIGHT = orderDetail.OrderWgt == null ? 0 : orderDetail.OrderWgt;
                objOrderHeaderInfoViewModel.AimbocsProcessing = orderDetail.AimbocsProcessing;
                objOrderHeaderInfoViewModel.CustName = orderDetail.ShipToNo == null ? "0" : (orderDetail.ShipToNo + " / " + orderDetail.OldShipToNo);
                objOrderHeaderInfoViewModel.CreditMemoInd = orderDetail.CreditMemoReasonCd == null ? false : true;
                objOrderHeaderInfoViewModel.ShipDt = orderDetail.ShipDt;
                objOrderHeaderInfoViewModel.WmsOrderStatusCd = orderDetail.WmsOrderStatusCd;

                var OpenpartDetails = await _orderRepository.GetCustOrderPartInfo(orderNo);
                var totalPrice = new OrderHeaderInfoViewModel { TOTALPRICE = OpenpartDetails.Sum(a => a.TlPrice * a.OrderQty) };
                objOrderHeaderInfoViewModel.TOTALPRICE = totalPrice.TOTALPRICE == null ? 0 : totalPrice.TOTALPRICE;
                lstOrderDetails.Add(objOrderHeaderInfoViewModel);
            }
            if (lstOrderDetails != null && lstOrderDetails.Count > 0)
                return objOrderHeaderInfoViewModel;
            else
                return null;
        }

        public async Task<OrderHistorySummary> GetClosedOrdersByOrderNo(string orderNo, Status status, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            OrderHistorySummary orderHistorySummary = new OrderHistorySummary();
            string status_str = status.ToString().ToUpper();
            if (status_str == "ADD_ON")
            {
                status_str = "ADD-ON";
            }
            if (orderNo != null)
            {
                var orderHistDetails = await _orderRepository.GetClosedOrdersByOrderNo(orderNo, status_str);
                var orderList = _mapper.Map<IEnumerable<OrderHistoryViewModel>>(orderHistDetails);
                var sort = ConvertSort(sortColumn);
                var orderByProperty = typeof(OrderHistoryViewModel).GetProperty(sort.ToUpper());
                var pagedData = PagedList<OrderHistoryViewModel>.ToPagedList(orderList, pageNumber,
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

                orderHistorySummary.orderHistList = pagedData;
                orderHistorySummary.pagingMetaData = pagingMetadata;
                if (orderHistorySummary.orderHistList.Count != 0)
                    return orderHistorySummary;
                else
                    return null;
            }
            return null;
        }

        public async Task<OrderHistorySummary> GetClosedOrdersByCustNo(long custNo, Status status, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            OrderHistorySummary orderHistorySummary = new OrderHistorySummary();
            string status_str = status.ToString().ToUpper();
            if (status_str == "ADD_ON")
            {
                status_str = "ADD-ON";
            }
            if (custNo != 0)
            {
                var orderHistDetails = await _orderRepository.GetClosedOrdersByCustNo(custNo, status_str);
                var orderList = _mapper.Map<IEnumerable<OrderHistoryViewModel>>(orderHistDetails);
                var sort = ConvertSort(sortColumn);
                var orderByProperty = typeof(OrderHistoryViewModel).GetProperty(sort.ToUpper());
                var pagedData = PagedList<OrderHistoryViewModel>.ToPagedList(orderList, pageNumber,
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

                orderHistorySummary.orderHistList = pagedData;
                orderHistorySummary.pagingMetaData = pagingMetadata;
                if (orderHistorySummary.orderHistList.Count != 0)
                    return orderHistorySummary;
                else
                    return null;
            }
            return null;
        }

        public async Task<OrderHistorySummary> GetClosedOrdersByKeyword(string keyword, Status status, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            OrderHistorySummary orderHistorySummary = new OrderHistorySummary();
            string status_str = status.ToString().ToUpper();
            if (status_str == "ADD_ON")
            {
                status_str = "ADD-ON";
            }
            if (keyword != null)
            {
                var orderHistDetails = await _orderRepository.GetClosedOrdersByKeyword(keyword, status_str);
                var orderList = _mapper.Map<IEnumerable<OrderHistoryViewModel>>(orderHistDetails);
                var sort = ConvertSort(sortColumn);
                var orderByProperty = typeof(OrderHistoryViewModel).GetProperty(sort.ToUpper());
                var pagedData = PagedList<OrderHistoryViewModel>.ToPagedList(orderList, pageNumber,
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

                orderHistorySummary.orderHistList = pagedData;
                orderHistorySummary.pagingMetaData = pagingMetadata;
                if (orderHistorySummary.orderHistList.Count != 0)
                    return orderHistorySummary;
                else
                    return null;
            }
            return null;
        }
        public async Task<OrderHistorySummary> GetClosedOrdersByPartNo(string partNo, Status status, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            OrderHistorySummary orderHistorySummary = new OrderHistorySummary();
            string status_str = status.ToString().ToUpper();
            int partUid = -999;
            IEnumerable<TlCustOrderPartHist> orderPartDetails;
            if (status_str == "ADD_ON")
            {
                status_str = "ADD-ON";
            }
            if (partNo != null)
            {
                if (partNo.All(char.IsNumber))
                {
                    partUid = Convert.ToInt32(partNo);
                    orderPartDetails = await _orderRepository.GetClosedOrdersbyPartUid(partUid);
                }
                else
                    orderPartDetails = await _orderRepository.GetClosedOrdersByPartNo(partNo.ToUpper());

                var orders = orderPartDetails.Select(x => x.OrderNo).Distinct().ToList();
                List<OrderHistoryViewModel> lstOrders = new List<OrderHistoryViewModel>();
                var orderHistDetails = await _orderRepository.GetClosedOrderByOrderNo(orders, status_str);
                var orderList = _mapper.Map<IEnumerable<OrderHistoryViewModel>>(orderHistDetails);
                var sort = ConvertSort(sortColumn);
                var orderByProperty = typeof(OrderHistoryViewModel).GetProperty(sort.ToUpper());
                var pagedData = PagedList<OrderHistoryViewModel>.ToPagedList(orderList, pageNumber,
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

                orderHistorySummary.orderHistList = pagedData;
                orderHistorySummary.pagingMetaData = pagingMetadata;
                if (orderHistorySummary.orderHistList.Count != 0)
                    return orderHistorySummary;
                else
                    return null;
            }
            return null;
        }
        public async Task<OrderHistorySummary> GetClosedOrdersByInvoiceNo(long invoiceNo, Status status, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            OrderHistorySummary orderHistorySummary = new OrderHistorySummary();
            string status_str = status.ToString().ToUpper();
            if (status_str == "ADD_ON")
            {
                status_str = "ADD-ON";
            }
            if (invoiceNo != 0)
            {
                var orderHistDetails = await _orderRepository.GetClosedOrdersByInvoiceNo(invoiceNo, status_str);
                var orderList = _mapper.Map<IEnumerable<OrderHistoryViewModel>>(orderHistDetails);
                var sort = ConvertSort(sortColumn);
                var orderByProperty = typeof(OrderHistoryViewModel).GetProperty(sort.ToUpper());
                var pagedData = PagedList<OrderHistoryViewModel>.ToPagedList(orderList, pageNumber,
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

                orderHistorySummary.orderHistList = pagedData;
                orderHistorySummary.pagingMetaData = pagingMetadata;
                if (orderHistorySummary.orderHistList.Count != 0)
                    return orderHistorySummary;
                else
                    return null;
            }
            return null;
        }

        public async Task<OrderHistorySummary> GetClosedOrdersByOrderStatus(string orderStatus, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            OrderHistorySummary orderHistorySummary = new OrderHistorySummary();
            if (orderStatus != null)
            {
                var orderHistDetails = await _orderRepository.GetClosedOrdersByOrderStatus(orderStatus.ToUpper());
                var orderList = _mapper.Map<IEnumerable<OrderHistoryViewModel>>(orderHistDetails);
                var sort = ConvertSort(sortColumn);
                var orderByProperty = typeof(OrderHistoryViewModel).GetProperty(sort.ToUpper());
                var pagedData = PagedList<OrderHistoryViewModel>.ToPagedList(orderList, pageNumber,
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
                orderHistorySummary.orderHistList = pagedData;
                orderHistorySummary.pagingMetaData = pagingMetadata;
                if (orderHistorySummary.orderHistList.Count != 0)
                    return orderHistorySummary;
                else
                    return null;
            }
            return null;
        }

        public async Task<OrderHistorySummary> GetClosedOrdersByInvoiceDate(string startInvoiceDate, string endInvoiceDate, Status status, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            OrderHistorySummary orderHistorySummary = new OrderHistorySummary();
            string status_str = status.ToString().ToUpper();
            if (status_str == "ADD_ON")
            {
                status_str = "ADD-ON";
            }
            if (startInvoiceDate != null && endInvoiceDate != null)
            {
                var orderHistDetails = await _orderRepository.GetClosedOrderByInvoiceDate(startInvoiceDate, endInvoiceDate, status_str);
                var orderList = _mapper.Map<IEnumerable<OrderHistoryViewModel>>(orderHistDetails);
                var orderByProperty = typeof(OrderHistoryViewModel).GetProperty(sortColumn.ToUpper());
                var pagedData = PagedList<OrderHistoryViewModel>.ToPagedList(orderList, pageNumber,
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

                orderHistorySummary.orderHistList = pagedData;
                orderHistorySummary.pagingMetaData = pagingMetadata;
                if (orderHistorySummary.orderHistList.Count != 0)
                    return orderHistorySummary;
                else
                    return null;
            }
            return null;
        }

        public async Task<List<string>> GetPartNosForClosedOrder(string partNo, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            if (partNo != null)
            {
                var partMasterDetails = await _orderRepository.GetPartNo(partNo.ToUpper());
                var partNumber = partMasterDetails.Select(x => x.ArgPartNo).Distinct();
                return partNumber.ToList();
            }
            return null;
        }
        public string ConvertSort(string sort)
        {
            if (sort == "OrderNumber") { sort = "ORDERNO"; }
            else if (sort == "OrderedDate") { sort = "ORDERDT"; }
            else if (sort == "PONo") { sort = "CUSTPONO"; }
            else if (sort == "Status") { sort = "ORDERSTATUSCD"; }
            else if (sort == "Keyword") { sort = "OLDCUSTNO"; }
            else if (sort == "ShipToKeyword") { sort = "OLDSHIPTONO"; }
            else if (sort == "City") { sort = "SHIPTOCITYNM"; }
            else if (sort == "Pallet") { sort = "ORDERPALLETQTY"; }
            else if (sort == "CustomerName") { sort = "SHIPTOCUSTNM"; }
            else if (sort == "InvoiceDate") { sort = "INVOICEDT"; }
            else if (sort == "InvoiceNumber") { sort = "INVOICENO"; }
            else if (sort == "shipToCity") { sort = "SHIPTOCITYNM"; }
            else if (sort == "MaxWt") { sort = "LOADMAXWGT"; }
            else if (sort == "MaxPallet") { sort = "LOADMAXPALLETS"; }
            else if (sort == "DueDate") { sort = "DUEDATE"; }
            return sort;
        }

        public string ConverCombineSort(string sort)
        {
            if (sort == "OrderNo") { sort = "OrderNo"; }
            else if (sort == "CityNm") { sort = "CityNm"; }
            else if (sort == "Keyword") { sort = "Keyword"; }
            else if (sort == "OrderWeight") { sort = "OrderWeight"; }
            else if (sort == "CustPONo") { sort = "CustPONo"; }
            else if (sort == "OrderPalletQty") { sort = "OrderPalletQty"; }
            else if (sort == "OrderStatusCd") { sort = "OrderStatusCd"; }
            else if (sort == "OrderdDt") { sort = "OrderdDt"; }

            return sort;
        }

        public string ConvertTransmitSort(string sort)
        {
            if (sort == "LoadNo") { sort = "LoadNo"; }
            else if (sort == "OrderNo") { sort = "OrderNo"; }
            else if (sort == "CityNm") { sort = "CityNm"; }
            else if (sort == "CustNm") { sort = "CustNm"; }
            else if (sort == "OrderStatusCd") { sort = "OrderStatusCd"; }
            return sort;
        }
        public async Task<BreakOrderSummary> BreakOrderSearch(int locNo, SearchBreakOrdersViewModel breakOrdersViewModel, BreakOrderFiltersViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            BreakOrderSummary orderSummary = new BreakOrderSummary();
            BreakOrdersViewModel ordersList = new BreakOrdersViewModel();
            List<BreakOrdersViewModel> lstOrderViewModel = new List<BreakOrdersViewModel>();
            if (breakOrdersViewModel != null)
            {
                List<TlCustOrder> orderDetails = new List<TlCustOrder>();
                if (breakOrdersViewModel.orderNo != null && breakOrdersViewModel.startDt == null && breakOrdersViewModel.endDt == null)
                {
                    orderDetails = _orderRepository.GetBreakOrdersByOrderNo(breakOrdersViewModel.orderNo, locNo).Result.ToList();
                }
                else if (breakOrdersViewModel.startDt != null && breakOrdersViewModel.endDt != null)
                {
                    orderDetails = _orderRepository.GetOrderByOrderedDate(breakOrdersViewModel.startDt, breakOrdersViewModel.endDt, locNo).Result.ToList();
                    if (breakOrdersViewModel.orderNo != null)
                        orderDetails = orderDetails.Where(x => x.OrderNo == breakOrdersViewModel.orderNo).ToList();
                }

                foreach (var orderDetail in orderDetails)
                {
                    var loadDetail = await _orderRepository.GetAIMBOCSFromTlLoad(orderDetail.LoadNo);
                    var palletDetails = await _orderRepository.GetPartPalletsByOrderNo(orderDetail.OrderNo);
                    if (loadDetail.Any() && palletDetails.Any())
                    {
                        var lstParts = await _orderRepository.GetCustOrderPartInfo(orderDetail.OrderNo);
                        //If order has no part or order qty 0 then don't show this order
                        bool validPartAvailable = lstParts.Any(x => x.OrderQty > 0);
                        if (validPartAvailable)
                        {
                            if (orderDetail.LoadNo != null)
                            {
                                // var loadDetails = await _orderRepository.GetLoadDetailsByLoadNo(orderDetail.LoadNo);
                                ordersList = _mapper.Map<BreakOrdersViewModel>(orderDetail);
                                ordersList.LOADMAXPALLETS = orderDetail.OrderPalletQty;
                                ordersList.LOADMAXWGT = orderDetail.OrderWgt;
                                ordersList.OLDSHIPTONO = orderDetail.OldShipToNo;
                                ordersList.CUSTNO = orderDetail.ShipToNo;
                                ordersList.ORDERDT = orderDetail.OrderDt.Value.ToString("MM/dd/yyyy");

                                lstOrderViewModel.Add(ordersList);
                            }
                        }
                    }
                }

                if (filters.order_No != null || filters.order_StatusCd != null || filters.order_Dt != null || filters.cust_PoNo != null || filters.cust_No != null || filters.load_No != null || filters.old_ShipToNo != null || filters.shipTo_CityNm != null || filters.load_MaxPallets != null || filters.load_MaxWgt != null)
                {
                    lstOrderViewModel = lstOrderViewModel.Where(x => filters.order_No != null && x.ORDERNO != null && x.ORDERNO.Contains(filters.order_No) || filters.order_No == null)
                        .Where(x => filters.order_Dt != null && x.ORDERDT != null && Convert.ToDateTime(x.ORDERDT).ToShortDateString() == filters.order_Dt || filters.order_Dt == null)
                        .Where(x => filters.order_StatusCd != null && x.ORDERSTATUSCD != null && x.ORDERSTATUSCD == filters.order_StatusCd || filters.order_StatusCd == null)
                        .Where(x => filters.cust_PoNo != null && x.CUSTPONO != null && x.CUSTPONO.Contains(filters.cust_PoNo.ToUpper()) || filters.cust_PoNo == null)
                        .Where(x => filters.cust_No != null && x.CUSTNO != null && x.CUSTNO == filters.cust_No || filters.cust_No == null)
                        .Where(x => filters.load_No != null && x.LOADNO != null && x.LOADNO == filters.load_No || filters.load_No == null)
                        .Where(x => filters.old_ShipToNo != null && x.OLDSHIPTONO != null && x.OLDSHIPTONO.Contains(filters.old_ShipToNo.ToUpper()) || filters.old_ShipToNo == null)
                        .Where(x => filters.shipTo_CityNm != null && x.SHIPTOCITYNM != null && x.SHIPTOCITYNM == filters.shipTo_CityNm || filters.shipTo_CityNm == null)
                        .Where(x => filters.load_MaxPallets != null && x.LOADMAXPALLETS != null && x.LOADMAXPALLETS == filters.load_MaxPallets || filters.load_MaxPallets == null)
                        .Where(x => filters.load_MaxWgt != null && x.LOADMAXWGT != null && x.LOADMAXWGT == filters.load_MaxWgt || filters.load_MaxWgt == null)
                        .ToList();
                }
                var sort = ConvertSort(sortColumn);
                var orderByProperty = typeof(BreakOrdersViewModel).GetProperty(sort.ToUpper());
                var pagedData = PagedList<BreakOrdersViewModel>.ToPagedList(lstOrderViewModel, pageNumber,
                pageSize, sortOrder, x => orderByProperty.GetValue(x));
                pagedData.Select(x =>
                {
                    x.ORDERINFO = GetOrderInfo(x.ORDERNO, "OPEN").Result.ToList();
                    return x;
                }).ToList();

                PagingMetadata pagingMetadata = new PagingMetadata()
                {
                    CurrentPage = pagedData.CurrentPage,
                    HasNext = pagedData.HasNext,
                    HasPrevious = pagedData.HasPrevious,
                    PageSize = pagedData.PageSize,
                    TotalCount = pagedData.TotalCount,
                    TotalPages = pagedData.TotalPages
                };

                orderSummary.breakOrderList = pagedData;
                orderSummary.pagingMetaData = pagingMetadata;
                //if (orderHistorySummary.orderHistList.Count != 0)
                return orderSummary;
                //else
                //    return null;
            }
            return null;
        }

        public async Task<OrderHistorySummary> SearchClosedOrders(int locNo, SearchViewModel searchViewModel, OrderHistoryFilterViewModel filters, Status status, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn, bool isReInvoice)
        {
            OrderHistorySummary orderHistorySummary = new OrderHistorySummary();
            List<OrderHistoryViewModel> lstOrderHistoryViewModel = new List<OrderHistoryViewModel>();
            string status_str = status.ToString().ToUpper();
            if (status_str == "ADD_ON")
            {
                status_str = "ADD-ON";
            }
            if (searchViewModel != null)
            {

                if (searchViewModel.orderNo != null)
                {
                    var orderHistDetails = isReInvoice == true ? await _orderRepository.GetClosedReInvoiceOrdersByOrderNo(searchViewModel.orderNo, status_str)
                        : await _orderRepository.GetClosedOrdersByOrderNo(searchViewModel.orderNo, status_str);
                    orderHistDetails = orderHistDetails.Where(x => x.LocNo == locNo);
                    var ordersList = _mapper.Map<IEnumerable<OrderHistoryViewModel>>(orderHistDetails);
                    foreach (var orderList in ordersList)
                        lstOrderHistoryViewModel.Add(orderList);
                }
                else if (searchViewModel.custNo != 0)
                {
                    var orderHistDetails = isReInvoice == true ? await _orderRepository.GetClosedReInvoiceOrdersByCustNo(searchViewModel.custNo, status_str)
                        : await _orderRepository.GetClosedOrdersByCustNo(searchViewModel.custNo, status_str);
                    orderHistDetails = orderHistDetails.Where(x => x.LocNo == locNo);
                    var ordersList = _mapper.Map<IEnumerable<OrderHistoryViewModel>>(orderHistDetails);
                    foreach (var orderList in ordersList)
                        lstOrderHistoryViewModel.Add(orderList);
                }
                else if (searchViewModel.keyword != null)
                {
                    var orderHistDetails = isReInvoice == true ? await _orderRepository.GetClosedReInvoiceOrdersByKeyword(searchViewModel.keyword, status_str)
                        : await _orderRepository.GetClosedOrdersByKeyword(searchViewModel.keyword, status_str);
                    orderHistDetails = orderHistDetails.Where(x => x.LocNo == locNo);
                    var ordersList = _mapper.Map<IEnumerable<OrderHistoryViewModel>>(orderHistDetails);
                    foreach (var orderList in ordersList)
                        lstOrderHistoryViewModel.Add(orderList);
                }
                else if (searchViewModel.partNo != null)
                {
                    // NILA - CLOSED ORDERS , OEM PART SEARCH
                    int partUid = -999;
                    IEnumerable<TlCustOrderPartHist> orderPartDetails;
                    if (searchViewModel.partNo.All(char.IsNumber))
                    {
                        partUid = Convert.ToInt32(searchViewModel.partNo);
                        orderPartDetails = await _orderRepository.GetClosedOrdersbyPartUid(partUid);
                    }
                    else
                        orderPartDetails = await _orderRepository.GetClosedOrdersByPartNo(searchViewModel.partNo);

                    //Get the Order qty and Orig Order Qty
                    var partResult = orderPartDetails.GroupBy(x => x.OrderNo).Select(x => new OrderViewModel
                    { ORDERNO = x.FirstOrDefault().OrderNo, PartNo = x.FirstOrDefault().PartNo, ORDERQTY = x.Sum(c => c.OrderQty), ORIGORDERQTY = x.Sum(c => c.OrigOrderQty) }).ToList();

                    var orders = orderPartDetails.Select(x => x.OrderNo).Distinct();
                    OrderHistoryViewModel orderHistoryViewModel = new OrderHistoryViewModel();
                    var orderHistDetails = isReInvoice == true ? await _orderRepository.GetClosedReInvoiceOrderByOrderNo(orders.ToList(), status_str)
                        : await _orderRepository.GetClosedOrderByOrderNo(orders.ToList(), status_str);
                    orderHistDetails = orderHistDetails.Where(x => x.LocNo == locNo);
                    foreach (TlCustOrderHist orderDetail in orderHistDetails)
                    {
                        orderHistoryViewModel = _mapper.Map<OrderHistoryViewModel>(orderDetail);
                        var partQty = partResult.Where(x => x.ORDERNO == orderDetail.OrderNo).Select(y => y).FirstOrDefault();
                        orderHistoryViewModel.ORDERQTY = partQty.ORDERQTY;
                        orderHistoryViewModel.ORIGORDERQTY = partQty.ORIGORDERQTY;
                        lstOrderHistoryViewModel.Add(orderHistoryViewModel);

                    }
                }
                else if (searchViewModel.invoiceNo != 0)
                {
                    var orderHistDetails = isReInvoice == true ? await _orderRepository.GetClosedReInvoiceOrdersByInvoiceNo(searchViewModel.invoiceNo, status_str)
                        : await _orderRepository.GetClosedOrdersByInvoiceNo(searchViewModel.invoiceNo, status_str);
                    orderHistDetails = orderHistDetails.Where(x => x.LocNo == locNo);
                    var ordersList = _mapper.Map<IEnumerable<OrderHistoryViewModel>>(orderHistDetails);
                    foreach (var orderList in ordersList)
                        lstOrderHistoryViewModel.Add(orderList);
                }
                else if (searchViewModel.startInvoiceDate != null && searchViewModel.endInvoiceDate != null)
                {
                    var orderHistDetails = isReInvoice == true ? await _orderRepository.GetClosedReInvoiceOrderByInvoiceDate(searchViewModel.startInvoiceDate, searchViewModel.endInvoiceDate, status_str)
                        : await _orderRepository.GetClosedOrderByInvoiceDate(searchViewModel.startInvoiceDate, searchViewModel.endInvoiceDate, status_str);
                    orderHistDetails = orderHistDetails.Where(x => x.LocNo == locNo);
                    var ordersList = _mapper.Map<IEnumerable<OrderHistoryViewModel>>(orderHistDetails);
                    foreach (var orderList in ordersList)
                        lstOrderHistoryViewModel.Add(orderList);
                }
                if (filters.order_No != null || filters.invoice_Dt != null || filters.invoice_No != null || filters.order_Dt != null || filters.cust_PONo != null || filters.cust_Keyword != null || filters.custName != null || filters.city != null || filters.pallet != null || filters.orderStatus != null || filters.origOrderQty != null || filters.orderQty != null)
                {
                    lstOrderHistoryViewModel = lstOrderHistoryViewModel.Where(x => filters.order_No != null && x.ORDERNO != null && x.ORDERNO.Contains(filters.order_No) || filters.order_No == null)
                        .Where(x => filters.invoice_No != null && x.INVOICENO != null && x.INVOICENO == filters.invoice_No || filters.invoice_No == null)
                        .Where(x => filters.invoice_Dt != null && x.INVOICEDT != null && Convert.ToDateTime(x.INVOICEDT).ToShortDateString() == filters.invoice_Dt || filters.invoice_Dt == null)
                        .Where(x => filters.order_Dt != null && x.ORDERDT != null && Convert.ToDateTime(x.ORDERDT).ToShortDateString() == filters.order_Dt || filters.order_Dt == null)
                        .Where(x => filters.orderStatus != null && x.ORDERSTATUSCD != null && x.ORDERSTATUSCD == filters.orderStatus || filters.orderStatus == null)
                        .Where(x => filters.cust_PONo != null && x.CUSTPONO != null && x.CUSTPONO.Contains(filters.cust_PONo.ToUpper()) || filters.cust_PONo == null)
                        .Where(x => filters.cust_Keyword != null && x.OLDSHIPTONO != null && x.OLDSHIPTONO.Contains(filters.cust_Keyword.ToUpper()) || filters.cust_Keyword == null)
                        .Where(x => filters.custName != null && x.SHIPTOCUSTNM != null && x.SHIPTOCUSTNM.Contains(filters.custName.ToUpper()) || filters.custName == null)
                        .Where(x => filters.city != null && x.SHIPTOCITYNM != null && x.SHIPTOCITYNM.Contains(filters.city.ToUpper()) || filters.city == null)
                        .Where(x => filters.pallet != null && x.ORDERPALLETQTY != null && x.ORDERPALLETQTY == filters.pallet || filters.pallet == null)
                         .Where(x => filters.orderQty != null && x.ORDERQTY != null && x.ORDERQTY == filters.orderQty || filters.orderQty == null)
                          .Where(x => filters.origOrderQty != null && x.ORIGORDERQTY != null && x.ORIGORDERQTY == filters.origOrderQty || filters.origOrderQty == null)
                        .ToList();
                }
                var sort = ConvertSort(sortColumn);
                var orderByProperty = typeof(OrderHistoryViewModel).GetProperty(sort.ToUpper());
                foreach (var lst in lstOrderHistoryViewModel)
                {
                    lst.ORDERDT = DateTime.Parse(lst.ORDERDT?.ToString("yyyy-MM-dd"));
                    lst.INVOICEDT = DateTime.Parse(lst.INVOICEDT?.ToString("yyyy-MM-dd"));
                }
                var pagedData = PagedList<OrderHistoryViewModel>.ToPagedList(lstOrderHistoryViewModel, pageNumber,
                pageSize, sortOrder, x => orderByProperty.GetValue(x));
                pagedData.Select(x =>
                {
                    x.ORDERINFO = GetOrderInfo(x.ORDERNO, "CLOSED").Result.ToList();
                    return x;
                }).ToList();

                PagingMetadata pagingMetadata = new PagingMetadata()
                {
                    CurrentPage = pagedData.CurrentPage,
                    HasNext = pagedData.HasNext,
                    HasPrevious = pagedData.HasPrevious,
                    PageSize = pagedData.PageSize,
                    TotalCount = pagedData.TotalCount,
                    TotalPages = pagedData.TotalPages
                };

                orderHistorySummary.orderHistList = pagedData;
                orderHistorySummary.pagingMetaData = pagingMetadata;
                //if (orderHistorySummary.orderHistList.Count != 0)
                return orderHistorySummary;
                //else
                //    return null;
            }
            return null;
        }

        public async Task<int> GenerateNewOrderNumber()
        {
            return Convert.ToInt32(await _validate.GenerateNewOrderNumber());
        }

        public async Task<long?> GenerateNewInvoiceNumber()
        {
            var maxLoadNumber = await _orderRepository.GetInvoiceNo();
            maxLoadNumber = maxLoadNumber + 1;
            return maxLoadNumber;
        }
        public async Task<string> GenerateReInvoice(string orderNo)
        {
            var orderHistDetails = await _orderRepository.GetClosedOrderByOrderNumber(orderNo);
            if (orderHistDetails.Any() && orderHistDetails.FirstOrDefault().CreditMemoReasonCd != null)

                return await ReinvoiceCreditMemo(orderNo);


            bool retInsertValue = false;
            bool isOrderLineSaved = false;
            var orderCmntModel = new List<TlCustOrderCmnt>();
            int newOderNo = 0;
            string newCreditMemoOderNo = string.Empty;


            var ClosedpartDetails = await _orderRepository.GetClosedOrderLinesInfo(orderNo);
            if (orderHistDetails.Any())
            {
                newCreditMemoOderNo = await CreateOrder(orderHistDetails.FirstOrDefault(), Constants.ACTIVE_IND_Y);
                await CreateCustOrderProfile(orderNo, newCreditMemoOderNo);
                await CreateCustExport(orderNo, newCreditMemoOderNo);

                int lineNoCount = 0;


                if (!string.IsNullOrEmpty(newCreditMemoOderNo))
                {
                    List<TlCustOrderPart> lstPart = new List<TlCustOrderPart>();
                    foreach (var ClosedpartDetail in ClosedpartDetails)
                    {
                        var partDetails = _mapper.Map<TlCustOrderPart>(ClosedpartDetail);
                        partDetails.OrderNo = newCreditMemoOderNo.ToString();
                        partDetails.OrderQty = ClosedpartDetail.OrderQty == null ? null : Convert.ToInt16(ClosedpartDetail.OrderQty * -1);
                        partDetails.OrigOrderQty = ClosedpartDetail.OrigOrderQty == null ? null : Convert.ToInt16(ClosedpartDetail.OrigOrderQty * -1);
                        partDetails.ReleaseQty = ClosedpartDetail.ReleaseQty == null ? null : Convert.ToInt16(ClosedpartDetail.ReleaseQty * -1);
                        partDetails.ShipQty = ClosedpartDetail.ShipQty == null ? null : Convert.ToInt16(ClosedpartDetail.ShipQty * -1);
                        partDetails.CreditQty = ClosedpartDetail.CreditQty == null ? null : Convert.ToInt16(ClosedpartDetail.CreditQty * -1);
                        partDetails.TotShipQty = ClosedpartDetail.TotShipQty == null ? null : Convert.ToInt16(ClosedpartDetail.TotShipQty * -1);
                        partDetails.UserId = await _userService.GetLoggedOnUserId();
                        if (partDetails.LineNo == 99999)
                        {
                            lineNoCount = lineNoCount + 1;
                        }
                        lstPart.Add(partDetails);
                    }
                    isOrderLineSaved = await _orderRepository.SaveOrderPart(lstPart);
                    if (isOrderLineSaved == true)
                    {
                        var lineItemCount = _orderRepository.GetOrderLinesInfoFromCmnt(newCreditMemoOderNo.ToString()).Result.ToList().
                                        Where(x => x.LineNo == 99999).Count();
                        orderCmntModel.Add(new TlCustOrderCmnt
                        {
                            OrderNo = newCreditMemoOderNo.ToString(),
                            LineNo = 99999,
                            ExtraLineNo = lineItemCount + 1,
                            CmntTypeCd = "/",
                            CmntText = "UNINVOICE OF ORDER" + "     " + orderNo,
                            UserId = await _userService.GetLoggedOnUserId(),
                            InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result

                        });
                        await _orderRepository.SaveOrderPartComnts(orderCmntModel);
                        await SendOrdersforPricing(newCreditMemoOderNo.ToString());
                        //New open order
                        //var newOderNo = await GenerateNewOrderNumber();

                        var orderDetail = _mapper.Map<IEnumerable<OrderAltHeaderViewModel>>(orderHistDetails).FirstOrDefault();
                        orderDetail.OrderStatusCd = Constants.ORDERSTATUSNEW;
                        orderDetail.InvoicedInd = "N";
                        orderDetail.InvoiceHoldInd = "N";
                        orderDetail.HoldCd = false;
                        orderDetail.InvoicePdfCreateDt = null;
                        orderDetail.InvoicePdfFileNm = null;
                        orderDetail.InvoicePdfProcDt = null;
                        orderDetail.InvoicePrintDt = null;
                        orderDetail.InvoiceDt = null;
                        orderDetail.InvoiceNo = 0;
                        orderDetail.PreInvoiceNo = 0;
                        orderDetail.CustomerName = orderDetail.ShipToCustNm;
                        var newordersDetails = await SaveOrderDetails(orderDetail);
                        newOderNo = newordersDetails.OrderNo;
                        orderHistDetails.FirstOrDefault().OrderNo = newOderNo.ToString();
                        if (newordersDetails.OrderNo > 0)
                        {
                            lstPart.Clear();
                            foreach (var ClosedpartDetail in ClosedpartDetails)
                            {
                                var partDetails = _mapper.Map<TlCustOrderPart>(ClosedpartDetail);
                                partDetails.OrderNo = orderDetail.OrderNo.ToString();
                                partDetails.UserId = await _userService.GetLoggedOnUserId();
                                lstPart.Add(partDetails);
                            }
                            retInsertValue = await _orderRepository.SaveOrderPart(lstPart);
                            if (retInsertValue == true)
                            {
                                var custOrderCmntHistDetails = await _orderRepository.GetOrderLinesInfoFromCmntHist(orderNo);
                                if (custOrderCmntHistDetails.ToList().Count > 0)
                                {
                                    foreach (var custOrderCmntHistDetail in custOrderCmntHistDetails)
                                    {
                                        orderCmntModel = new List<TlCustOrderCmnt>();
                                        orderCmntModel.Add(new TlCustOrderCmnt
                                        {
                                            OrderNo = newOderNo.ToString(),
                                            LineNo = Convert.ToInt32(custOrderCmntHistDetail.LineNo),
                                            ExtraLineNo = Convert.ToInt32(custOrderCmntHistDetail.ExtraLineNo),
                                            CmntTypeCd = custOrderCmntHistDetail.CmntTypeCd,
                                            CmntText = custOrderCmntHistDetail.CmntText,
                                            UserId = await _userService.GetLoggedOnUserId(),
                                            InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result
                                        });
                                    }
                                    await _orderRepository.SaveOrderPartComnts(orderCmntModel);
                                }

                                orderCmntModel = new List<TlCustOrderCmnt>();
                                var lineItemCount1 = _orderRepository.GetOrderLinesInfoFromCmnt(orderDetail.OrderNo.ToString()).Result.ToList().
                                        Where(x => x.LineNo == 99999).Count();
                                orderCmntModel.Add(new TlCustOrderCmnt
                                {
                                    OrderNo = orderDetail.OrderNo.ToString(),
                                    LineNo = 99999,
                                    ExtraLineNo = lineItemCount1 + 1,
                                    CmntTypeCd = "/",
                                    CmntText = "REINVOICE OF ORDER" + "     " + orderNo,
                                    UserId = await _userService.GetLoggedOnUserId(),
                                    InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result
                                });

                                await _orderRepository.SaveOrderPartComnts(orderCmntModel);
                            }
                            await SendOrderDetailsToAimbocs(Convert.ToString(newordersDetails.OrderNo));
                            // Call Pricing job
                            await SendOrdersforPricing(Convert.ToString(newordersDetails.OrderNo));
                        }
                    }
                }
            }
            if (isOrderLineSaved == true && retInsertValue == true)
            {
                return string.Format("Order ({0}) reinvoiced to new {1},{2}", orderNo, newCreditMemoOderNo, newOderNo);
            }

            return string.Empty;
        }
        public async Task<OrderDetailsAltViewModel> SaveOrderDetails(OrderAltHeaderViewModel orderDetails)
        {
            bool retValue = false;
            bool resLoad = false;
            bool resExport = false;
            TlLoad tlLoad = new TlLoad();
            OrderDetailsAltViewModel orderDetailsAltViewModel = new OrderDetailsAltViewModel();
            if (orderDetails != null)
            {
                if (orderDetails.CreditMemoCd.ToUpper() == "Y")
                {
                    var parameters = new OracleParameter("result", OracleDbType.Decimal, null, System.Data.ParameterDirection.Output);
                    orderDetails.InvoiceNo = await _orderRepository.GetInvoiceNextSequenceValue(parameters);
                    orderDetails.PreInvoiceNo = orderDetails.InvoiceNo;
                    //orderDetails.InvoiceDt = DateTime.Now.Date;
                }                //Default Values



                var shiptoDetails = await _orderRepository.GetAltHeaderInfo(orderDetails.ShipToNo);
                orderDetails.CustNo = shiptoDetails.Where(x => x.ShipToNo == orderDetails.ShipToNo).FirstOrDefault().CustNo;
                var CustDetails = await _customerRepository.GetCustomerById((long)orderDetails.CustNo);


                orderDetails.OrderNo = await GenerateNewOrderNumber();
                //orderDetails.LoadNo = await GenerateNewLoadNumber();
                orderDetails.OrderStatusCd = Status.New.ToString().ToUpper();
                orderDetails.OldShipToNo = shiptoDetails.Where(x => x.ShipToNo == orderDetails.ShipToNo).FirstOrDefault().OldShipToNo;
                orderDetails.ShipToCustNm = _validate.ReplaceSpecialChar(orderDetails.CustomerName);
                //orderDetails.ShipToCustNm = shiptoDetails.Where(x => x.ShipToNo == orderDetails.ShipToNo).FirstOrDefault().CustNm;
                orderDetails.ShipToAddr1 = shiptoDetails.Where(x => x.ShipToNo == orderDetails.ShipToNo).FirstOrDefault().Addr1;
                orderDetails.ShipToAddr2 = shiptoDetails.Where(x => x.ShipToNo == orderDetails.ShipToNo).FirstOrDefault().Addr2;
                orderDetails.ShipToAddr3 = shiptoDetails.Where(x => x.ShipToNo == orderDetails.ShipToNo).FirstOrDefault().Addr3;
                orderDetails.BillToNo = shiptoDetails.Where(x => x.ShipToNo == orderDetails.ShipToNo).FirstOrDefault().BillToNo;
                orderDetails.TopsCode = shiptoDetails.Where(x => x.ShipToNo == orderDetails.ShipToNo).FirstOrDefault().TopsCode;
                orderDetails.ShipToCountryCd = orderDetails.ShipToCountryCd ?? shiptoDetails.Where(x => x.ShipToNo == orderDetails.ShipToNo).FirstOrDefault().CountryCd;
                orderDetails.ShipToCityNm = orderDetails.ShipToCityNm ?? shiptoDetails.Where(x => x.ShipToNo == orderDetails.ShipToNo).FirstOrDefault().CityNm;
                orderDetails.ShipToStateCd = orderDetails.ShipToStateCd ?? shiptoDetails.Where(x => x.ShipToNo == orderDetails.ShipToNo).FirstOrDefault().StateCd;
                orderDetails.OldBillToNo = CustDetails.OldCustNo;
                orderDetails.OldCustNo = CustDetails.OldCustNo;
                orderDetails.ArNo = CustDetails.ArNo;
                orderDetails.ArCustNo = (int)CustDetails.CustNo;
                orderDetails.PaymtTermsCd = CustDetails.PaymtTermsCd;
                orderDetails.AllowBackOrders = CustDetails.AllowBackOrders;
                // orderDetails.LocNo = 329;
                // tlLoad.LoadNo = orderDetails.LoadNo;
                tlLoad.ActiveInd = "Y";
                if (orderDetails.InvoicedInd == "N" && orderDetails.InvoiceHoldInd == "N" && orderDetails.CreditMemoCd == "Y")
                {
                    orderDetails.OrderStatusCd = Constants.ORDERSTATUSSHIPPED;
                }

                orderDetails.OrderDt = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                var result = _mapper.Map<TlCustOrder>(orderDetails);

                //Default values
                if (orderDetails.CreditMemoCd.ToUpper() != "Y")
                {
                    result.PreInvoiceNo = 0;
                    result.InvoiceNo = 0;
                    result.ContainerChgAmt = 0;
                    result.FreightAmt = 0;
                    result.FreightSurchargeAmt = 0;
                    result.TariffChgAmt = 0;
                }

                result.HoldCd = false;
                result.OrigOrderNo = 0;
                result.InvoiceHoldInd = Constants.ACTIVE_IND_N;
                result.EstimateInd = Constants.ACTIVE_IND_N;
                result.DirectShipCd = Constants.ACTIVE_IND_N;
                result.MiscChgAmt = 0;
                result.AddOn1Amt = 0;
                result.AddOn2Amt = 0;
                result.AddOn3Amt = 0;
                result.LastLoadDt = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                result.OrigCreditMemoCd = Constants.ACTIVE_IND_N;
                result.InlandFreightAmt = 0;
                result.DelSurchGstAmt = 0;
                result.DelSurchTaxAmt = 0;
                result.RepackTaxAmt = 0;
                result.RepackGstAmt = 0;
                result.ContainerGstAmt = 0;
                result.ContainerTaxAmt = 0;

                result.RetPalletCd = orderDetails.FullSteelRackInd;
                result.OrderPalletQty = 0;
                result.OrderTakenByNm = "ARG";
                //JIRA TL-19  -- START
                result.RemitToNm = CustDetails.CustNm;
                result.RemitToAddr1 = CustDetails.Addr1;
                result.RemitToAddr2 = CustDetails.Addr2;
                result.RemitToCountryCd = CustDetails.CountryCd;
                result.RemitToCityNm = CustDetails.CityNm;
                result.RemitToZipCd = CustDetails.ZipCd;
                result.RemitToStateCd = CustDetails.StateCd;//JIRA TL-19  -- END
                result.UserId = await _userService.GetLoggedOnUserId();
                result.SoldToCustNm = CustDetails.CustNm;
                result.SoldToAddr1 = CustDetails.Addr1;
                result.SoldToAddr2 = CustDetails.Addr2;
                result.SoldToAddr3 = CustDetails.Addr3;
                result.SoldToCityNm = CustDetails.CityNm;
                result.SoldToCountryCd = CustDetails.CountryCd;
                result.SoldToStateCd = CustDetails.StateCd;
                result.SoldToZipCd = CustDetails.ZipCd;
                tlLoad.LoadMaxPallets = shiptoDetails.FirstOrDefault().MaxPalletQty;
                tlLoad.LoadMaxWgt = shiptoDetails.FirstOrDefault().MaxWgtQty;
                tlLoad.UserId = await _userService.GetLoggedOnUserId();
                tlLoad.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                resLoad = await _orderRepository.SaveLoadDetails(tlLoad);
                result.LoadNo = tlLoad.LoadNo;

                retValue = await _orderRepository.SaveOrderDetails(result);



                if (orderDetails.OrderTypeCd == Constants.ORDER_TYPECD_EXP)
                {
                    var exportDetails = _orderRepository.GetCustExport((long)orderDetails.ShipToNo);
                    if (exportDetails.Result.Count() != 0)
                    {
                        var exportResult = exportDetails.Result.FirstOrDefault();
                        var resExportDetails = _mapper.Map<TlCustOrderExport>(exportResult);
                        resExportDetails.OrderNo = orderDetails.OrderNo.ToString();
                        resExportDetails.UserId = await _userService.GetLoggedOnUserId();
                        resExportDetails.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                        resExport = await _orderRepository.SaveCustOrderExportDetails(resExportDetails);
                    }
                    else
                        resExport = false;
                }
                var CustomerDetail = await _customerRepository.GetShipToCustomersById((long)orderDetails.ShipToNo);
                if (CustomerDetail != null)
                {
                    var resCustDetails = _mapper.Map<TlCustOrderProfile>(CustomerDetail);
                    if (_validate.ReplaceSpecialChar(orderDetails.ShipToCustNm) == _validate.ReplaceSpecialChar(CustomerDetail.CustNm))
                    {
                        resCustDetails.TopsCode = CustomerDetail.TopsCode;

                    }
                    else
                    {
                        var redirectlistName = await _customerRepository.GetReDirectListByShiptoNo((long)orderDetails.ShipToNo);
                        if (redirectlistName.Where(x => _validate.ReplaceSpecialChar(x.RedirectName) == _validate.ReplaceSpecialChar(orderDetails.ShipToCustNm)).Any())
                        {
                            resCustDetails.TopsCode = redirectlistName.Where(x => _validate.ReplaceSpecialChar(x.RedirectName) == _validate.ReplaceSpecialChar(orderDetails.ShipToCustNm)).FirstOrDefault().TopsCode;
                        }
                        else
                            resCustDetails.TopsCode = string.Empty;
                    }
                    resCustDetails.OrderNo = orderDetails.OrderNo.ToString();
                    resCustDetails.CustNo = (int)orderDetails.ShipToNo.Value;
                    resCustDetails.ArNo = orderDetails.ArNo;
                    resCustDetails.UserId = await _userService.GetLoggedOnUserId();
                    resCustDetails.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;

                    if (CustDetails != null)
                    {
                        resCustDetails.InvoicingFormat = CustDetails.InvoiceFormatCd;
                        resCustDetails.CreditMgrNm = CustDetails.CreditMgrNm;
                        resCustDetails.CreditRatingCd = CustDetails.CreditRatingCd;
                    }
                    resExport = await _orderRepository.SaveCustOrderDetails(resCustDetails);
                }
                else
                    resExport = false;
                var CustomerNotes = await _customerRepository.GetMasterAndShipTOCustomerNotes((long)orderDetails.CustNo, (long)orderDetails.ShipToNo);
                // var CustomerNotes = await _orderRepository.GetCustomerNoteXrefDetails((long)orderDetails.CustNo, (long)orderDetails.ShipToNo);
                var RBCNotes = await _customerRepository.GetRBCCustomerNoteDetails();
                RBCNotes = from cn in CustomerNotes
                           join rn in RBCNotes on cn.CustNoteId equals rn.CustNoteId
                           select rn;
                var CustRBCNotes = new List<TlCustOrderCmnt>();
                var extraLineNo = 1;
                if (RBCNotes != null && RBCNotes.Count() > 0)
                {
                    foreach (TlCustomerNotes custNotes in RBCNotes)
                    {
                        var custOrderRBCNotes = new TlCustOrderCmnt();
                        custOrderRBCNotes.OrderNo = orderDetails.OrderNo.ToString();
                        custOrderRBCNotes.LineNo = 99999;
                        custOrderRBCNotes.CmntTypeCd = ":::";
                        custOrderRBCNotes.ExtraLineNo = extraLineNo;
                        custOrderRBCNotes.CmntText = custNotes.Note;
                        custOrderRBCNotes.UserId = await _userService.GetLoggedOnUserId();
                        custOrderRBCNotes.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                        CustRBCNotes.Add(custOrderRBCNotes);
                        extraLineNo++;
                    }
                    await _orderRepository.SaveOrderNotesRBC(CustRBCNotes.ToList());
                }
                orderDetailsAltViewModel.OrderNo = orderDetails.OrderNo;
                if (resExport == true && retValue == true && resLoad == true)
                    return orderDetailsAltViewModel;
                else
                if (retValue == true && resLoad == true)
                    return orderDetailsAltViewModel;
                else
                    return orderDetailsAltViewModel;
            }
            return orderDetailsAltViewModel;
        }
        public async Task<IEnumerable<StatusViewModel>> GetStatusList()
        {
            var validParmList = await _orderRepository.GetValidParmsList();
            //var result = validParmList.Where(o => o.ParmNm == Constants.VALID_PARMS_STATUS).Select(o => o.ParmDesc);
            var result = validParmList.Where(o => o.ParmNm == Constants.VALID_PARMS_STATUS).Select(x => new StatusViewModel() { StatusDesc = x.ParmDesc, StatusCD = int.Parse(x.ParmCd) }); // Check the conversion.
            result = StatusResultFilter(result);
            if (result != null && result.Count() > 0)
            {
                return result;
            }
            return null;
        }
        public async Task<IEnumerable<RoutingViewModel>> GetRoutingList()
        {
            var validParmList = await _orderRepository.GetValidParmsList();
            //var result = validParmList.Where(o => o.ParmNm == Constants.VALID_PARMS_SHIPVIA).Select(o => o.ParmDesc);
            var result = validParmList.Where(o => o.ParmNm == Constants.VALID_PARMS_SHIPVIA).Select(x => new RoutingViewModel() { RoutingDesc = x.ParmDesc, RoutingCD = int.Parse(x.ParmCd) }); // Check the conversion.
            if (result != null && result.Count() > 0)
            {
                return result;
            }
            return null;
        }
        public async Task<IEnumerable<AddOnViewModel>> GetAddOnList()
        {
            var validParmList = await _orderRepository.GetValidParmsList();
            //var result = validParmList.Where(o => o.ParmNm == Constants.VALID_PARMS_ADDON).Select(o => o.ParmDesc);
            var result = validParmList.Where(o => o.ParmNm == Constants.VALID_PARMS_ADDON).Select(x => new AddOnViewModel() { AddOnDesc = x.ParmDesc, AddOnCD = int.Parse(x.ParmCd) }); // Check the conversion.
            if (result != null && result.Count() > 0)
            {
                return result;
            }
            return null;
        }
        public async Task<IEnumerable<BreakOrderSequenceViewModel>> GetBreakOrderSequence()
        {
            var validParmList = await _orderRepository.GetValidParmsList();
            var result = validParmList.Where(o => o.ParmNm == Constants.BREAK_ORDER_SEQUENCE).Select(x => new BreakOrderSequenceViewModel() { SequenceDesc = x.ParmDesc, SequenceCD = int.Parse(x.ParmCd) }); // Check the conversion.
            if (result != null && result.Count() > 0)
            {
                return result;
            }
            return null;
        }
        public async Task<IEnumerable<PartMasterResultSetViewModel>> GetPartsInfoFromPartMaster(string partNo, int locNo)
        {
            if (partNo != null)
            {
                var partMasterResultSet = await _orderRepository.GetActivePartNo(partNo);
                var lstPartUidNo = partMasterResultSet.Select(x => Convert.ToInt32(x.PartUidNo)).ToList();
                var lstInventory = await _orderRepository.GetAllPartInventory(lstPartUidNo);
                var lstHeavyParts = await _orderRepository.GetOemPartsbyPartUid(lstPartUidNo);
                if (partMasterResultSet != null && partMasterResultSet.Count() > 0)
                {
                    var partMasterResults = partMasterResultSet
                        .Select(x => new PartMasterResultSetViewModel()
                        {
                            ArgPartNo = x.ArgPartNo,
                            PartDesc = x.PartDesc,
                            OnhandQty = lstInventory.Where(y => y.PartUidNo == x.PartUidNo && y.LocNo == locNo).FirstOrDefault()?.OnHandQty,
                            AvailableQty = lstInventory.Where(y => y.PartUidNo == x.PartUidNo && y.LocNo == locNo).FirstOrDefault()?.OnHandQty - lstInventory.Where(y => y.PartUidNo == x.PartUidNo && y.LocNo == locNo).FirstOrDefault()?.AssignedQty,
                            OemParts = lstHeavyParts.Where(y => y.PartUidNo == x.PartUidNo).Select(a => a.OemPartNo).ToList()

                        }).OrderBy(x => x.ArgPartNo);
                    return partMasterResults;
                }
            }
            return null;
        }
        public async Task<List<string>> GetOrderInfo(string orderNo, string orderType)
        {
            List<string> orderInfo = new List<string>();
            if (orderType.ToUpper() == "CLOSED")
            {
                OrderInfoViewModel objCustomerOrderViewModel = new OrderInfoViewModel();
                var closedOrderDetails = await _orderRepository.GetClosedOrderInfo(orderNo);
                var orderProfile = await _orderRepository.GetCustOrderProfileHistById(orderNo);
                foreach (var closedOrderDetail in closedOrderDetails)
                {
                    if (closedOrderDetail.ShipToNo != null)
                    {
                        var shipToCustDetail = await _customerRepository.GetShipToCustomersById((long)closedOrderDetail.ShipToNo);
                        var custOrderCmntHistDetails = await _orderRepository.GetOrderLinesInfoFromCmntHist(orderNo);
                        if (closedOrderDetail.OrderSourceCd == Constants.ORDER_SOURCE_CD)
                        {
                            orderInfo.Add(Constants.ORDER_SOURCE_CD);
                        }

                        if (closedOrderDetail.ShipToCustNm != shipToCustDetail.CustNm)
                        {
                            orderInfo.Add(Constants.REDIRECT_ORDER);
                        }
                        if (string.IsNullOrEmpty(shipToCustDetail.TopsCode) && string.IsNullOrEmpty(orderProfile?.TopsCode))
                        {
                            orderInfo.Add(Constants.MISSING_TOPS_CODE);
                        }
                        if (custOrderCmntHistDetails != null && custOrderCmntHistDetails.Count() != 0)
                        {
                            var custOrderCmntDetail = custOrderCmntHistDetails.Where(a => a.CmntTypeCd != null && a.CmntTypeCd.Contains(':') || a.CmntTypeCd.Contains("::") || a.CmntTypeCd.Contains(":::") || a.CmntTypeCd.Contains("/")
                            || a.CmntTypeCd.Contains("//") || a.CmntTypeCd.Contains("///"));
                            if (custOrderCmntDetail != null)
                            {
                                orderInfo.Add(Constants.COMMENT_ORDER);
                            }
                        }
                    }
                    else
                        return orderInfo;
                }
            }
            else if (orderType.ToUpper() == "OPEN")
            {
                OrderInfoViewModel objCustomerOrderViewModel = new OrderInfoViewModel();
                var orderDetail = await _orderRepository.GetOrderByOrderNo(orderNo);
                var orderProfile = await _orderRepository.GetCustOrderProfileById(orderNo);
                if (orderDetail.ShipToNo != null)
                {
                    var shipToCustDetail = await _customerRepository.GetShipToCustomersById((long)orderDetail.ShipToNo);
                    var custOrderCmntDetails = await _orderRepository.GetOrderLinesInfoFromCmnt(orderNo);
                    if (orderDetail.OrderSourceCd == Constants.ORDER_SOURCE_CD)
                    {
                        orderInfo.Add(Constants.ORDER_SOURCE_CD);
                    }
                    if (orderDetail.ShipToCustNm != shipToCustDetail.CustNm)
                    {
                        orderInfo.Add(Constants.REDIRECT_ORDER);
                    }
                    if (string.IsNullOrEmpty(shipToCustDetail.TopsCode) && string.IsNullOrEmpty(orderProfile?.TopsCode))
                    {
                        orderInfo.Add(Constants.MISSING_TOPS_CODE);
                    }
                    if (custOrderCmntDetails != null && custOrderCmntDetails.Count() != 0)
                    {
                        var custOrderCmntDetail = custOrderCmntDetails.Where(a => a.CmntTypeCd != null && a.CmntTypeCd.Contains(':') || a.CmntTypeCd.Contains("::") || a.CmntTypeCd.Contains(":::") || a.CmntTypeCd.Contains("/")
                        || a.CmntTypeCd.Contains("//") || a.CmntTypeCd.Contains("///"));
                        if (custOrderCmntDetail != null)
                        {
                            orderInfo.Add(Constants.COMMENT_ORDER);
                        }
                    }
                }
                else
                    return orderInfo;
            }
            if (orderInfo != null)
                return orderInfo;
            else
                return null;
        }
        public async Task<(bool insertOrderLine, bool duplicateOrderLine, string connditionCheck, bool conditionCheckValue, string errorMsg)> SaveOrderLine(CreateOrderLineViewModel orderLine)
        {
            bool retInsertValue = false;
            bool interchgSuccess = false;
            bool addCanPartComments = false;
            string CanArgPartNo = string.Empty;
            int CanPartUidNo = 0;
            Validate objValidate = new Validate(_customerRepository, _orderRepository);
            //Remove duplicate order line validation as per CR
            //var chkDuplicate = await _orderRepository.checkForDuplicateOrderLine(orderLine.OrderNo, orderLine.PartNo);
            var orderHeader = await _orderRepository.GetOrderByOrderNo(orderLine.OrderNo);
            var partMasterResultSet = await _orderRepository.GetMasterPartById(orderLine?.PartNo);
            //Interchanges
            var custShiptoDtls = await _customerRepository.GetShipToCustomersById((long)orderHeader.ShipToNo);

            if (orderHeader.AimbocsProcessing == "N" || orderHeader.AimbocsProcessing == null)
            {
                if (partMasterResultSet.Any())
                {
                    string mailResult = null;
                    orderLine.PartNo = partMasterResultSet.FirstOrDefault().ArgPartNo;

                    //CHECK FOR US/CAN VERSIONS
                    if ((partMasterResultSet.FirstOrDefault().PartGroupCd == "S") && (custShiptoDtls.salesRespCd == 2 || custShiptoDtls.salesRespCd == 3 || custShiptoDtls.salesRespCd == 8))
                    {
                        var usCanPartDtls = _orderRepository.GetUsCanPartsXref((int)partMasterResultSet.FirstOrDefault().PartUidNo).Result;
                        if (usCanPartDtls.Any())
                        {
                            orderLine.PartNo = usCanPartDtls.FirstOrDefault().UsArgPartNo;
                            partMasterResultSet = await _orderRepository.GetMasterPartById(orderLine?.PartNo);
                            CanArgPartNo = usCanPartDtls.FirstOrDefault().CanArgPartNo;
                            CanPartUidNo = usCanPartDtls.FirstOrDefault().CanPartUidNo;
                            addCanPartComments = true;
                        }
                    }

                    //Deactivated Part              

                    //if (!partMasterResultSet.Where(x => x.PartStatusCd != "D").Any())
                    //{
                    //    return (retInsertValue, false, Constants.VALIDATEDELETEDPART, true, string.Empty);
                    //}
                    //CHECK IF THE PART IS ON HOLD
                    if (partMasterResultSet.FirstOrDefault().OnHoldInd == "Y")
                    {
                        return (retInsertValue, false, string.Empty, false, "Part is on hold and cannot be added");
                    }


                    bool interchgInd = false;
                    var interchgInfo = await _orderRepository.GetInterchgbyPartNo(orderLine.PartNo);

                    if (interchgInfo != null && interchgInfo.Any() && custShiptoDtls.InterchgInd == "N")
                        return (retInsertValue, false, Constants.VALIDATECUSTOMERINTERCHANGE, false, string.Empty);
                    else if (custShiptoDtls.InterchgInd == "Y")
                    {
                        interchgInd = interchgInfo.Count() <= 0 ? false : true;
                        if (interchgInfo.Count() > 0)
                        {
                            orderLine.OrigInterchgPartNo = orderLine.PartNo;

                            orderLine.PartNo = interchgInfo.FirstOrDefault().ReplacementPartNo;

                            //Check Deactivated Part for Interchange
                            partMasterResultSet = await _orderRepository.GetMasterPartById(orderLine.PartNo);
                            if (!partMasterResultSet.Where(x => x.PartStatusCd != "D").Any())
                                return (retInsertValue, false, Constants.VALIDATE_INTERCHANGE_DELETED_PART, true, string.Empty);

                            //INTERCHNAGED PART IS IN ACTIVE STATUS
                            orderLine.PartDesc = partMasterResultSet.FirstOrDefault().PartDesc;
                            interchgSuccess = true;

                        }
                    }

                    //Restricted Category
                    var partDetails = await _orderRepository.GetMasterPartById(orderLine.PartNo);
                    var chkRestrictedPart = await objValidate.RestrictedPart((long)orderHeader.CustNo, partDetails.FirstOrDefault().PartUidNo);
                    if (chkRestrictedPart != null && chkRestrictedPart != String.Empty)
                        return (retInsertValue, false, Constants.VALIDATERESTRICTEDCATEGORY, true, string.Empty);

                    //Aversions
                    var chkAversions = await objValidate.ValidateAversion(orderLine.PartNo, (long)orderHeader.CustNo, (long)orderHeader.ShipToNo);
                    if (!chkAversions)
                        return (retInsertValue, false, Constants.VALIDATECUSTOMERAVERSION, true, string.Empty);


                    //Remove duplicate order line validation as per CR
                    //if (orderLine != null && (chkDuplicate == null || chkDuplicate.Count() == 0) && chkAversions)
                    if (orderLine != null && chkAversions)
                    {
                        var orderDetail = await _orderRepository.GetOrderByOrderNo(orderLine.OrderNo);
                        orderLine.LineNo = (short)await GenerateNewLineOrderNumber(orderLine.OrderNo);
                        orderLine.ArgPartNo = orderLine.PartNo;
                        if (interchgSuccess)
                            orderLine.OrigPartNo = orderLine.OrigInterchgPartNo;
                        else
                            orderLine.OrigPartNo = orderLine.PartNo;
                        bool invtInsert = false;
                        // LOCATION CHANGES - ADDING ORDER LINE
                        var invtData = await _orderRepository.GetPartInventoryByPartUidNo(partDetails.FirstOrDefault().PartUidNo, orderDetail.LocNo);
                        if (invtData == null || !invtData.Any())
                        {
                            invtInsert = await InsertTlInvtRow((int)partDetails.FirstOrDefault().PartUidNo, orderDetail.LocNo);
                            if (!invtInsert)
                                return (false, false, string.Empty, false, Constants.INVT_INSERT_FAILED);
                            else
                                invtData = await _orderRepository.GetPartInventoryByPartUidNo(partDetails.FirstOrDefault().PartUidNo, orderDetail.LocNo);
                        }

                        var orderQty = invtData.FirstOrDefault().OnHandQty - invtData.FirstOrDefault().AssignedQty;

                        if (orderQty <= 0 && addCanPartComments)
                            return (false, false, string.Empty, false, Constants.MESSAGE_NO_STOCK_AVAILABLE + " for the US part " + orderLine.PartNo);
                        else if (orderQty <= 0)
                            return (false, false, string.Empty, false, Constants.MESSAGE_NO_STOCK_AVAILABLE);

                        if (orderQty > 0)
                        {
                            if (orderQty >= orderLine.OrigOrderQty)
                            {
                                orderLine.OrderQty = (short?)orderLine.OrigOrderQty;
                                invtData.FirstOrDefault().PrevAssignedQty = invtData.FirstOrDefault().AssignedQty;
                                invtData.FirstOrDefault().AssignedQty = (int)(invtData.FirstOrDefault().AssignedQty + orderLine.OrigOrderQty);
                            }
                            if (orderQty < orderLine.OrigOrderQty)
                            {
                                orderLine.OrderQty = (short?)orderQty;
                                invtData.FirstOrDefault().PrevAssignedQty = invtData.FirstOrDefault().AssignedQty;
                                invtData.FirstOrDefault().AssignedQty = (int)(invtData.FirstOrDefault().AssignedQty + orderLine.OrderQty);
                            }
                        }
                        else
                            orderLine.OrderQty = 0;
                        invtData.FirstOrDefault().UpdateUserId = await _userService.GetLoggedOnUserId();
                        invtData.FirstOrDefault().UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                        var result = _mapper.Map<TlCustOrderPart>(orderLine);
                        result.ReleaseQty = orderLine.OrderQty;

                        if (partMasterResultSet != null)
                        {
                            result.PartUidNo = partMasterResultSet.FirstOrDefault().PartUidNo;
                            result.PartDesc = partMasterResultSet.FirstOrDefault().PartDesc;
                        }
                        result.ItemCustDestCd = orderDetail.CustDestCd;
                        result.ItemDestCd = orderDetail.DestCd;
                        result.ItemProgramId = orderDetail.ProgramId;
                        result.ShipQty = 0;
                        result.TotShipQty = 0;
                        result.UserId = await _userService.GetLoggedOnUserId();
                        result.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                        //Default value
                        result.ExtraLineNo = 0;
                        result.CreditQty = 0;
                        result.LineCreditInd = "0";
                        result.RejObsUnitAmt = 0;

                        result.LineOfBusinessCd = "ARG";
                        result.AddOnPartInd = Constants.ACTIVE_IND_N;
                        result.CommentInd = Constants.ACTIVE_IND_N;
                        result.RejObsPct = 0;
                        var masterCust = _customerRepository.GetCustomerById((long)orderHeader.CustNo).Result;
                        if (masterCust != null)
                        {
                            result.RejObsCd = masterCust.RejObsInd;
                            result.PriceNo = masterCust.PriceNo;
                            if (result.PriceNo != null)
                            {
                                var priceInfo = await _orderRepository.GetSPAPrice((int)result.PriceNo, (int)result.PartUidNo);
                                priceInfo = priceInfo.OrderByDescending(x => x.EffDt);
                                if (priceInfo.Any())
                                {
                                    result.PriceCd = priceInfo.FirstOrDefault().PriceTypeCd;
                                    result.SpaPriceEffDt = priceInfo.FirstOrDefault().EffDt;
                                    result.SpaRejObsInd = priceInfo.FirstOrDefault().RegObsInd;
                                    result.VolBreakQty = (short)priceInfo.FirstOrDefault().VolBreakQty;
                                }
                            }
                        }
                        //UPDATE THE CAN VERSIONS OF THE PART IF THE PART IS SUNDRY AND CUSTOMER IS CANADIAN 
                        if (addCanPartComments)
                        {
                            result.CanArgPartNo = CanArgPartNo;
                            result.CanPartUidNo = CanPartUidNo;
                        }


                        if (orderDetail.OrderStatusCd == Constants.ORDERSTATUSTRANSMITTED || orderDetail.OrderStatusCd == Constants.ORDERSTATUSADDON)
                            result.AddOnPartInd = Constants.ACTIVE_IND_Y;
                        if (interchgSuccess)
                            result.PartFailedDueto = _configuration.GetSection("PartValidation:InterchangeSucess").Value;
                        //SAVE ORDEr LINE
                        result.CustPartNo = orderLine.CustPartNo;
                        retInsertValue = await _orderRepository.SaveOrderLine(result);

                        // UPDATE COMMENTS TABLE FOR INTERCHG PARTS
                        if (interchgSuccess)
                        {
                            CustOrderCmntViewModel interchgcmnt = new CustOrderCmntViewModel();
                            var cmntResult = _mapper.Map<TlCustOrderCmnt>(interchgcmnt);
                            cmntResult.OrderNo = result.OrderNo;
                            cmntResult.LineNo = result.LineNo;
                            cmntResult.ExtraLineNo = (int)await GenerateNewCustOrderCmntNumber(result.OrderNo, result.LineNo);
                            cmntResult.CmntTypeCd = "::";
                            cmntResult.CmntText = result.OrigPartNo + "     " + result.OrigOrderQty + "  " + Constants.InterChange;
                            cmntResult.UserId = await _userService.GetLoggedOnUserId();
                            cmntResult.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                            retInsertValue = await _orderRepository.SaveCustOrderCmnt(cmntResult);
                        }
                        if (addCanPartComments)
                        {
                            int extLineNo = (int)await GenerateNewCustOrderCmntNumber(result.OrderNo, result.LineNo);
                            await CreateComments(result.OrderNo, "WILL INVOICE AS " + result.CanArgPartNo, result.LineNo, extLineNo);
                        }

                        await _orderRepository.UpdatePartInventoryQuantity(invtData.ToList());

                        //var orderStatus = await _orderRepository.
                        //if (retInsertValue)
                        //   mailResult = await SendStockOutReport(orderLine.OrderNo, custEmail);

                        if (orderDetail.OrderStatusCd == Constants.ORDERSTATUSTRANSMITTED)
                        {
                            orderDetail.OrderStatusCd = Constants.ORDERSTATUSADDON;
                            await _orderRepository.UpdateOrder(orderDetail);
                        }
                    }
                    //Remove duplicate order line validation as per CR
                    //else if (chkDuplicate != null || chkDuplicate.Count() > 0)
                    //{
                    //    return (retInsertValue, true, string.Empty, false);
                    //}
                    if (custShiptoDtls.InterchgInd == "Y" && interchgInd)
                    {
                        return (retInsertValue, false, Constants.VALIDATECUSTOMERINTERCHANGE, true, string.Empty);
                    }
                    return (retInsertValue, false, string.Empty, false, string.Empty);
                }
                else
                {
                    return (retInsertValue, false, Constants.INVALID_PART_NUMBER, true, string.Empty);
                }
            }
            else
            {
                return (retInsertValue, false, Constants.MESSAGE_AIMBOCS_RUNNING, true, string.Empty);
            }
        }
        public async Task<long> GenerateNewLineOrderNumber(string OrderNo)
        {
            var maxOrderLineNo = await _orderRepository.GetMaxOrderLineNo(OrderNo);
            var maxPartCancelNo = await _orderRepository.GetMaxLineNoInPartCancel(OrderNo);
            return Convert.ToInt32(maxPartCancelNo > maxOrderLineNo ? maxPartCancelNo + 1 : maxOrderLineNo + 1);
        }
        public bool ValidateUpdateOrderStatus(string existingOrderStatus, string updatedOrderStatus)
        {
            bool validStatus = false;
            switch (existingOrderStatus)
            {
                case Constants.ORDERSTATUSNEW:
                    validStatus = updatedOrderStatus == Constants.ORDERSTATUSRELEASED || updatedOrderStatus == Constants.ORDERSTATUSHOLD || updatedOrderStatus == Constants.ORDERSTATUSSHIPPED ? true : false;
                    break;
                case Constants.ORDERSTATUSHOLD:
                    validStatus = updatedOrderStatus == Constants.ORDERSTATUSRELEASED || updatedOrderStatus == Constants.ORDERSTATUSSHIPPED ? true : false;
                    break;
                case Constants.ORDERSTATUSOPTIMIZED:
                    validStatus = updatedOrderStatus == Constants.ORDERSTATUSSCHEDULED || updatedOrderStatus == Constants.ORDERSTATUSHOLD || updatedOrderStatus == Constants.ORDERSTATUSRELEASED ? true : false;
                    break;
                case Constants.ORDERSTATUSADDON:
                    validStatus = updatedOrderStatus == Constants.ORDERSTATUSTRANSMITTED ? true : false;
                    break;
                case Constants.ORDERSTATUSRELEASED:
                    validStatus = updatedOrderStatus == Constants.ORDERSTATUSHOLD || updatedOrderStatus == Constants.ORDERSTATUSOPTIMIZED || updatedOrderStatus == Constants.ORDERSTATUSSHIPPED ? true : false;
                    break;
                case Constants.ORDERSTATUSSCHEDULED:
                    validStatus = updatedOrderStatus == Constants.ORDERSTATUSHOLD || updatedOrderStatus == Constants.ORDERSTATUSTRANSMITTED ? true : false;
                    break;
                case Constants.ORDERSTATUSTRANSMITTED:
                    validStatus = updatedOrderStatus == Constants.ORDERSTATUSADDON || updatedOrderStatus == Constants.ORDERSTATUSHOLD ? true : false;
                    break;
            }
            if (((existingOrderStatus != Constants.ORDERSTATUSSHIPPED || existingOrderStatus != Constants.ORDERSTATUSINVOICED) && updatedOrderStatus == Constants.ORDERSTATUSNEW)
                || existingOrderStatus == updatedOrderStatus)
                validStatus = true;

            return validStatus;
        }
        public async Task<(bool ret, bool statusUpdateEror, bool aimBocsRunning, string errorMsg)> UpdateOrderDetail(OrderDetailViewModel orderDetails)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            if (orderDetails != null)
            {
                //var result = await _orderRepository.GetOrderDetailsAsNoTrack(orderDetails.OrderNo);
                var result = await _orderRepository.GetOrderByOrderNo(orderDetails.OrderNo);
                //if (result != null && result.Result.Count() > 0)
                if (result != null && (result.AimbocsProcessing == "N" || result.AimbocsProcessing == null))
                {
                    //var orderEditData = result.Result.FirstOrDefault();
                    var orderEditData = result;
                    var validStatus = ValidateUpdateOrderStatus(orderEditData.OrderStatusCd.ToUpper(), orderDetails.OrderStatusCd.ToUpper());
                    //Order Information and Alt Header
                    if (validStatus)
                    {
                        orderEditData.ShipToCustNm = orderDetails.shipToCustNm;
                        orderEditData.OrderStatusCd = orderDetails.OrderStatusCd;
                        orderEditData.OrderNo = orderDetails.OrderNo;
                        orderEditData.ShipToAddr1 = orderDetails.ShipToAddr1;
                        orderEditData.ShipToAddr2 = orderDetails.ShipToAddr2;
                        orderEditData.ShipToCityNm = orderDetails.ShipToCityNm;
                        orderEditData.ShipToStateCd = orderDetails.ShipToStateCd;
                        orderEditData.ShipToCountryCd = orderDetails.ShipToCountryCd;
                        orderEditData.ShipToZipCd = orderDetails.ShipToZipCd;
                        orderEditData.RoutingDesc = orderDetails.RoutingDesc;
                        orderEditData.AllowBackOrders = orderDetails.AllowBackOrders;
                        orderEditData.CustPoNo = orderDetails.CustPoNo;
                        orderEditData.RequestedDt = orderDetails.RequestedDt;
                        orderEditData.PriceTypeCd = orderDetails.PriceTypeCd;
                        orderEditData.TermsDiscPct = orderDetails.TermsDiscPct;
                        orderEditData.AddOn1Cd = orderDetails.AddOn1Cd;
                        orderEditData.AddOn2Cd = orderDetails.AddOn2Cd;
                        orderEditData.AddOn3Cd = orderDetails.AddOn3Cd;
                        orderEditData.Discount = orderDetails.Discount;
                        //orderEditData.OrderTypeCd = orderDetails.OrderTypeCd;
                        orderEditData.OrderSourceCd = orderDetails.OrderSourceCode;
                        orderEditData.ProgramId = orderDetails.ProgramID;
                        orderEditData.DestCd = orderDetails.DestCd;
                        orderEditData.CustDestCd = orderDetails.CustDestCd;
                        orderEditData.ProgramOrderId = orderDetails.ProgramOrderId;
                        orderEditData.LeadTimeDays = orderDetails.LeadTimeDays;
                        orderEditData.ArNo = orderDetails.ArNo;
                        orderEditData.CreditMemoCd = orderDetails.CreditMemoCd;
                        orderEditData.PhoneNo = orderDetails.PhoneNo;
                        orderEditData.TaxCd = orderDetails.TaxCode;
                        orderEditData.FullSteelRackInd = orderDetails.FullSteelRackInd;
                        orderEditData.UpdateUserId = await _userService.GetLoggedOnUserId();
                        orderEditData.UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                        orderEditData.ShipDt = orderDetails.ShipDt;
                        var res = await _orderRepository.UpdateOrder(orderEditData);
                        orderDetails.ShipToNo = result.ShipToNo;
                        var CustomerDetail = await _customerRepository.GetShipToCustomersById((long)orderDetails.ShipToNo);
                        if (_validate.ReplaceSpecialChar(orderDetails.shipToCustNm) == _validate.ReplaceSpecialChar(CustomerDetail.CustNm))
                        {
                            orderDetails.TopsCode = CustomerDetail.TopsCode;

                        }
                        else
                        {
                            var redirectlistName = await _customerRepository.GetReDirectListByShiptoNo((long)orderDetails.ShipToNo);
                            if (redirectlistName.Where(x => _validate.ReplaceSpecialChar(x.RedirectName) == _validate.ReplaceSpecialChar(orderDetails.shipToCustNm)).Any())
                            {
                                orderDetails.TopsCode = redirectlistName.Where(x => _validate.ReplaceSpecialChar(x.RedirectName) == _validate.ReplaceSpecialChar(orderDetails.shipToCustNm)).FirstOrDefault().TopsCode;
                            }
                            else
                                return (false, false, false, Constants.MESSAGE_FOR_EMPTY_TOPSCODE);
                        }
                        var resCustProfile = UpdateCustomerProfile(orderDetails).Result;
                        //if (res)
                        //{
                        //    await SendOrderDetailsToAimbocs(orderDetails.OrderNo);
                        //    //Send orders for Pricing
                        //    await SendOrdersforPricing(orderDetails.OrderNo);
                        //}
                        if (orderEditData.OrderTypeCd == Constants.ORDER_TYPECD_EXP)
                        {
                            var resExportProfile = UpdateExportProfile(orderDetails).Result;
                            //return (await _orderRepository.UpdateOrder(orderEditData), false);
                            if (resExportProfile == true && res == true)
                            {
                                if (orderEditData.OrderStatusCd == Constants.ORDERSTATUSSHIPPED)
                                    await UpdateBillingOnlyOrders(orderEditData.OrderNo, (DateTime)orderDetails.ShipDt, orderEditData.UpdateUserId);

                                return (true, false, false, string.Empty);
                            }
                        }
                        if (orderDetails.ShipDt == null)
                            orderDetails.ShipDt = orderEditData.UpdateDate;

                        if (res == true && resCustProfile == true)
                        {
                            if (orderEditData.OrderStatusCd == Constants.ORDERSTATUSSHIPPED)
                                await UpdateBillingOnlyOrders(orderEditData.OrderNo, (DateTime)orderDetails.ShipDt, orderEditData.UpdateUserId);

                            return (true, false, false, string.Empty);
                        }
                    }
                    else
                    {
                        return (true, true, false, string.Empty);
                    }
                }
                else
                {
                    if (result.AimbocsProcessing == "Y")
                        return (false, false, true, string.Empty);

                }
            }
            return (true, false, false, string.Empty);
        }
        public async Task<(bool ret, bool noInvtOrderQty, bool aimbocsRunning, string errorMsg)> UpdateOrderLine(OrderLineViewModel orderLines)
        {
            var orderDetail = await _orderRepository.GetOrderByOrderNo(orderLines.OrderNo);
            if (orderDetail.AimbocsProcessing == "N" || orderDetail.AimbocsProcessing == null)
            {
                _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
                var updateOrderLineResult = false;
                if (orderLines != null)
                {
                    var result = await _orderRepository.GetCustOrderPartInfo(orderLines.OrderNo);
                    var orderLineEditData = result.Where(x => x.PartNo == orderLines.PartNo && x.LineNo == orderLines.LineNo).FirstOrDefault();

                    var partDetails = await _orderRepository.GetMasterPartById(orderLines.PartNo);
                    var invtData = await _orderRepository.GetPartInventoryByPartUidNo(partDetails.FirstOrDefault().PartUidNo, orderDetail.LocNo);

                    if (invtData.Any())
                    {
                        if (invtData.FirstOrDefault().AssignedQty == null)
                            invtData.FirstOrDefault().AssignedQty = 0;


                        //if (orderLineEditData.OrderQty < orderLines.OrderQty)
                        //{
                        //    if ((orderLines.OrderQty - orderLineEditData.OrderQty) > (invtData.FirstOrDefault().OnHandQty - invtData.FirstOrDefault().AssignedQty))
                        //    {
                        //        return (false, true, false, string.Empty);
                        //    }
                        //}

                        if (orderLineEditData.OrderQty > orderLines.OrderQty)
                        {
                            invtData.FirstOrDefault().PrevAssignedQty = invtData.FirstOrDefault().AssignedQty;
                            invtData.FirstOrDefault().AssignedQty = (int)(invtData.FirstOrDefault().AssignedQty - (orderLineEditData.OrderQty - orderLines.OrderQty));
                        }
                        else if (orderLineEditData.OrderQty < orderLines.OrderQty)
                        {
                            var availableQtyInInvt = invtData.FirstOrDefault().OnHandQty - (invtData.FirstOrDefault().AssignedQty - orderLineEditData.OrderQty);
                            if (availableQtyInInvt <= 0)
                                return (false, false, false, Constants.MESSAGE_NO_STOCK_AVAILABLE);

                            invtData.FirstOrDefault().PrevAssignedQty = invtData.FirstOrDefault().AssignedQty;
                            invtData.FirstOrDefault().AssignedQty = (int)(invtData.FirstOrDefault().AssignedQty + (orderLines.OrderQty - orderLineEditData.OrderQty));
                        }
                    }

                    if (orderLines.OrderQty <= orderLines.OrigOrderQty)
                        orderLineEditData.OrigOrderQty = orderLines.OrigOrderQty;

                    //Order Line
                    orderLineEditData.OrderQty = orderLines.OrderQty;
                    orderLineEditData.UomCd = orderLines.UomCd;
                    orderLineEditData.ItemProgramOrderId = orderLines.ItemProgramOrderId;
                    orderLineEditData.ItemPoNo = orderLines.ItemPoNo;
                    orderLineEditData.ReleaseQty = orderLines.OrderQty;
                    orderLineEditData.UpdateUserId = await _userService.GetLoggedOnUserId();
                    orderLineEditData.UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                    orderLineEditData.CustPartNo = orderLines.OEMPartNo;
                    updateOrderLineResult = await _orderRepository.UpdateOrderLine(orderLineEditData);

                    if (invtData.Any())
                    {
                        invtData.FirstOrDefault().UpdateUserId = await _userService.GetLoggedOnUserId();
                        invtData.FirstOrDefault().UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;

                        await _orderRepository.UpdatePartInventoryQuantity(invtData.ToList());
                    }
                }
                return (updateOrderLineResult, false, false, string.Empty);
            }
            else
            {
                return (false, false, true, string.Empty);
            }
        }

        public async Task<(bool ret, bool aimbocsRunning)> DeleteOrderLine(OrderLineViewModel orderLines, int locNo)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            var orderDetails = await _orderRepository.GetOrderByOrderNo(orderLines.OrderNo);
            if (orderDetails.AimbocsProcessing == "N" || orderDetails.AimbocsProcessing == null)
            {
                if (orderLines != null)
                {
                    var result = await _orderRepository.GetCustOrderPartInfo(orderLines.OrderNo);
                    var orderLineDeleteData = result.Where(x => x.PartNo == orderLines.PartNo && x.LineNo == orderLines.LineNo).FirstOrDefault();
                    var orderLineCancelDet = _mapper.Map<TlCustOrderPartCancel>(orderLineDeleteData);
                    orderLineCancelDet.CancelUserIdNo = await _userService.GetLoggedOnUserId();
                    var retInsertValue = await _orderRepository.SaveOrderLineInCancel(orderLineCancelDet);
                    //Update inventory Part Quantity
                    if (orderLineDeleteData.PartUidNo != null && orderLines.OrderQty > 0)
                    {
                        var inventory = _orderRepository.GetPartInventoryByPartUidNo((int)orderLineDeleteData.PartUidNo, locNo).Result;
                        if (inventory.Any() && inventory.FirstOrDefault().AssignedQty > 0)
                        {
                            inventory.FirstOrDefault().PrevAssignedQty = inventory.FirstOrDefault().AssignedQty;
                            inventory.FirstOrDefault().AssignedQty = (int)(inventory.FirstOrDefault().AssignedQty - orderLines.OrderQty);
                            inventory.FirstOrDefault().UpdateUserId = await _userService.GetLoggedOnUserId();
                            inventory.FirstOrDefault().UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                            await _orderRepository.UpdatePartInventoryQuantity(inventory.ToList());
                        }
                    }
                    var results = await _orderRepository.DeleteOrderLine(orderLineDeleteData);
                    var orderCmnt = await _orderRepository.GetOrderLinesInfoFromCmnt(orderLines.OrderNo);
                    var partCmnt = orderCmnt.Where(x => x.LineNo == orderLines.LineNo).ToList();
                    if (partCmnt.Any())
                    {
                        //var cmntCancel = _mapper.Map<List<TlCustOrderCmntCancel>>(partCmnt);
                        //await _orderRepository.SaveOrderCmntDetailsInCancel(cmntCancel);
                        await _orderRepository.DeleteCmntOrders(partCmnt);
                    }
                    var parts = await _orderRepository.GetCustOrderPartInfo(orderLines.OrderNo);
                    if (!parts.Any())
                    {
                        if (orderDetails.CreditMemoReasonCd != null)
                        {
                            orderDetails.OrigOrderNo = 0;
                            await _orderRepository.UpdateOrder(orderDetails);
                        }
                    }
                    return (results, false);
                }
                return (true, false);
            }
            else
                return (false, true);
        }
        public async Task<IEnumerable<PriceTypeViewModel>> GetPriceType()
        {
            var PriceTypeList = await _orderRepository.GetPriceType();
            return _mapper.Map<IList<PriceTypeViewModel>>(PriceTypeList.OrderBy(x => x.PriceTypeCd)).ToList();
        }


        public async Task<bool> UpdateExportProfile(OrderDetailViewModel orderExportProfile)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            bool resExport = false;
            bool result_CustExportProfile = false;
            if (orderExportProfile != null)
            {
                //// Export Profile
                var exportDetails = _orderRepository.GetCustOrderExport(orderExportProfile.OrderNo);
                var exportResult = exportDetails.Result.FirstOrDefault();
                if (exportResult != null)
                {
                    exportResult.ContainerType = orderExportProfile.ContainerType == null ? string.Empty : orderExportProfile.ContainerType;
                    exportResult.FreightPayment = orderExportProfile.FreightPayment == null ? string.Empty : orderExportProfile.FreightPayment;
                    exportResult.IntIncoterm = orderExportProfile.IntIncoterm == null ? string.Empty : orderExportProfile.IntIncoterm;
                    exportResult.IntIncotermDesc = orderExportProfile.IntIncotermDescription == null ? string.Empty : orderExportProfile.IntIncotermDescription;
                    exportResult.FinalIncoterm = orderExportProfile.FinalIncoterm == null ? string.Empty : orderExportProfile.FinalIncoterm;
                    exportResult.FinalIncotermDesc = orderExportProfile.FinalIncotermDescription == null ? string.Empty : orderExportProfile.FinalIncotermDescription;
                    exportResult.SoldToLine1 = orderExportProfile.SoldToAddress1 == null ? string.Empty : orderExportProfile.SoldToAddress1;
                    exportResult.SoldToLine2 = orderExportProfile.SoldToAddress2 == null ? string.Empty : orderExportProfile.SoldToAddress2;
                    exportResult.SoldToLine3 = orderExportProfile.SoldToCity == null ? string.Empty : orderExportProfile.SoldToCity;
                    exportResult.SoldToLine4 = orderExportProfile.SoldToState == null ? string.Empty : orderExportProfile.SoldToState;
                    exportResult.SoldToLine5 = orderExportProfile.SoldToTelephoneNumber == null ? string.Empty : orderExportProfile.SoldToTelephoneNumber;
                    exportResult.SoldToLine6 = orderExportProfile.SoldToFaxNumber == null ? string.Empty : orderExportProfile.SoldToFaxNumber;
                    exportResult.SoldToLine7 = orderExportProfile.SoldToEmail == null ? string.Empty : orderExportProfile.SoldToEmail;
                    exportResult.SoldToAddress1 = orderExportProfile.SoldToCountry == null ? string.Empty : orderExportProfile.SoldToCountry;
                    exportResult.SoldToAddress2 = orderExportProfile.SoldToZip == null ? string.Empty : orderExportProfile.SoldToZip;
                    exportResult.ConsigneeLine1 = orderExportProfile.ConsigneeAddress1 == null ? string.Empty : orderExportProfile.ConsigneeAddress1;
                    exportResult.ConsigneeLine2 = orderExportProfile.ConsigneeAddress2 == null ? string.Empty : orderExportProfile.ConsigneeAddress2;
                    exportResult.ConsigneeLine3 = orderExportProfile.ConsigneeCity == null ? string.Empty : orderExportProfile.ConsigneeCity;
                    exportResult.ConsigneeLine4 = orderExportProfile.ConsigneeState == null ? string.Empty : orderExportProfile.ConsigneeState;
                    exportResult.ConsigneeLine5 = orderExportProfile.ConsigneeTelephoneNumber == null ? string.Empty : orderExportProfile.ConsigneeTelephoneNumber;
                    exportResult.ConsigneeLine6 = orderExportProfile.ConsigneeFaxNumber == null ? string.Empty : orderExportProfile.ConsigneeFaxNumber;
                    exportResult.ConsigneeLine7 = orderExportProfile.ConsigneeEmail == null ? string.Empty : orderExportProfile.ConsigneeEmail;
                    exportResult.ConsigneeAddress1 = orderExportProfile.ConsigneeCountry == null ? string.Empty : orderExportProfile.ConsigneeCountry;
                    exportResult.ConsigneeAddress2 = orderExportProfile.ConsigneeZip == null ? string.Empty : orderExportProfile.ConsigneeZip;
                    exportResult.NotifyFirstLine1 = orderExportProfile.NotifyFirstAddress1 == null ? string.Empty : orderExportProfile.NotifyFirstAddress1;
                    exportResult.NotifyFirstLine2 = orderExportProfile.NotifyFirstAddress2 == null ? string.Empty : orderExportProfile.NotifyFirstAddress2;
                    exportResult.NotifyFirstLine3 = orderExportProfile.NotifyFirstCity == null ? string.Empty : orderExportProfile.NotifyFirstCity;
                    exportResult.NotifyFirstLine4 = orderExportProfile.NotifyFirstState == null ? string.Empty : orderExportProfile.NotifyFirstState;
                    exportResult.NotifyFirstLine5 = orderExportProfile.NotifyFirstTelephoneNumber == null ? string.Empty : orderExportProfile.NotifyFirstTelephoneNumber;
                    exportResult.NotifyFirstLine6 = orderExportProfile.NotifyFirstFaxNumber == null ? string.Empty : orderExportProfile.NotifyFirstFaxNumber;
                    exportResult.NotifyFirstLine7 = orderExportProfile.NotifyFirstEmail == null ? string.Empty : orderExportProfile.NotifyFirstEmail;
                    exportResult.NotifyFirstAddress1 = orderExportProfile.NotifyFirstCountry == null ? string.Empty : orderExportProfile.NotifyFirstCountry;
                    exportResult.NotifyFirstAddress2 = orderExportProfile.NotifyFirstZip == null ? string.Empty : orderExportProfile.NotifyFirstZip;
                    exportResult.NotifySecondLine1 = orderExportProfile.NotifySecondAddress1 == null ? string.Empty : orderExportProfile.NotifySecondAddress1;
                    exportResult.NotifySecondLine2 = orderExportProfile.NotifySecondAddress2 == null ? string.Empty : orderExportProfile.NotifySecondAddress2;
                    exportResult.NotifySecondLine3 = orderExportProfile.NotifySecondCity == null ? string.Empty : orderExportProfile.NotifySecondCity;
                    exportResult.NotifySecondLine4 = orderExportProfile.NotifySecondState == null ? string.Empty : orderExportProfile.NotifySecondState;
                    exportResult.NotifySecondLine5 = orderExportProfile.NotifySecondTelephoneNumber == null ? string.Empty : orderExportProfile.NotifySecondTelephoneNumber;
                    exportResult.NotifySecondLine6 = orderExportProfile.NotifySecondFaxNumber == null ? string.Empty : orderExportProfile.NotifySecondFaxNumber;
                    exportResult.NotifySecondLine7 = orderExportProfile.NotifySecondEmail == null ? string.Empty : orderExportProfile.NotifySecondEmail;
                    exportResult.NotifySecondAddress1 = orderExportProfile.NotifySecondCountry == null ? string.Empty : orderExportProfile.NotifySecondCountry;
                    exportResult.NotifySecondAddress2 = orderExportProfile.NotifySecondZip == null ? string.Empty : orderExportProfile.NotifySecondZip;
                    exportResult.ShippingContainer1 = orderExportProfile.ShippingContainerMarking1 == null ? string.Empty : orderExportProfile.ShippingContainerMarking1;
                    exportResult.ShippingContainer2 = orderExportProfile.ShippingContainerMarking2 == null ? string.Empty : orderExportProfile.ShippingContainerMarking2;
                    exportResult.ShippingContainer3 = orderExportProfile.ShippingContainerMarking3 == null ? string.Empty : orderExportProfile.ShippingContainerMarking3;
                    exportResult.ShippingContainer4 = orderExportProfile.ShippingContainerMarking4 == null ? string.Empty : orderExportProfile.ShippingContainerMarking4;
                    exportResult.ShippingContainer5 = orderExportProfile.ShippingContainerMarking5 == null ? string.Empty : orderExportProfile.ShippingContainerMarking5;
                    exportResult.UpdateUserId = await _userService.GetLoggedOnUserId();
                    exportResult.UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                    result_CustExportProfile = await _orderRepository.UpdateCustOrderExportProfile(exportResult);
                }
                else
                {
                    var resExportDetails = _mapper.Map<TlCustOrderExport>(orderExportProfile);
                    resExportDetails.OrderNo = orderExportProfile.OrderNo.ToString();
                    resExportDetails.ExportShipToCountryCd = orderExportProfile.ShipToCountryCd;
                    resExportDetails.ExportShipToStateCd = orderExportProfile.ShipToStateCd;
                    resExportDetails.ExportShipToCityNm = orderExportProfile.ShipToCityNm;
                    resExportDetails.FinalIncoterm = orderExportProfile.FinalIncoterm;
                    resExportDetails.FinalIncotermDesc = orderExportProfile.FinalIncotermDescription;
                    resExportDetails.ContainerType = orderExportProfile.ContainerType;
                    resExportDetails.FreightPayment = orderExportProfile.FreightPayment;
                    resExportDetails.IntIncoterm = orderExportProfile.IntIncoterm;
                    resExportDetails.IntIncotermDesc = orderExportProfile.IntIncotermDescription;
                    resExportDetails.ShippingContainer1 = orderExportProfile.ShippingContainerMarking1;
                    resExportDetails.ShippingContainer2 = orderExportProfile.ShippingContainerMarking2;
                    resExportDetails.ShippingContainer3 = orderExportProfile.ShippingContainerMarking3;
                    resExportDetails.ShippingContainer4 = orderExportProfile.ShippingContainerMarking4;
                    resExportDetails.ShippingContainer5 = orderExportProfile.ShippingContainerMarking5;
                    resExportDetails.UserId = await _userService.GetLoggedOnUserId();
                    resExportDetails.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                    resExport = await _orderRepository.SaveCustOrderExportDetails(resExportDetails);
                }

                ////var result_OrderExportProfile = await _orderRepository.UpdateOrderExportProfile(orderDetails.Result);
                //var result_CustExportProfile = await _orderRepository.UpdateCustOrderExportProfile(exportResult);
                if (resExport == true)
                    return true;
                else
                if (result_CustExportProfile == true)
                    return true;
                else
                    return false;
            }
            return false;
        }
        public async Task<bool> UpdateCustomerProfile(OrderDetailViewModel customerProfile)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            bool resExport = false;
            bool result_CustProfile = false;

            if (customerProfile != null)
            {
                var customerDetail = await _orderRepository.GetCustOrderProfileById(customerProfile.OrderNo);
                //// Customer Profile
                //var customerDetail = await _customerRepository.GetCustomerById(Convert.ToInt64(customerProfile.CustNo));              

                if (customerDetail != null)
                {
                    //customerProfile = _mapper.Map<CustOrderProfileViewModel>(customerProfile);
                    customerDetail.ArNo = customerProfile.ArNo == null ? 0 : customerProfile.ArNo;
                    customerDetail.CsrInits = customerProfile.CsrInits == null ? string.Empty : customerProfile.CsrInits;
                    customerDetail.Contact = customerProfile.Contact == null ? string.Empty : customerProfile.Contact;
                    //customerDetail.InforBpNo = customerProfile.InforBpNo == null ? string.Empty : customerProfile.InforBpNo;
                    customerDetail.FaxPhoneNo = customerProfile.FaxPhoneNo == null ? 0 : customerProfile.FaxPhoneNo;
                    customerDetail.IntlPhone = customerProfile.IntlPhone == null ? 0 : customerProfile.IntlPhone;
                    customerDetail.IntlFax = customerProfile.IntlFax == null ? 0 : customerProfile.IntlFax;
                    customerDetail.EmailAddr = customerProfile.EmailAddr == null ? string.Empty : customerProfile.EmailAddr;
                    customerDetail.ArgGeoZone = customerProfile.ArgGeoZone == null ? string.Empty : customerProfile.ArgGeoZone;
                    customerDetail.ArgGeoArea = customerProfile.ArgGeoArea == null ? string.Empty : customerProfile.ArgGeoArea;
                    customerDetail.InvoicingFormat = customerProfile.InvoiceFormatCd == null ? string.Empty : customerProfile.InvoiceFormatCd;
                    customerDetail.BranchGeoArea = customerProfile.BranchGeoArea == null ? string.Empty : customerProfile.BranchGeoArea;
                    customerDetail.BranchGeoZone = customerProfile.BranchGeoZone == null ? string.Empty : customerProfile.BranchGeoZone;
                    customerDetail.CreditRatingCd = customerProfile.CreditRatingCd == null ? string.Empty : customerProfile.CreditRatingCd;
                    customerDetail.CreditMgrNm = customerProfile.CreditMgrNm == null ? string.Empty : customerProfile.CreditMgrNm;
                    customerProfile.BillingTerms = customerProfile.PaymtTermsCd == null ? string.Empty : customerProfile.PaymtTermsCd;
                    customerDetail.TopsCode = customerProfile.TopsCode == null ? string.Empty : customerProfile.TopsCode;
                    customerDetail.AltContact = customerProfile.AltContact == null ? string.Empty : customerProfile.AltContact;
                    customerDetail.AltEmailAddr = customerProfile.AltEmailAddr == null ? string.Empty : customerProfile.AltEmailAddr;
                    customerDetail.AltFax = customerProfile.AltFax == null ? string.Empty : customerProfile.AltFax;
                    customerDetail.AltIntlFax = customerProfile.AltIntlFax == null ? string.Empty : customerProfile.AltIntlFax;
                    customerDetail.AltIntlPhone = customerProfile.AltIntlPhone == null ? string.Empty : customerProfile.AltIntlPhone;
                    customerDetail.AltPhoneNo = customerProfile.AltPhoneNo == null ? string.Empty : customerProfile.AltPhoneNo;
                    customerDetail.CustNo = customerProfile.ShipToNo == null ? 0 : (int)customerProfile.ShipToNo;
                    customerDetail.PhoneNo = Convert.ToInt64(customerProfile.InforBpNo);
                    customerDetail.UpdateUserId = await _userService.GetLoggedOnUserId();
                    customerDetail.UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                    result_CustProfile = await _orderRepository.UpdateCustOrderProfile(customerDetail);
                }
                else
                {
                    var resCustDetails = _mapper.Map<TlCustOrderProfile>(customerProfile);
                    resCustDetails.InvoicingFormat = customerProfile.InvoiceFormatCd == null ? string.Empty : customerProfile.InvoiceFormatCd;
                    customerProfile.BillingTerms = customerProfile.PaymtTermsCd == null ? string.Empty : customerProfile.PaymtTermsCd;
                    resCustDetails.CustNo = customerProfile.ShipToNo == null ? 0 : (int)customerProfile.ShipToNo;
                    resCustDetails.TopsCode = customerProfile.TopsCode == null ? string.Empty : customerProfile.TopsCode;
                    resCustDetails.UserId = await _userService.GetLoggedOnUserId();
                    resCustDetails.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                    resExport = await _orderRepository.SaveCustOrderDetails(resCustDetails);
                }
                if (result_CustProfile == true || resExport == true)
                    return true;
                else
                    return false;
            }
            return false;
        }
        async public Task<OptimizeSummary> GetOptimizeOrder(int locNo, string orderNo, int custno, string custkeyword, OptimizeOrderFilterViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            var optimizeOrder = new List<OptimizeOrderViewModel>();
            var objOptimizeOrderSummary = new OptimizeSummary();
            List<TlCustOrder> objCustOrderDetail = new List<TlCustOrder>();
            var abvNames = await _orderRepository.GetCustomerAbvName();
            if (orderNo != null)
            {
                var orderDetail = await _orderRepository.GetOrdersByOrderNo(orderNo, Constants.ORDERSTATUSRELEASED);
                objCustOrderDetail = orderDetail.Where(x => x.LocNo == locNo).ToList();
            }
            else if (custno > 0)
            {
                var orderDetail = await _orderRepository.GetOrdersByCustNo(custno, Constants.ORDERSTATUSRELEASED);
                objCustOrderDetail = orderDetail.Where(x => x.LocNo == locNo).ToList();
            }
            else if (custkeyword != null)
            {
                var orderDetail = await _orderRepository.GetOrdersByKeyword(custkeyword, Constants.ORDERSTATUSRELEASED);
                objCustOrderDetail = orderDetail.Where(x => x.LocNo == locNo).ToList();
            }
            else
            {
                var orderDetail = await _orderRepository.GetOrdersByStatus(Constants.ORDERSTATUSRELEASED);
                objCustOrderDetail = orderDetail.Where(x => x.LocNo == locNo).ToList();
            }

            foreach (TlCustOrder orderDetail in objCustOrderDetail)
            {
                var lstParts = await _orderRepository.GetCustOrderPartInfo(orderDetail.OrderNo);
                //If order has no part or order qty 0 then don't show this order
                bool validPartAvailable = lstParts.Any(x => x.OrderQty > 0);
                if (validPartAvailable)
                {
                    if (orderDetail.LoadNo != null && orderDetail.LoadNo > 0)
                    {
                        var loadDetails = await _orderRepository.GetAIMBOCSFromTlLoad(orderDetail.LoadNo);
                        var loadOrderDetails = await _orderRepository.GetAIMBOCSDetails(orderDetail.OrderNo);
                        var ordersWithTruckLoadRoute = from a in objCustOrderDetail
                                                       join b in loadOrderDetails on a.OrderNo equals b.OrderNo
                                                       where a.RoutingDesc == Constants.ROUTINGDESC_TRUCKLOAD
                                                       select a;
                        if (loadDetails != null && loadDetails.Count() > 0 && ordersWithTruckLoadRoute != null && ordersWithTruckLoadRoute.Count() > 0)
                        {
                            var custShipToDetails = await _orderRepository.GetAltHeaderInfo(orderDetail.ShipToNo);
                            var custOrderProfile = await _orderRepository.GetCustOrderProfileById(orderDetail.OrderNo);
                            var CustNm = abvNames.Where(x => x.OrderNo == orderDetail.OrderNo).FirstOrDefault().CustAbvName;
                            var result = (new OptimizeOrderViewModel
                            {
                                ORDERNO = orderDetail.OrderNo,
                                CUSTNM = CustNm,
                                CITYNM = custShipToDetails.FirstOrDefault().CityNm,
                                TOPSCODE = custOrderProfile?.TopsCode ?? custShipToDetails.FirstOrDefault().TopsCode,
                                DELIVERYDT = orderDetail.DeliveryDt == null ? null : DateTime.Parse(orderDetail.DeliveryDt?.ToString("yyyy-MM-dd")),
                                SCHEDULEDT = orderDetail.ScheduleDt == null ? null : DateTime.Parse(orderDetail.ScheduleDt?.ToString("yyyy-MM-dd")),
                                ORDERPALLETQTY = (short?)(loadOrderDetails.FirstOrDefault().FullPalletPallets + loadOrderDetails.FirstOrDefault().LamiRepackPallets +
                                loadOrderDetails.FirstOrDefault().SundryRepackPallets + loadOrderDetails.FirstOrDefault().TempRepackPallets),
                                ORDERWGT = orderDetail.OrderWgt,
                                ESTIMATEDPACKERS = orderDetail.EstimatedPackers,
                                ORDERSTATUSCD = orderDetail.OrderStatusCd,
                                AimbocsProcessing = orderDetail.AimbocsProcessing,
                                DUEDATE = orderDetail.RequestedDt == null ? null : DateTime.Parse(orderDetail.RequestedDt?.ToString("yyyy-MM-dd")),
                            });
                            optimizeOrder.Add(result);
                        }
                    }
                }
            }
            optimizeOrder = optimizeOrder.Where(x => filters.Order_No != null && x.ORDERNO != null && x.ORDERNO.Contains(filters.Order_No) || filters.Order_No == null)
                    .Where(x => filters.Schedule_Dt != null && x.SCHEDULEDT != null && Convert.ToDateTime(x.SCHEDULEDT).ToShortDateString() == filters.Schedule_Dt || filters.Schedule_Dt == null)
                    .Where(x => filters.Delivery_Dt != null && x.DELIVERYDT != null && Convert.ToDateTime(x.DELIVERYDT).ToShortDateString() == filters.Delivery_Dt || filters.Delivery_Dt == null)
                    .Where(x => filters.CustName != null && x.CUSTNM != null && x.CUSTNM.Contains(filters.CustName.ToUpper()) || filters.CustName == null)
                    .Where(x => filters.City != null && x.CITYNM != null && x.CITYNM.Contains(filters.City.ToUpper()) || filters.City == null)
                    .Where(x => filters.Pallet != null && x.ORDERPALLETQTY != null && x.ORDERPALLETQTY == filters.Pallet || filters.Pallet == null)
                    .Where(x => filters.Weight != null && x.ORDERWGT != null && x.ORDERWGT == filters.Weight || filters.Weight == null)
                    .Where(x => filters.Packers != null && x.ESTIMATEDPACKERS != null && x.ESTIMATEDPACKERS == filters.Packers || filters.Packers == null)
                    .Where(x => filters.OrderStatus != null && x.ORDERSTATUSCD != null && x.ORDERSTATUSCD == filters.OrderStatus || filters.OrderStatus == null)
                    .Where(x => filters.DueDt != null && x.DUEDATE != null && Convert.ToDateTime(x.DUEDATE).ToShortDateString() == filters.DueDt || filters.DueDt == null)
                    .ToList();

            var sort = ConvertSort(sortColumn);
            var orderByProperty = typeof(OptimizeOrderViewModel).GetProperty(sort.ToUpper());
            var pagedData = PagedList<OptimizeOrderViewModel>.ToPagedList(optimizeOrder, pageNumber,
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
            pagedData.Select(x =>
            {
                x.ORDERINFO = GetOrderInfo(x.ORDERNO, "OPEN").Result.ToList();
                return x;
            }).ToList();
            objOptimizeOrderSummary.optimizeOrderList = pagedData;
            objOptimizeOrderSummary.pagingMetaData = pagingMetadata;
            if (objOptimizeOrderSummary.optimizeOrderList.Count > 0)
                return objOptimizeOrderSummary;
            else
                return null;
        }
        public async Task<(bool updateOptimizeOrder, bool emptyDateFields, string strError)> UpdateOptimizeOrder(List<OptimizedOrderScheduleDataViewModel> optimizeOrder)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            bool retOptimizeOrder;
            string strError = string.Empty;
            if (optimizeOrder != null)
            {
                var editOrderList = new List<TlCustOrder>();
                //CHECK AIMBOCS FLAG AND UPDATE
                var orderlst = optimizeOrder.Select(x => x.OrderNo).ToList();
                strError = await CheckAimbocsProcessingFlag(orderlst);
                if (strError != string.Empty)
                    return (false, false, strError);

                //Stop the Optimization process if the aimbocs incompleet flag is set Y
                strError = await CheckAimbocsIncompleteFlag(orderlst);
                if (strError != string.Empty)
                    return (false, false, strError);

                var result = _orderRepository.GetOrdersListAsync();
                foreach (OptimizedOrderScheduleDataViewModel editOptimizeOrder in optimizeOrder)
                {
                    var editOptOrder = result.Result.Where(x => x.OrderNo == editOptimizeOrder.OrderNo).FirstOrDefault();
                    if (editOptOrder.OrderStatusCd.ToUpper() == Constants.ORDERSTATUSRELEASED)
                    //&& editOptimizeOrder.ScheduleDt != null && editOptimizeOrder.DeliveryDt != null)
                    {
                        DateTime? inputScheduleDt = null, existingScheduleDt = null, inputDeliveryDt = null, existingDeliveryDt = null;
                        if (editOptOrder.ScheduleDt != null)
                            existingScheduleDt = DateTime.Parse(editOptOrder.ScheduleDt?.ToUniversalTime().ToString("dd-MMM-yy 00:00:00"));
                        if (editOptimizeOrder.ScheduleDt != null)
                            inputScheduleDt = DateTime.Parse(editOptimizeOrder.ScheduleDt?.ToUniversalTime().ToString("dd-MMM-yy 00:00:00"));
                        if (editOptOrder.DeliveryDt != null)
                            existingDeliveryDt = DateTime.Parse(editOptOrder.DeliveryDt?.ToUniversalTime().ToString("dd-MMM-yy 00:00:00"));
                        if (editOptimizeOrder.DeliveryDt != null)
                            inputDeliveryDt = DateTime.Parse(editOptimizeOrder.DeliveryDt?.ToUniversalTime().ToString("dd-MMM-yy 00:00:00"));

                        editOptOrder.ScheduleDt = editOptimizeOrder.ScheduleDt == null ?
                            inputScheduleDt : existingScheduleDt > inputScheduleDt ? existingScheduleDt : inputScheduleDt;
                        editOptOrder.DeliveryDt = editOptimizeOrder.DeliveryDt == null ?
                            inputDeliveryDt : existingDeliveryDt > inputDeliveryDt ? existingDeliveryDt : inputDeliveryDt;
                        editOptOrder.OrderStatusCd = Constants.ORDERSTATUSOPTIMIZED;
                        editOptOrder.UpdateUserId = await _userService.GetLoggedOnUserId();
                        editOptOrder.UpdateDate = await _convertDate.ConvertToEasternTime(DateTime.UtcNow);
                        editOrderList.Add(editOptOrder);
                    }
                }
                retOptimizeOrder = await _orderRepository.UpdateOrderBulk(editOrderList);
                if (retOptimizeOrder)//Call the P_TL_GET_OPTIMIZATION_CSV stored procedure when change the status to Optimize
                {
                    var order_no = String.Join(",", editOrderList.Select(p => p.OrderNo));
                    await GetOptimizationCSV(order_no);
                    await SendOrderDetailsToAimbocs(order_no);
                    //Send Orders for Pricing
                    await SendOrdersforPricing(order_no);
                }
                return (retOptimizeOrder, false, strError);
            }
            return (true, false, strError);
        }

        private IEnumerable<StatusViewModel> StatusResultFilter(IEnumerable<StatusViewModel> obj)
        {
            UserDetailsViewModel permissions = null;
            var emailId = _userService.GetLoggedOnUserEmailId().Result;
            _cacheService.TryGetValue<UserDetailsViewModel>("UserId:" + emailId, out permissions);

            if (permissions == null) return obj;

            var filteredOrderDetails = new List<StatusViewModel>();


            foreach (var permission in permissions.PermissionViewModel)
            {
                var objList = obj.Where(x => x.StatusDesc == permission.ResourceAttrValue);
                filteredOrderDetails.AddRange(objList);
            }
            return filteredOrderDetails;
        }

        private IEnumerable<T> ResultFilter<T>(IEnumerable<T> obj)
        {
            UserDetailsViewModel permissions = null;
            var emailId = _userService.GetLoggedOnUserEmailId().Result;
            _cacheService.TryGetValue<UserDetailsViewModel>("UserId:" + emailId, out permissions);

            if (permissions == null) return obj;

            var filteredOrderDetails = new List<T>();
            foreach (var permission in permissions.PermissionViewModel)
            {
                if (permission.ResourceAttrValue != "ALLSTATUS")
                {
                    if (permission.ResourceAttr != null && permission.ResourceAttrValue != null && permission.ViewPermission == "1")
                    {
                        var objList = obj.Where(x => x.GetType().GetProperty(permission.ResourceAttr).GetValue(x, null).ToString() == permission.ResourceAttrValue.ToUpper());
                        filteredOrderDetails.AddRange(objList);
                    }

                }

            }
            return filteredOrderDetails;
        }
        public async Task<CombineOrderSummary> GetOrderListByOrderNo(int locNo, SearchByCustnmOrKeyword search, string searchValue, OrderListFiltersViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            var combineOrder = new CombineOrderViewModel();
            var combineListSummary = new CombineOrderSummary();
            List<TlCustOrder> objCustOrderDetail = new List<TlCustOrder>();
            List<OrderList> orderlist = new List<OrderList>();

            var validParmList = await _orderRepository.GetValidParmsList();
            var shipResult = validParmList.Where(o => o.ParmNm == Constants.VALID_PARMS_SHIPVIA).Select(o => o.ParmDesc).FirstOrDefault();
            if (search == SearchByCustnmOrKeyword.CustNo)
            {
                var orderDetail = await _orderRepository.GetOrderListBasedOnStatus(Convert.ToInt64(searchValue), Constants.ORDERSTATUSNEW, Constants.ORDERSTATUSHOLD, Constants.ORDERSTATUSRELEASED, shipResult);
                orderDetail = orderDetail.Where(x => x.LocNo == locNo);
                objCustOrderDetail = orderDetail.ToList();
            }
            else if (search == SearchByCustnmOrKeyword.Keyword)
            {
                var orderDetail = await _orderRepository.GetOrderListBasedOnKeyword(searchValue, Constants.ORDERSTATUSNEW, Constants.ORDERSTATUSHOLD, Constants.ORDERSTATUSRELEASED, shipResult);
                orderDetail = orderDetail.Where(x => x.LocNo == locNo);
                objCustOrderDetail = orderDetail.ToList();
            }

            foreach (TlCustOrder orderDetail in objCustOrderDetail)
            {

                var loadDetails = await _orderRepository.GetAIMBOCSFromTlLoad(orderDetail.LoadNo);
                var loadOrderDetails = await _orderRepository.GetAIMBOCSDetails(orderDetail.OrderNo);
                var ordersWithTruckLoadRoute = from a in objCustOrderDetail
                                               join b in loadOrderDetails on a.OrderNo equals b.OrderNo
                                               select a;
                if (loadDetails != null && loadDetails.Count() > 0 && ordersWithTruckLoadRoute != null && ordersWithTruckLoadRoute.Count() > 0)
                {
                    var custShipToDetails = await _orderRepository.GetAltHeaderInfo(orderDetail.ShipToNo);
                    var result = (new OrderList
                    {
                        OrderNo = orderDetail.OrderNo,
                        CityNm = custShipToDetails.FirstOrDefault().CustNm,
                        Keyword = custShipToDetails.FirstOrDefault().OldShipToNo,
                        OrderWeight = orderDetail.OrderWgt,
                        CustPONo = orderDetail.CustPoNo,
                        OrderdDt = orderDetail.OrderDt,
                        OrderPalletQty = orderDetail.OrderPalletQty,
                        OrderStatusCd = orderDetail.OrderStatusCd,
                        AimbocsProcessing = orderDetail.AimbocsProcessing

                    });
                    orderlist.Add(result);
                }
            }
            if (filters.order_No != null || filters.orderStatus != null || filters.orderDt != null || filters.cust_PO_NO != null || filters.keyword != null || filters.custName != null || filters.city != null || filters.pallets != null || filters.OrderWgt != null)
            {
                orderlist = orderlist.Where(x => filters.order_No != null && x.OrderNo != null && x.OrderNo.Contains(filters.order_No) || filters.order_No == null)
                   .Where(x => filters.orderStatus != null && x.OrderStatusCd != null && x.OrderStatusCd.Contains(filters.orderStatus.ToUpper()) || filters.orderStatus == null)
                   .Where(x => filters.orderDt != null && x.OrderdDt != null && Convert.ToDateTime(x.OrderdDt).ToShortDateString() == filters.orderDt || filters.orderDt == null)
                   .Where(x => filters.cust_PO_NO != null && x.CustPONo != null && x.CustPONo.Contains(filters.cust_PO_NO) || filters.cust_PO_NO == null)
                   .Where(x => filters.keyword != null && x.Keyword != null && x.Keyword.Contains(filters.keyword.ToUpper()) || filters.keyword == null)
                   .Where(x => filters.city != null && x.CityNm != null && x.CityNm.Contains(filters.city.ToUpper()) || filters.city == null)
                   .Where(x => filters.pallets != null && x.OrderPalletQty != null && x.OrderPalletQty == filters.pallets || filters.pallets == null)
                   .Where(x => filters.OrderWgt != null && x.OrderWeight != null && x.OrderWeight == filters.OrderWgt || filters.OrderWgt == null)
                   .ToList();
            }
            if (orderlist.Count > 0)
                combineOrder.orderList = orderlist;

            var sort = ConverCombineSort(sortColumn);
            var orderByProperty = typeof(OrderList).GetProperty(sort);
            var pagedData = PagedList<OrderList>.ToPagedList(orderlist, pageNumber,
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
            combineListSummary.orderList = pagedData;
            combineListSummary.pagingMetaDataForOrderList = pagingMetadata;

            if (combineListSummary.orderList.Count > 0)
                return combineListSummary;
            else
                return null;

        }
        public async Task<List<string>> GetCustOrderCommentTypeList()
        {
            var validParmList = await _orderRepository.GetValidParmsList();
            var result = validParmList.Where(o => o.ParmNm == Constants.VALID_PARMS_CUST_ORDER_CMNT_NM).Select(x => x.ParmCd).Distinct();
            if (result != null && result.Count() > 0)
            {
                return result.ToList();
            }
            return null;
        }
        public async Task<long> GenerateNewCustOrderCmntNumber(string OrderNo, int LineNo)
        {
            var maxCustOrderCmntExtraLineNo = await _orderRepository.GetMaxCustOrderCmntEtxtraLineNo(OrderNo, LineNo);
            var maxCustOrderCmntCancelExtraLineNo = await _orderRepository.GetMaxLineNoInCustOrderCmntInCancel(OrderNo, LineNo);
            return maxCustOrderCmntCancelExtraLineNo > maxCustOrderCmntExtraLineNo ? maxCustOrderCmntCancelExtraLineNo + 1 : maxCustOrderCmntExtraLineNo + 1;
        }
        public async Task<(bool saveCustOrderCmnt, bool duplicateCustOrderCmnt, bool aimbocsRunning)> SaveCustOrderCmnt(CustOrderCmntViewModel custOrderCmnt)
        {
            var orderDetails = await _orderRepository.GetOrderByOrderNo(custOrderCmnt.OrderNo);
            if (orderDetails.AimbocsProcessing == "N" || orderDetails.AimbocsProcessing == null)
            {
                bool retInsertValue = false;
                var dupOrderCmnt = await _orderRepository.GetOrderLinesInfoFromCmnt(custOrderCmnt.OrderNo);
                var dupOrderCmntLines = dupOrderCmnt.Where(x => x.LineNo == (custOrderCmnt.LineNo == 0 ? 99999 : custOrderCmnt.LineNo) && x.CmntTypeCd == custOrderCmnt.CMNTTYPECD &&
                x.CmntText == custOrderCmnt.CMNTTEXT).ToList();
                if (dupOrderCmntLines != null && dupOrderCmntLines.Count() > 0)
                    return (false, true, false);
                if (custOrderCmnt != null)
                {
                    if (custOrderCmnt.LineNo == 0)
                        custOrderCmnt.LineNo = 99999;
                    custOrderCmnt.ExtraLineNo = (short)await GenerateNewCustOrderCmntNumber(custOrderCmnt.OrderNo, custOrderCmnt.LineNo);
                    var result = _mapper.Map<TlCustOrderCmnt>(custOrderCmnt);
                    result.UserId = await _userService.GetLoggedOnUserId();
                    result.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                    retInsertValue = await _orderRepository.SaveCustOrderCmnt(result);
                }
                return (retInsertValue, false, false);
            }
            else
                return (false, false, true);
        }
        public async Task<(bool updateCmnt, bool duplicateCmnt, bool aimbocsRunning, string errorMsg)> UpdateCustOrderCmnt(CustOrderCmntViewModel editCustOrderCmnt)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            var orderDetails = await _orderRepository.GetOrderByOrderNo(editCustOrderCmnt.OrderNo);
            if (orderDetails.AimbocsProcessing == "N" || orderDetails.AimbocsProcessing == null)
            {
                var retUpdateValue = false;
                if (editCustOrderCmnt != null)
                {
                    var result = await _orderRepository.GetOrderLinesInfoFromCmnt(editCustOrderCmnt.OrderNo);
                    var dupOrderCmnt = result.Where(x => x.LineNo == editCustOrderCmnt.LineNo && x.CmntTypeCd == editCustOrderCmnt.CMNTTYPECD &&
                    x.CmntText == editCustOrderCmnt.CMNTTEXT);
                    if (dupOrderCmnt != null && dupOrderCmnt.Count() > 0)
                        return (false, true, false, string.Empty);
                    var custOrderCmntEditData = result.Where(x => x.LineNo == editCustOrderCmnt.LineNo && x.ExtraLineNo == editCustOrderCmnt.ExtraLineNo).FirstOrDefault();

                    //CHECK IF COMMENT IS REQUIRED FOR BATCH
                    // DO NOT ALLOW "UNINVOICE OF", "REINVOICE OF", "FRM:O", "FROM" TO EDIT
                    if (custOrderCmntEditData.CmntText.ToUpper().StartsWith("UNINVOICE OF") || custOrderCmntEditData.CmntText.ToUpper().StartsWith("REINVOICE OF"))
                        return (false, false, false, Constants.CMNT_REQD_FOR_BATCH);

                    if (orderDetails.CreditMemoReasonCd != null && (custOrderCmntEditData.CmntText.ToUpper().StartsWith("FRM:O") || custOrderCmntEditData.CmntText.ToUpper().StartsWith("FROM")))
                        return (false, false, false, Constants.CMNT_REQD_FOR_BATCH);

                    //SAVE Order Comment
                    custOrderCmntEditData.CmntTypeCd = editCustOrderCmnt.CMNTTYPECD != null ? editCustOrderCmnt.CMNTTYPECD : String.Empty;
                    custOrderCmntEditData.CmntText = editCustOrderCmnt.CMNTTEXT != null ? editCustOrderCmnt.CMNTTEXT : String.Empty;
                    custOrderCmntEditData.UpdateUserId = await _userService.GetLoggedOnUserId();
                    custOrderCmntEditData.UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                    retUpdateValue = await _orderRepository.UpdateCustOrderCmnt(custOrderCmntEditData);
                    return (retUpdateValue, false, false, string.Empty);
                }
                return (retUpdateValue, false, false, string.Empty);
            }
            else
                return (false, false, true, string.Empty);
        }
        public async Task<(bool ret, bool aimbocsRunning, string errorMsg)> DeleteCustOrderCmnt(CustOrderCmntViewModel deleteCustOrderCmnt)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            var orderDetails = await _orderRepository.GetOrderByOrderNo(deleteCustOrderCmnt.OrderNo);
            if (orderDetails.AimbocsProcessing == "N" || orderDetails.AimbocsProcessing == null)
            {
                if (deleteCustOrderCmnt != null)
                {
                    var result = await _orderRepository.GetOrderLinesInfoFromCmnt(deleteCustOrderCmnt.OrderNo);
                    var custOrderCmntData = result.Where(x => x.LineNo == deleteCustOrderCmnt.LineNo && x.ExtraLineNo == deleteCustOrderCmnt.ExtraLineNo).FirstOrDefault();

                    if (custOrderCmntData.CmntText.ToUpper().StartsWith("UNINVOICE OF") || custOrderCmntData.CmntText.ToUpper().StartsWith("REINVOICE OF"))
                        return (false, false, Constants.CMNT_REQD_FOR_BATCH);

                    if (orderDetails.CreditMemoReasonCd != null && (custOrderCmntData.CmntText.ToUpper().StartsWith("FRM:O") || custOrderCmntData.CmntText.ToUpper().StartsWith("FROM")))
                        return (false, false, Constants.CMNT_REQD_FOR_BATCH);

                    var custOrderCmntCancelDet = _mapper.Map<TlCustOrderCmntCancel>(custOrderCmntData);
                    var retInsertValue = await _orderRepository.SaveCustOrderCmntInCancel(custOrderCmntCancelDet);
                    return (await _orderRepository.DeleteCustOrderCmnt(custOrderCmntData), false, string.Empty);
                }
                return (true, false, string.Empty);
            }
            else
                return (false, true, string.Empty);
        }

        public async Task<string> SaveCombineOrder(string masterOrderNo, int total, int weight, List<OrderList> orderList)
        {
            List<TlCustOrderPart> selectedOrderPart = new List<TlCustOrderPart>();
            List<TlCustOrderPart> masterOrdrPart = new List<TlCustOrderPart>();
            List<TlCustOrder> orderlst = new List<TlCustOrder>();
            List<NoCombineOrderShipto> oCombine = new List<NoCombineOrderShipto>();
            List<TlLoad> oLoad = new List<TlLoad>();
            List<TlLoadOrder> oLoadOrder = new List<TlLoadOrder>();
            List<TlCustOrderCmnt> ocommnt = new List<TlCustOrderCmnt>();
            try
            {
                _orderRepository.TransactionBegin();

                if (orderList.Count > 0)
                {
                    string userId = await _userService.GetLoggedOnUserId();
                    var masterPartInfo = _orderRepository.GetCustOrderPartInfo(masterOrderNo).Result;
                    masterOrdrPart.AddRange(masterPartInfo.ToList());
                    var getComntsmaster = _orderRepository.GetOrderLinesInfoFromCmnt(masterOrderNo).Result;
                    //  ocommnt.AddRange(getComntsmaster.ToList());
                    if (masterOrdrPart.Count > 0)
                    {
                        foreach (var item in orderList)
                        {
                            if (masterOrderNo != item.OrderNo)
                            {
                                var orderlist = await _orderRepository.GetCustOrderPartInfo(item.OrderNo);
                                var getComnts = await _orderRepository.GetOrderLinesInfoFromCmnt(item.OrderNo);
                                if (orderlist.Count() > 0)
                                    selectedOrderPart.AddRange(orderlist.ToList());
                                else
                                    return Constants.MESSAGE_PART_NOTFOUND;
                                if (getComnts.Count() > 0)
                                {
                                    getComnts.ToList().ForEach(x => { x.UserId = userId; x.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result; });
                                    ocommnt.AddRange(getComnts.ToList());
                                }

                                var mastOrderlst = await _orderRepository.GetOrderByOrderNo(item.OrderNo);
                                orderlst.Add(mastOrderlst);

                                //Delete Break order sequence table
                                var breakOrderSeq = await _orderRepository.GetBreakOrderSequence(item.OrderNo);
                                if (breakOrderSeq.Any())
                                    await _orderRepository.DeleteBreakOrderSequence(breakOrderSeq.ToList());

                                //DELETE TL_CUST_ORDER_PALLET - COMMENETD OUT AS EF THROWS ERROR WHEN DELETING W/O PRIMARY KEY
                                // var custOrderPallet = await _orderRepository.GetPartPalletsByOrderNo(item.OrderNo);
                                // if (custOrderPallet.Any())
                                //    await _orderRepository.DeletePartPalletsByOrderNo(custOrderPallet.ToList());

                            }
                        }
                        if (ocommnt.Count > 0)
                        {
                            var result = _mapper.Map<List<TlCustOrderCmntCancel>>(ocommnt);
                            var saveCmntCancel = await _orderRepository.SaveOrderCmntDetailsInCancel(result);
                            if (saveCmntCancel == false)
                            {
                                return saveCmntCancel == false ? "Error in deleteing Order Comments" : "";
                            }
                            //ocommnt.AddRange(getComntsmaster.ToList());
                            await _orderRepository.DeleteCmntOrders(ocommnt);

                        }
                        if (selectedOrderPart.Count >= orderList.Count)
                        {

                            var result = _mapper.Map<List<TlCustOrderPartCancel>>(selectedOrderPart);
                            //result.ForEach(x => { x.UserId = userId; x.InsertDate = DateTime.UtcNow; });
                            var savePartCancel = await _orderRepository.SaveCombineOrderDetailsInCancel(result);

                            //if (selectedOrderPart.Where(x => x.OrderNo != masterOrdrPart.FirstOrDefault().OrderNo).Any())
                            //{
                            //    selectedOrderPart.AddRange(masterOrdrPart);
                            //}

                            if (savePartCancel == false)
                            {
                                return savePartCancel == false ? "Error in deleting Order Parts" : "";
                            }

                            await _orderRepository.DeleteOrderPart(selectedOrderPart);
                            List<TlCustOrderPart> orderPart = new List<TlCustOrderPart>();
                            List<TlCustOrderCmnt> orderCmnt = new List<TlCustOrderCmnt>();
                            List<string> verifiedOrderNo = new List<string>();
                            short lineNo = Convert.ToInt16(GenerateNewLineOrderNumber(masterOrderNo).Result);

                            foreach (var item in selectedOrderPart)
                            {

                                item.LineNo = lineNo;
                                var lineCmnt = ocommnt.Where(x => x.OrderNo == item.OrderNo && x.LineNo == item.LineNo).ToList();
                                string order = item.OrderNo;
                                item.OrderNo = masterOrdrPart.FirstOrDefault().OrderNo;
                                item.UserId = await _userService.GetLoggedOnUserId();
                                if (!verifiedOrderNo.Contains(order))
                                {
                                    foreach (var itemCmnt in lineCmnt)
                                    {
                                        TlCustOrderCmnt orderCmnttext = new TlCustOrderCmnt();
                                        if (itemCmnt.LineNo != 99999)
                                        {
                                            orderCmnttext.LineNo = item.LineNo;
                                            orderCmnttext.ExtraLineNo = orderCmnt.Where(x => x.LineNo == item.LineNo).Count() + 1;
                                        }
                                        else
                                        {
                                            orderCmnttext.LineNo = itemCmnt.LineNo;
                                            orderCmnttext.ExtraLineNo = orderCmnt.Where(x => x.LineNo == itemCmnt.LineNo).Count() + 1;
                                        }
                                        orderCmnttext.OrderNo = item.OrderNo;
                                        orderCmnttext.CmntText = itemCmnt.CmntText;
                                        orderCmnttext.CmntTypeCd = itemCmnt.CmntTypeCd;
                                        orderCmnttext.UserId = await _userService.GetLoggedOnUserId();
                                        orderCmnttext.InsertDate = await _convertDate.ConvertToEasternTime(DateTime.UtcNow);
                                        orderCmnt.Add(orderCmnttext);
                                    }

                                }
                                verifiedOrderNo.Add(order);

                                if (!orderPart.Any())
                                {
                                    orderPart.Add(item);
                                }
                                else
                                {
                                    //if (orderPart.Where(x => x.PartNo == item.PartNo).Any())
                                    //{
                                    //    var qty = orderPart.Where(x => x.PartNo == item.PartNo).FirstOrDefault().OrigOrderQty;
                                    //    orderPart.Where(x => x.PartNo == item.PartNo).FirstOrDefault().OrigOrderQty = qty + item.OrigOrderQty;
                                    //}
                                    //else
                                    //{
                                    orderPart.Add(item);
                                    //}
                                }
                                lineNo = Convert.ToInt16(lineNo + 1);
                            }

                            if (orderCmnt.Count() > 0)
                            {
                                var saveComnt = await _orderRepository.SaveOrderComnts(orderCmnt);
                                if (saveComnt == false)
                                {
                                    _orderRepository.RollBackTransaction();
                                    return saveComnt == false ? "Error in Saving Order comments" : "";
                                }
                            }

                            var partSave = await _orderRepository.SaveOrderPart(orderPart);

                            if (partSave == true)
                            {

                                var orderDetails = _orderRepository.GetOrderByOrderNo(masterOrdrPart.FirstOrDefault().OrderNo);
                                if (orderDetails != null)
                                {
                                    if (orderlst.Count > 0)
                                    {
                                        var ordercancel = _mapper.Map<List<TlCustOrderCancel>>(orderlst);
                                        ordercancel.FirstOrDefault().UserId = userId;
                                        ordercancel.FirstOrDefault().InsertDate = await _convertDate.ConvertToEasternTime(DateTime.UtcNow);
                                        var saveOrderCancel = await _orderRepository.SaveOrderDetailsInCancel(ordercancel);
                                        if (saveOrderCancel == true)
                                            await _orderRepository.DeleteOrder(orderlst);
                                    }

                                    bool resultLoad = false;
                                    foreach (var item in orderlst)
                                    {
                                        var loadRespnse = _orderRepository.GetLoadDetailsByLoadNo(item.LoadNo).Result;
                                        if (loadRespnse != null)
                                        {
                                            loadRespnse.ActiveInd = "N";
                                            loadRespnse.UpdateUserId = await _userService.GetLoggedOnUserId();
                                            loadRespnse.UpdateDate = await _convertDate.ConvertToEasternTime(DateTime.UtcNow);
                                            resultLoad = await _orderRepository.SaveLoadDetailsForCombineOrder(loadRespnse);
                                            //oLoad.Add(loadRespnse);
                                        }
                                    }

                                    if (resultLoad == true)
                                    {
                                        _orderRepository.CommitTransaction();
                                        await SendOrderDetailsToAimbocs(masterOrderNo);
                                        //PRicing job
                                        await SendOrdersforPricing(masterOrderNo);
                                        return resultLoad == true ? "" : Constants.MESSAGE_PART_NOTFOUND;
                                    }
                                    else
                                    {
                                        _orderRepository.RollBackTransaction();
                                        return Constants.MESSAGE_NOLOAD_FOUND;
                                    }
                                }
                            }
                            else
                            {
                                _orderRepository.RollBackTransaction();
                                return Constants.MESSAGE_COMINEORDER_ADDPARTFAILS;
                            }

                        }
                        else
                        {
                            _orderRepository.RollBackTransaction();
                            return Constants.MESSAGE_PART_NOTFOUND;
                        }
                    }
                    else
                    { return Constants.MESSAGE_NOPARTFOUND_MASTERORDER; }
                }
            }
            catch (Exception ex)
            {
                _orderRepository.RollBackTransaction();
            }

            return Constants.MESSAGE_ERROR;

        }
        private static List<NoCombineCustomersAndOrders> ValidateCSVfileforCombineOrders()
        {

            string filePath = @"C:\Users\sxkeetthipatti\AppData\Local\Packages\microsoft.windowscommunicationsapps_8wekyb3d8bbwe\LocalState\Files\S0\3\Attachments\NO_COMBINED_ORDERS[2737].csv";
            bool fileExist = File.Exists(filePath);
            if (fileExist)
            {
                List<NoCombineCustomersAndOrders> list = new List<NoCombineCustomersAndOrders>();
                //int rows = 0;
                using (StreamReader sr = new StreamReader(filePath))
                {
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        string[] columns = line.Split(","); //split columns 
                        NoCombineCustomersAndOrders oNoCombine = new NoCombineCustomersAndOrders();
                        oNoCombine.ShiptoCustomer = Convert.ToInt64(columns[0]);
                        oNoCombine.Keyword = columns[1];
                        list.Add(oNoCombine);
                    }
                }
                return list;
            }
            return null;
        }

        public async Task<bool> ComparePartsPallets(string orderNo)
        {
            var partLst = await _orderRepository.GetCustOrderPartInfo(orderNo);
            var palletLst = await _orderRepository.GetPartPalletsByOrderNo(orderNo);
            var result = from pd in partLst
                         join pl in palletLst on pd.OrderNo equals pl.OrderNo
                         where pd.OrderQty > 0
                         select pd.PartNo;
            result = result.Select(x => x).Except(palletLst.Select(y => y.PartNo));

            if (result.Any())
                return false;

            return true;
        }
        async public Task<AIMBOCSViewModel> GetAIMBOCSInfoBreakOrders(string orderNo)
        {
            AIMBOCSViewModel objAIMBOCSViewModel = new AIMBOCSViewModel();
            var orderDetail = await _orderRepository.GetOrderByOrderNo(orderNo);
            var loadOrderDetails = await _orderRepository.GetAIMBOCSDetails(orderNo);
            var custDetails = await _customerRepository.GetCustomerById(orderDetail.CustNo.Value);
            var loadOrderDetail = loadOrderDetails.FirstOrDefault();
            List<AIMBOCSViewModel> lstOrderDetails = new List<AIMBOCSViewModel>();
            if (orderDetail != null && loadOrderDetail != null)
            {
                var loadDetails = await _orderRepository.GetAIMBOCSFromTlLoad(orderDetail.LoadNo);
                objAIMBOCSViewModel.OrderNo = orderDetail.OrderNo;
                objAIMBOCSViewModel.FullPalletPallets = loadOrderDetail.FullPalletPallets;
                objAIMBOCSViewModel.LAMIPallets = loadOrderDetail.LamiRepackPallets;
                objAIMBOCSViewModel.TEMPREPACKPALLETS = loadOrderDetail.TempRepackPallets;
                objAIMBOCSViewModel.SundryPallet = loadOrderDetail.SundryRepackPallets;
                objAIMBOCSViewModel.Yellow_Box_Count = loadOrderDetail.YellowPallets;
                objAIMBOCSViewModel.LoadNo = orderDetail.LoadNo.Value;
                objAIMBOCSViewModel.CustNo = custDetails.CustNo;
                objAIMBOCSViewModel.AimbocsProcessing = orderDetail.AimbocsProcessing;
                objAIMBOCSViewModel.TotalPallets = orderDetail.OrderPalletQty;
                objAIMBOCSViewModel.TotalWgt = orderDetail.OrderWgt;
                if (loadDetails.Any())
                {
                    var loadDetail = loadDetails.FirstOrDefault();
                    objAIMBOCSViewModel.LoadMaxPallets = loadDetail.LoadMaxPallets;
                    objAIMBOCSViewModel.LoadMaxWgt = loadDetail.LoadMaxWgt;
                }
                lstOrderDetails.Add(objAIMBOCSViewModel);
            }
            if (lstOrderDetails != null && lstOrderDetails.Count > 0)
                return objAIMBOCSViewModel;
            else
                return null;
        }
        public async Task<(bool ret, string res)> UpdateBreakOrderCriteria(AIMBOCSViewModel orderDetail)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            if (orderDetail != null)
            {
                var loadDetails = await _orderRepository.GetAIMBOCSFromTlLoad(orderDetail.LoadNo);
                var custDetails = await _customerRepository.GetCustomerById(orderDetail.CustNo);
                foreach (var loadDetail in loadDetails)
                {
                    if (orderDetail.LoadMaxPallets == 0 || orderDetail.LoadMaxPallets > custDetails.MaxPalletsQty && orderDetail.LoadMaxWgt == 0 || orderDetail.LoadMaxWgt > custDetails.MaxWeight)
                    {
                        //orderDetail.Message = "Max pallet or weight can not be zero or greater than the maximum value";
                        orderDetail.Message = "The Max Pallet Qty and Max Weight should not be greater than Max Pallet Qty = " + custDetails.MaxPalletsQty + ",Max Weight =" + custDetails.MaxWeight + "";
                    }
                    else
                    {
                        loadDetail.LoadMaxPallets = orderDetail.LoadMaxPallets;
                        loadDetail.LoadMaxWgt = orderDetail.LoadMaxWgt;
                        loadDetail.UpdateUserId = await _userService.GetLoggedOnUserId();
                        loadDetail.UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                        return (await _orderRepository.UpdateLoad(loadDetail), orderDetail.Message);
                    }
                }

            }
            return (true, orderDetail.Message);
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
        public async Task<CombineCustomerSummary> GetShiptoCustomerSummary(SearchByCustnmOrKeyword search, string searchValue, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn, CustomerSummaryItem filters)
        {

            CombineCustomerSummary objSummary = new CombineCustomerSummary();
            List<CustomerSummaryItem> lstCustomerSummary = new List<CustomerSummaryItem>();
            //var lstOrders = await _orderRepository.GetAllOrders();
            var lstSaleResponsibilityCodes = await _customerRepository.GetParamsByParamName(Constants.VALID_PARMS_SALESRESPONSIBILITYCODE);

            if (search == SearchByCustnmOrKeyword.CustNo)
            {
                var res = _orderRepository.GetnoCombineOrderShiptoNo(Convert.ToInt64(searchValue)).Result;
                if (res.Count() > 0)
                {
                    objSummary.ValidationMessage = Constants.MESSAGE_NO_COMBINE_ORDERS;
                    return objSummary;
                }
                else
                {
                    var custOrders = await _customerRepository.GetCustomerOrderByShipToIdAsync(Convert.ToInt64(searchValue));
                    var shiptoCustomerNo = await _customerRepository.GetShipToCustomersById(Convert.ToInt64(searchValue));
                    if (custOrders?.Count() > 0 && shiptoCustomerNo != null && shiptoCustomerNo.ActiveInd == "Y")
                    {
                        CustomerSummaryItem customerSummaryItem = new CustomerSummaryItem()
                        {
                            Number = shiptoCustomerNo.ShipToNo,
                            Name = shiptoCustomerNo.CustNm,
                            Address = shiptoCustomerNo.Addr1,
                            City = shiptoCustomerNo.CityNm,
                            CustomerType = Constants.CUSTOMERTYPE_SHIPTO,
                            SICCode = lstSaleResponsibilityCodes.Where(x => x.ParmCd.ToString() == shiptoCustomerNo.salesRespCd.ToString()).FirstOrDefault()?.ParmDesc,
                            Keyword = shiptoCustomerNo.OldShipToNo,
                            ActiveInd = shiptoCustomerNo.ActiveInd
                        };
                        lstCustomerSummary.Add(customerSummaryItem);
                    }
                    else
                    {
                        objSummary.ValidationMessage = Constants.INACTIVE_CUSTOMER;
                        return objSummary;
                    }
                }

            }
            else if (search == SearchByCustnmOrKeyword.Keyword)
            {
                var res = _orderRepository.GetnoCombineOrderShiptoKeyword(searchValue).Result;
                if (res.Count() > 0)
                {
                    objSummary.ValidationMessage = Constants.MESSAGE_NO_COMBINE_ORDERS;
                    return objSummary;
                }
                else
                {
                    var orderList = await _orderRepository.GetOrdersByKeyword(searchValue, "ALLSTATUS");
                    var shipToCustomers = await _customerRepository.GetCustomersShiptoListAsync(searchValue);

                    if ((shipToCustomers != null && orderList != null) && (shipToCustomers.Count() > 0 && orderList.Count() > 0))
                    {
                        foreach (var item in shipToCustomers)
                        {
                            var orderShip = orderList.Where(x => x.OldShipToNo == item.OldShipToNo);
                            if (item.ActiveInd == "Y" && orderShip.Count() > 0)
                            {
                                CustomerSummaryItem customerSummaryItem = new CustomerSummaryItem()
                                {
                                    Number = item.ShipToNo,
                                    Name = item.CustNm,
                                    Address = item.Addr1,
                                    City = item.CityNm,
                                    CustomerType = Constants.CUSTOMERTYPE_SHIPTO,
                                    SICCode = lstSaleResponsibilityCodes.Where(x => x.ParmCd.ToString() == item.salesRespCd.ToString()).FirstOrDefault()?.ParmDesc,
                                    Keyword = item.OldShipToNo,
                                    ActiveInd = item.ActiveInd
                                };
                                lstCustomerSummary.Add(customerSummaryItem);
                            }
                        }
                    }
                }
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

        public async Task<bool> ExportTransmitOrders(string orderNo, bool isAddOn)
        {
            var parameters = new[] {
                new OracleParameter("in_order_no", OracleDbType.Clob)
                {
                  Direction = ParameterDirection.Input,
                  Value = orderNo
                }
            };
            if (isAddOn)
                await _orderRepository.SendTransmitOrdersAddOnToWins(parameters);
            else
                await _orderRepository.SendTransmitOrdersToWins(parameters);
            await SendOrdersforPricing(orderNo);
            return true;
        }
        public async Task<bool> GetScheduleCSV(string orderNo)
        {
            var parameters = new[] {
                new OracleParameter("in_order_no", OracleDbType.Clob)
                {
                  Direction = ParameterDirection.Input,
                  Value = orderNo
                }
            };

            return await _orderRepository.GetScheduleCSV(parameters);
        }
        public async Task<bool> GetOptimizationCSV(string orderNo)
        {
            var parameters = new[] {
                new OracleParameter("in_order_no", OracleDbType.Clob)
                {
                  Direction = ParameterDirection.Input,
                  Value = orderNo
                }
            };

            return await _orderRepository.GetOptimizationCSV(parameters);
        }
        public async Task<TransmitOrderSummary> GetTransmitOrder(int locNo, string key, int keyvalue, string status, string scheduleDt, TransmitOrderFilterViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            var transmitOrder = new List<TransmitOrderViewModel>();
            var objTransmitOrderSummary = new TransmitOrderSummary();
            List<TlCustOrder> objCustOrderDetail = new List<TlCustOrder>();
            int loadNo = 0;
            int orderNo = 0;
            var transmitDetails = new List<TransmitLoadNo>();
            if (string.IsNullOrEmpty(key))
                return null;
            if (key.ToUpper() == "LOAD")
                loadNo = keyvalue;
            else
            {
                orderNo = keyvalue;
                if (orderNo > 0)
                {
                    var loaddetails = await _orderRepository.GetOrderByOrderNo(orderNo.ToString());
                    loadNo = loaddetails?.LoadNo == null ? 0 : (int)loaddetails?.LoadNo;
                    status = "ALL";
                    scheduleDt = null;
                    if (loadNo == 0)
                        return null;
                }
            }

            if (loadNo > 0 || status != null || scheduleDt != null)
            {
                var orderDetail = await _orderRepository.GetTransmitOrders(loadNo, status, scheduleDt);
                objCustOrderDetail = orderDetail.Where(x => (x.OrderStatusCd == Constants.ORDERSTATUSSCHEDULED || x.OrderStatusCd == Constants.ORDERSTATUSADDON) &&
                x.ShipToNo != null && x.LocNo == locNo).ToList();
            }
            var custAbvNames = _orderRepository.GetCustomerAbvName().Result;
            foreach (TlCustOrder orderDetail in objCustOrderDetail)
            {
                var custShipToDetails = await _orderRepository.GetAltHeaderInfo(orderDetail.ShipToNo);
                var loadDetails = await _orderRepository.GetAIMBOCSFromTlLoad(orderDetail.LoadNo);
                var loadOrderDetails = await _orderRepository.GetAIMBOCSDetails(orderDetail.OrderNo);
                var ordersWithLoadDetails = from a in objCustOrderDetail
                                            join b in loadOrderDetails on a.OrderNo equals b.OrderNo
                                            select a;

                var lstParts = await _orderRepository.GetCustOrderPartInfo(orderDetail.OrderNo);

                //If order has no part or order qty 0 then don't show this order
                bool validPartAvailable = lstParts.Any(x => x.OrderQty > 0);

                if (loadDetails != null && loadDetails.Count() > 0 && ordersWithLoadDetails != null && ordersWithLoadDetails.Count() > 0 && validPartAvailable)
                {
                    var TransmitOrderDetails = (new TransmitLoadNo
                    {
                        LoadNo = (int)orderDetail.LoadNo.GetValueOrDefault(),
                        OrderNo = orderDetail.OrderNo,
                        ///CustNm = custShipToDetails.FirstOrDefault().CustNm,
                        //CityNm = custShipToDetails.FirstOrDefault().CityNm,
                        CustNm = (custAbvNames.Any() ? custAbvNames.Where(y => y.OrderNo == orderDetail.OrderNo).FirstOrDefault()?.CustAbvName : ""),
                        CityNm = orderDetail.ShipToCityNm,
                        ScheduleTime = orderDetail.ScheduleTime == null ? null : DateTime.Parse(orderDetail.ScheduleTime?.ToString("yyyy-MM-dd hh:mm tt")),
                        ScheduleTimeSpan = orderDetail.ScheduleTime == null ? null : orderDetail.ScheduleTime?.ToString("yyyy-MM-dd hh:mm tt"),
                        ScheduleDt = orderDetail.ScheduleDt == null ? null : DateTime.Parse(orderDetail.ScheduleDt?.ToUniversalTime().ToString("dd-MMM-yy 00:00:00")),
                        OrderStatusCd = orderDetail.OrderStatusCd,
                        Pad = orderDetail.PadId,
                        EstimatedPackers = orderDetail.EstimatedPackers,
                        AimbocsProcessing = orderDetail.AimbocsProcessing
                    });
                    transmitDetails.Add(TransmitOrderDetails);
                }
            }

            transmitDetails = transmitDetails.Where(x => filters.Order_No != null && x.OrderNo != null && x.OrderNo.Contains(filters.Order_No) || filters.Order_No == null)
                   .Where(x => filters.Schedule_Dt != null && x.ScheduleDt != null && Convert.ToDateTime(x.ScheduleDt).ToShortDateString() == filters.Schedule_Dt || filters.Schedule_Dt == null)
                   .Where(x => filters.Schedule_Time != null && x.ScheduleTime != null && Convert.ToDateTime(x.ScheduleTime).ToShortDateString() == filters.Schedule_Time || filters.Schedule_Time == null)
                   .Where(x => filters.CustName != null && x.CustNm != null && x.CustNm.Contains(filters.CustName.ToUpper()) || filters.CustName == null)
                   .Where(x => filters.City != null && x.CityNm != null && x.CityNm.Contains(filters.City.ToUpper()) || filters.City == null)
                   .Where(x => filters.Load_No != null && x.LoadNo != null && x.LoadNo == filters.Load_No || filters.Load_No == null)
                   .Where(x => filters.OrderStatus != null && x.OrderStatusCd != null && x.OrderStatusCd == filters.OrderStatus || filters.OrderStatus == null)
                   .Where(x => filters.Pad_Id != null && x.Pad != null && x.Pad == filters.Pad_Id || filters.Pad_Id == null)
                   .Where(x => filters.Estimated_Packers != null && x.EstimatedPackers != null && x.EstimatedPackers == filters.Estimated_Packers || filters.Estimated_Packers == null)
                   .ToList();

            var sort = ConvertTransmitSort(sortColumn);
            var orderByProperty = typeof(TransmitLoadNo).GetProperty(sort);
            var pagedData = PagedList<TransmitLoadNo>.ToSortedList(transmitDetails, sortOrder, x => orderByProperty.GetValue(x));
            pagedData.Select(x =>
            {
                x.OrderInfo = GetOrderInfo(x.OrderNo, "OPEN").Result.ToList();
                return x;
            }).ToList();
            var results = pagedData.GroupBy(
                  p => p.LoadNo, (key, g) => new TransmitOrderViewModel() { LoadNo = key, TransmitLoadNos = g.ToList() }).ToList();

            var pagedDataResult = PagedList<TransmitOrderViewModel>.ToPagedList(results, pageNumber,
            pageSize);

            PagingMetadata pagingMetadata = new PagingMetadata()
            {
                CurrentPage = pagedDataResult.CurrentPage,
                HasNext = pagedDataResult.HasNext,
                HasPrevious = pagedDataResult.HasPrevious,
                PageSize = pagedDataResult.PageSize,
                TotalCount = pagedDataResult.TotalCount,
                TotalPages = pagedDataResult.TotalPages
            };
            objTransmitOrderSummary.pagingMetaData = pagingMetadata;
            objTransmitOrderSummary.transmitOrderModelList = pagedDataResult;
            if (objTransmitOrderSummary.transmitOrderModelList.Count > 0)
                return objTransmitOrderSummary;
            else
                return null;
        }
        public async Task<(bool updateTransmitOrder, bool emptyInputFields, string scheduledOrders, string addOnOrders, string strError)> UpdateTransmitOrder
            (List<TransmitOrderScheduleDataViewModel> transmitOrder)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            bool retTransmitOrder;
            string scheduledOrders = string.Empty;
            string addOnOrders = string.Empty;
            string aimbocsCheck = string.Empty;
            if (transmitOrder != null)
            {
                var editOrderList = new List<TlCustOrder>();

                //CHECK IF AIMBOCS IS RUNNING AND THEN CONTINUE
                var loadNos = transmitOrder.Select(x => x.LoadNo).ToList();
                List<string> invalidLoadSeq = new List<string>();
                List<string> duplicateLoadSeq = new List<string>();
                var lstOrderdetails = await _orderRepository.GetOrdersByLoadNoLst(loadNos);
                var orders = lstOrderdetails.Where(x => x.OrderStatusCd == Constants.ORDERSTATUSSCHEDULED || x.OrderStatusCd == Constants.ORDERSTATUSADDON).Select(y => y.OrderNo).ToList();
                aimbocsCheck = await CheckAimbocsProcessingFlag(orders);

                if (aimbocsCheck != string.Empty)
                    return (false, false, scheduledOrders, addOnOrders, aimbocsCheck);

                var result = await _orderRepository.GetOrdersListAsync();
                foreach (TransmitOrderScheduleDataViewModel editTransmitOrder in transmitOrder)
                {
                    var editTransOrder = result.Where(x => x.LoadNo == editTransmitOrder.LoadNo &&
                    (x.OrderStatusCd == Constants.ORDERSTATUSSCHEDULED || x.OrderStatusCd == Constants.ORDERSTATUSADDON));
                    var scheduledOrder = result.Where(x => x.LoadNo == editTransmitOrder.LoadNo && x.OrderStatusCd == Constants.ORDERSTATUSSCHEDULED);
                    invalidLoadSeq.AddRange(scheduledOrder.Where(x => x.LoadSequence == null || x.LoadSequence == 0).Select(x => x.OrderNo));
                    var duplicateloads = scheduledOrder.GroupBy(x => (x.LoadNo, x.LoadSequence)).Where(x => x.Count() > 1).Select(x => x).ToList();
                    if (duplicateloads.Any())
                    {
                        duplicateLoadSeq.AddRange(duplicateloads.Select(x => x.FirstOrDefault().LoadNo.ToString()).ToList());
                    }

                    foreach (var editOrder in editTransOrder)
                    {
                        if (editOrder.OrderStatusCd.ToUpper() == Constants.ORDERSTATUSSCHEDULED
                        && editTransmitOrder.ScheduleTime != null && editTransmitOrder.ScheduleDt != null)
                        {

                            DateTime? inputScheduleDt = null, existingScheduleDt = null, inputScheduleTime = null, existingScheduleTime = null;
                            if (editTransmitOrder.ScheduleDt != null)
                            {
                                //  var convertedDate = await _convertDate.ConvertToEasternTime(editTransmitOrder.ScheduleDt.Value);
                                inputScheduleDt = DateTime.Parse(editTransmitOrder.ScheduleDt?.ToString("yyyy-MM-dd"));

                            }
                            if (editOrder.ScheduleDt != null)
                            {
                                // var convertedDate = await _convertDate.ConvertToEasternTime(editOrder.ScheduleDt.Value);
                                existingScheduleDt = DateTime.Parse(editOrder.ScheduleDt?.ToString("yyyy-MM-dd"));
                            }
                            if (editTransmitOrder.ScheduleTime != null)
                            {
                                //  var convertedDate = await _convertDate.ConvertToEasternTime(editTransmitOrder.ScheduleTime.Value);
                                inputScheduleTime = DateTime.Parse(editTransmitOrder.ScheduleTime?.ToString("yyyy-MM-dd HH:mm:ss"));
                            }
                            if (editOrder.ScheduleTime != null)
                            {
                                //var convertedDate = await _convertDate.ConvertToEasternTime(editOrder.ScheduleTime.Value);
                                existingScheduleTime = DateTime.Parse(editOrder.ScheduleTime?.ToString("yyyy-MM-dd HH:mm:ss"));
                            }

                            scheduledOrders = scheduledOrders + (editOrder.OrderStatusCd.ToUpper() == Constants.ORDERSTATUSSCHEDULED ? editOrder.OrderNo + "," : string.Empty);

                            editOrder.ScheduleDt = editOrder.ScheduleDt == null ?
                                inputScheduleDt : inputScheduleDt > existingScheduleDt ? inputScheduleDt : existingScheduleDt;
                            editOrder.ScheduleTime = editOrder.ScheduleTime == null ?
                                inputScheduleTime : inputScheduleTime > existingScheduleTime ? inputScheduleTime : existingScheduleTime;
                            editOrder.OrderStatusCd = editTransmitOrder.Operation == Constants.OPERATION_TRANSMIT ? Constants.ORDERSTATUSTRANSMITTED : editOrder.OrderStatusCd;
                            editOrder.PadId = editTransmitOrder.Pad == null ? editOrder.PadId : editTransmitOrder.Pad;
                            editOrder.UpdateUserId = await _userService.GetLoggedOnUserId();
                            editOrder.UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                            editOrderList.Add(editOrder);
                        }
                        else if (editOrder.OrderStatusCd.ToUpper() == Constants.ORDERSTATUSADDON)
                        {
                            editOrder.OrderStatusCd = editTransmitOrder.Operation == Constants.OPERATION_TRANSMIT ? Constants.ORDERSTATUSTRANSMITTED : editOrder.OrderStatusCd;
                            addOnOrders = addOnOrders + editOrder.OrderNo + ",";
                            editOrder.UpdateUserId = await _userService.GetLoggedOnUserId();
                            editOrder.UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                            editOrderList.Add(editOrder);
                        }
                        else if (editTransmitOrder.ScheduleDt == null || editTransmitOrder.ScheduleTime == null)
                        {
                            return (false, true, scheduledOrders, addOnOrders, aimbocsCheck);
                        }
                    }
                }
                if (invalidLoadSeq.Any())
                {
                    var errorMsg = string.Format(Constants.NO_LOAD_SEQ, string.Join(",", invalidLoadSeq.ToArray()));
                    return (false, false, string.Empty, string.Empty, errorMsg);
                }
                if (duplicateLoadSeq.Any())
                {
                    var errorMsg = string.Format(Constants.DUPL_LOAD_SEQ, string.Join(",", duplicateLoadSeq.ToArray()));
                    return (false, false, string.Empty, string.Empty, errorMsg);
                }

                retTransmitOrder = await _orderRepository.UpdateOrderBulk(editOrderList);
                return (retTransmitOrder, false, scheduledOrders.Length > 0 ? scheduledOrders.TrimEnd(scheduledOrders[scheduledOrders.Length - 1]) : String.Empty,
                    addOnOrders.Length > 0 ? addOnOrders.TrimEnd(addOnOrders[addOnOrders.Length - 1]) : String.Empty, aimbocsCheck);
            }
            return (true, false, scheduledOrders, addOnOrders, aimbocsCheck);
        }

        public async Task<bool> SendOrderDetailsToAimbocs(string orderNo)
        {
            var parameters = new[] {
                new OracleParameter("in_order_no", OracleDbType.Clob)
                {
                  Direction = ParameterDirection.Input,
                  Value = orderNo
                }
            };
            return await _orderRepository.SendOrderDetailsTOAimbocs(parameters);
        }

        public async Task<(string message, string file)> SendStockOutReport(string orderNo, bool ondemand = false)
        {
            MailService objMailService = new MailService(_mailSettings);
            StockReport resStockReport = new StockReport();
            var getOrderDetails = await _orderRepository.GetOrderByOrderNo(orderNo);
            if (!string.IsNullOrEmpty(getOrderDetails?.CreditMemoReasonCd))
                return ("Order is either Credit/Debit Memo", null);
            if (!ondemand)
            {
                var stockoutvw = await _orderRepository.ValidateCustforStockout((long)getOrderDetails?.ShipToNo);
                if (!stockoutvw.Any())
                    return ("Customer is not listed for getting Stock out Reports", null);
            }
            var userDetails = await _userEngine.GetUserDetails();
            string userEmail = userDetails?.Email;
            if (ondemand)
            {
                string userId = userDetails?.ValidUserId;
                if (string.IsNullOrEmpty(userId))
                    userId = "BATCH";

                await GetOrderDeatilsinCSV(orderNo, userId);
            }

            if (getOrderDetails != null)
            {
                var CustDetails = await _customerRepository.GetShipToCustomersById((long)getOrderDetails?.ShipToNo);

                string csrEmail = String.Empty;
                if (getOrderDetails != null)
                {
                    if (CustDetails?.CsrInits != null)
                    {
                        var csrDetails = await _orderRepository.GetUserDetailsByCSR(CustDetails.CsrInits);
                        if (csrDetails != null && csrDetails.Count() > 0)
                        {
                            csrEmail = csrDetails.FirstOrDefault().Email;
                        }
                        else
                        {
                            // JIRA TL-17
                            csrEmail = string.Empty;
                            //return (Constants.NO_MAILID_FOUND, null);
                        }
                    }
                    // JIRA TL-17
                    //if (!string.IsNullOrEmpty(userEmail) && !string.IsNullOrEmpty(csrEmail))
                    if (!string.IsNullOrEmpty(userEmail))
                    {
                        resStockReport = await CompileStockoutReport(orderNo);
                        await objMailService.SendEmailAsync(resStockReport, userEmail, csrEmail);
                        var streamDoc = objMailService.GetStockOutHTMLContent(resStockReport);
                        return ("Success", streamDoc);
                    }
                    else
                    {
                        return (Constants.NO_MAILID_FOUND, null);
                    }
                }
            }

            return (string.Empty, null);
        }

        public async Task<bool> SaveBreakOrderSeqDetails(List<BreakOrderRearrangedSeqViewModel> breakOrderSeq)
        {
            bool retValue = false;
            List<TlBreakOrderSequence> lstBreakOrderDetails = new List<TlBreakOrderSequence>();
            var breakOrderDetails = await _orderRepository.GetBreakOrderDetails(breakOrderSeq.Select(x => x.OrderNo).FirstOrDefault());
            var userId = _userService.GetLoggedOnUserId().Result;
            if (breakOrderDetails.Count() == 0)
            {
                foreach (var breakOrderSequence in breakOrderSeq)
                {
                    var result = _mapper.Map<TlBreakOrderSequence>(breakOrderSequence);
                    result.UserId = userId;
                    result.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                    lstBreakOrderDetails.Add(result);
                }
                retValue = await _orderRepository.SaveBreakOrderRearrangedSeqDetails(lstBreakOrderDetails);
            }
            else
            {
                foreach (var breakOrderSequence in breakOrderSeq)
                {
                    var result = _mapper.Map<TlBreakOrderSequence>(breakOrderSequence);
                    result.UpdateUserId = userId;
                    result.UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                    result.SequenceId = breakOrderDetails.Where(x => x.OrderNo == breakOrderSequence.OrderNo && x.Category == breakOrderSequence.Category).Select(x => x.SequenceId).FirstOrDefault();
                    lstBreakOrderDetails.Add(result);
                }
                retValue = await _orderRepository.UpdateBreakOrderSeq(lstBreakOrderDetails);
            }
            return retValue;
        }
        public async Task<ScheduleLTLOrderSummary> GetScheduleLTLOrders(ScheduleLTLFilterViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            ScheduleLTLOrderSummary scheduleLTLOrderSummary = new ScheduleLTLOrderSummary();
            List<ScheduleLTLOrderViewModel> lstScheduleLTLOrderViewModel = new List<ScheduleLTLOrderViewModel>();
            var ScheduleDetails = await _orderRepository.GetScheduleLTLOrders(Constants.ROUTINGDESC_LTL, Constants.ROUTINGDESC_OCEANFREIGHT, Constants.ROUTINGDESC_CUSTOMERPICKUP, Constants.ROUTINGDESC_AIRFREIGHT, Constants.ORDERSTATUSRELEASED);

            if (ScheduleDetails.Count() != 0)
            {
                foreach (var ScheduleDetail in ScheduleDetails)
                {
                    ScheduleLTLOrderViewModel scheduleLTLOrderViewModel = new ScheduleLTLOrderViewModel();
                    var AIMBOCSDetails = await _orderRepository.GetAIMBOCSDetails(ScheduleDetail.OrderNo);
                    var orderDetails = await _orderRepository.GetOrderByOrderNo(ScheduleDetail.OrderNo);
                    scheduleLTLOrderViewModel = _mapper.Map<ScheduleLTLOrderViewModel>(orderDetails);
                    foreach (var AIMBOCSDetail in AIMBOCSDetails)
                        scheduleLTLOrderViewModel = _mapper.Map<ScheduleLTLOrderViewModel>(AIMBOCSDetail);
                    scheduleLTLOrderViewModel.ESTPCK = 0;
                    scheduleLTLOrderViewModel.HAZMATWgt = 0;
                    lstScheduleLTLOrderViewModel.Add(scheduleLTLOrderViewModel);
                }
                if (filters.order_No != null)
                {
                    lstScheduleLTLOrderViewModel = lstScheduleLTLOrderViewModel.Where(x => filters.order_No != null && x.OrderNo != null && x.OrderNo.Contains(filters.order_No) || filters.order_No == null).ToList();
                }
                var orderByProperty = typeof(ScheduleLTLOrderViewModel).GetProperty(sortColumn);
                var pagedData = PagedList<ScheduleLTLOrderViewModel>.ToPagedList(lstScheduleLTLOrderViewModel, pageNumber,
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
                scheduleLTLOrderSummary.scheduleLTLDetailsList = pagedData;
                scheduleLTLOrderSummary.pagingMetaData = pagingMetadata;
                return scheduleLTLOrderSummary;
            }
            return null;
        }

        public async Task<bool> UpdateScheduleLTLDt(List<ScheduleLTLUpdateSchDtViewModel> scheduleLTLOrderViewModel)
        {
            var res = false;
            List<TlCustOrder> lstOrderDetails = new List<TlCustOrder>();
            if (scheduleLTLOrderViewModel != null)
            {
                foreach (var scheduleLTLOrder in scheduleLTLOrderViewModel)
                {
                    var result = await _orderRepository.GetOrderByOrderNo(scheduleLTLOrder.OrderNo);
                    if (result != null)
                    {
                        result.ScheduleDt = scheduleLTLOrderViewModel.Where(x => x.OrderNo == scheduleLTLOrder.OrderNo).Select(x => x.ScheduleDt).FirstOrDefault();
                        result.OrderStatusCd = Constants.ORDERSTATUSSCHEDULED;
                        if (result.LoadSequence == 0)
                        {
                            result.LoadSequence = 1;
                        }
                        lstOrderDetails.Add(result);
                    }
                }
                res = await _orderRepository.UpdateOrdersList(lstOrderDetails);
                if (res)//Call the P_TL_GET_SCHEDULE_CSV stored procedure when change the status to Scheduled
                {
                    var order_no = String.Join(",", lstOrderDetails.Select(p => p.OrderNo));
                    await GetScheduleCSV(order_no);
                }
                return res;
            }
            return res;
        }

        public async Task<List<string>> GetBuilLoadModes()
        {
            List<string> shipResult = new List<string>();
            var validParmList = await _orderRepository.GetValidParmsList();
            shipResult = validParmList.Where(o => o.ParmNm == Constants.VALID_PARMS_BUILDLOAD_MODE).Select(o => o.ParmCd).ToList();
            return shipResult;
        }


        public async Task<BuildLoadSummary> GetOrderListForBuldLoad(string orderNo, BuildLoadSorting filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            var buildLoad = new BuildLoadViewModel();
            var buildLoadListSummary = new BuildLoadSummary();
            List<TlCustOrder> objCustOrderDetail = new List<TlCustOrder>();
            List<TlLoad> objLoadDetail = new List<TlLoad>();
            List<BuildLoadSorting> oLoad = new List<BuildLoadSorting>();
            var validParmList = await _orderRepository.GetValidParmsList();
            var shipResult = validParmList.Where(o => o.ParmNm == Constants.VALID_PARMS_SHIPVIA).Select(o => o.ParmDesc).FirstOrDefault();

            var orderDetail = await _orderRepository.GetOrderListBasedOnStatusForBuildLoad(orderNo, "TRUCKLOAD", "LTL");
            objCustOrderDetail = orderDetail.ToList();

            var filterdTruckload = objCustOrderDetail.Where(x => x.OrderStatusCd == Constants.ORDERSTATUSOPTIMIZED && x.RoutingDesc == "TRUCKLOAD").ToList();
            var filterdLTL = objCustOrderDetail.Where(x => (x.OrderStatusCd == Constants.ORDERSTATUSNEW || x.OrderStatusCd == Constants.ORDERSTATUSHOLD
            || x.OrderStatusCd == Constants.ORDERSTATUSRELEASED) && x.RoutingDesc == "LTL").ToList();
            if (orderDetail.Count() > 0)
            {

                foreach (TlCustOrder orderDetails in filterdTruckload)
                {
                    var lstParts = await _orderRepository.GetCustOrderPartInfo(orderDetails.OrderNo);
                    //If order has no part or order qty 0 then don't show this order
                    bool validPartAvailable = lstParts.Any(x => x.OrderQty > 0);
                    if (validPartAvailable)
                    {
                        var loadDetails = await _orderRepository.GetAIMBOCSFromTlLoad(orderDetails.LoadNo);
                        var loadOrderDetails = await _orderRepository.GetAIMBOCSDetails(orderDetails.OrderNo);
                        var ordersWithTruckLoadRoute = from a in filterdTruckload
                                                       join b in loadOrderDetails on a.OrderNo equals b.OrderNo
                                                       where a.RoutingDesc == Constants.ROUTINGDESC_TRUCKLOAD
                                                       select a;
                        if (loadDetails != null && loadDetails.Count() > 0 && ordersWithTruckLoadRoute != null && ordersWithTruckLoadRoute.Count() > 0)
                        {
                            var custShipToDetails = await _orderRepository.GetAltHeaderInfo(orderDetails.ShipToNo);

                            var result = (new BuildLoadSorting
                            {
                                OrderNo = orderDetails.OrderNo,
                                Mode = "TL",
                                ShiptoAddress = custShipToDetails.FirstOrDefault().CityNm + "," + custShipToDetails.FirstOrDefault().StateCd,
                                PackersEstimated = orderDetails.EstimatedPackers,
                                OrderPalletQty = orderDetails.OrderPalletQty,
                                OrderWeight = orderDetails.OrderWgt,
                                ShedulePackDt = orderDetails.ScheduleDt,
                                Sequence = 1,
                                AimbocsProcessing = orderDetails.AimbocsProcessing,
                                CustKeyword = custShipToDetails.FirstOrDefault().OldShipToNo

                            });
                            oLoad.Add(result);
                        }
                    }
                }
                foreach (TlCustOrder orderDetails in filterdLTL)
                {
                    var lstParts = await _orderRepository.GetCustOrderPartInfo(orderDetails.OrderNo);
                    //If order has no part or order qty 0 then don't show this order
                    bool validPartAvailable = lstParts.Any(x => x.OrderQty > 0);
                    if (validPartAvailable)
                    {
                        var loadDetails = await _orderRepository.GetAIMBOCSFromTlLoad(orderDetails.LoadNo);
                        var loadOrderDetails = await _orderRepository.GetAIMBOCSDetails(orderDetails.OrderNo);
                        var ordersWithTruckLoadRoute = from a in filterdLTL
                                                       join b in loadOrderDetails on a.OrderNo equals b.OrderNo
                                                       where a.RoutingDesc == Constants.ROUTINGDESC_LTL
                                                       select a;
                        if (loadDetails != null && loadDetails.Count() > 0 && ordersWithTruckLoadRoute != null && ordersWithTruckLoadRoute.Count() > 0)
                        {
                            var custShipToDetails = await _orderRepository.GetAltHeaderInfo(orderDetails.ShipToNo);
                            if (custShipToDetails.Count() > 0)
                            {
                                var result = (new BuildLoadSorting
                                {
                                    OrderNo = orderDetails.OrderNo,
                                    Mode = "LTL",
                                    ShiptoAddress = custShipToDetails?.FirstOrDefault().CityNm + "," + custShipToDetails?.FirstOrDefault().StateCd,
                                    PackersEstimated = orderDetails.EstimatedPackers,
                                    OrderPalletQty = orderDetails.OrderPalletQty,
                                    OrderWeight = orderDetails.OrderWgt,
                                    ShedulePackDt = orderDetails.ScheduleDt,
                                    Sequence = 1,
                                    AimbocsProcessing = orderDetails.AimbocsProcessing,
                                    CustKeyword = custShipToDetails.FirstOrDefault().OldShipToNo

                                });
                                oLoad.Add(result);
                            }
                            else
                            {
                                var result = (new BuildLoadSorting
                                {
                                    OrderNo = orderDetails.OrderNo,
                                    Mode = "LTL",
                                    PackersEstimated = orderDetails.EstimatedPackers,
                                    OrderPalletQty = orderDetails.OrderPalletQty,
                                    OrderWeight = orderDetails.OrderWgt,
                                    Sequence = 1,
                                    AimbocsProcessing = orderDetails.AimbocsProcessing

                                });
                                oLoad.Add(result);
                            }
                        }
                    }
                }
                if (filters.OrderNo != null || filters.ShiptoAddress != null || filters.Mode != null || filters.OrderPalletQty != null || filters.OrderWeight != null || filters.PackersEstimated != null)
                {
                    oLoad = oLoad.Where(x => filters.OrderNo != null && x.OrderNo != null && x.OrderNo.Contains(filters.OrderNo) || filters.OrderNo == null)
                        .Where(x => filters.ShiptoAddress != null && x.ShiptoAddress != null && x.ShiptoAddress.Contains(filters.ShiptoAddress) || filters.ShiptoAddress == null)
                        .Where(x => filters.Mode != null && x.Mode != null && x.Mode.Contains(filters.Mode) || filters.Mode == null)
                        .Where(x => filters.OrderPalletQty != null && x.OrderPalletQty != null && x.OrderPalletQty == filters.OrderPalletQty || filters.OrderPalletQty == null)
                        .Where(x => filters.OrderWeight != null && x.OrderWeight != null && x.OrderWeight == filters.OrderWeight || filters.OrderWeight == null)
                        .Where(x => filters.PackersEstimated != null && x.PackersEstimated != null && x.PackersEstimated == filters.PackersEstimated || filters.PackersEstimated == null)
                        .ToList();
                }


                var orderByProperty = typeof(BuildLoadSorting).GetProperty(sortColumn);
                var pagedData = PagedList<BuildLoadSorting>.ToPagedList(oLoad, pageNumber,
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
                buildLoadListSummary.buildLoadListview = pagedData;
                buildLoadListSummary.pagingMetaDataForBuildLoad = pagingMetadata;

                return buildLoadListSummary;
            }

            return null;
        }

        string _sequenceName, _orderNo, _orderStatus;
        List<string> _partNo = new List<string>();
        List<PartDetails> _envelopPart = new List<PartDetails>();
        int _maxAllowedPallet, _totPallet;
        List<PalletList> _allPalletList = new List<PalletList>();
        int _totWeight, _maxAllowedWeight;
        int _totFullPallet = 0, _totSundryPallet = 0, _totLamiPallet = 0, _totTempPallet = 0, _totEnvelopePallet = 0, _totCCPallet = 0, _totArgPallet = 0, _lineNo = 0, _totalOrderPallet = 0;

        public List<BreakOrderSeqPreviewViewModel> CalculatePallet(List<PalletList> palletlst)
        {
            List<BreakOrderSeqPreviewViewModel> breakOrderPreview = new List<BreakOrderSeqPreviewViewModel>();

            foreach (var item in palletlst)
            {
                if (item.weight <= _maxAllowedWeight)
                {
                    _sequenceName = item.SeqDesc;
                    BreakOrderSeqPreviewViewModel availableOrder = breakOrderPreview.Where(x => x.TotalPallets < _maxAllowedPallet && (x.TotalWgt + item.weight) <= _maxAllowedWeight).FirstOrDefault();
                    bool newOrder = false;
                    if (availableOrder != null)
                    {
                        availableOrder.TotalPallets += 1;
                        availableOrder.TotalWgt += item.weight;
                    }
                    else
                    {

                        newOrder = true;
                        availableOrder = new BreakOrderSeqPreviewViewModel();
                        availableOrder.TotalPallets = 1;
                        availableOrder.TotalWgt = item.weight;
                        availableOrder.MaxPallet = _maxAllowedPallet;
                        availableOrder.MaxWgt = _maxAllowedWeight;
                        availableOrder.TotalFullPalletPallets = _totFullPallet;
                        availableOrder.TotalSundryPallet = _totSundryPallet;
                        availableOrder.TotalTempRepackKPallets = _totTempPallet;
                        availableOrder.TotalLamiPallets = _totLamiPallet;
                        availableOrder.TotalEN_Pallets = _totEnvelopePallet;
                        availableOrder.TotalCC_Pallets = _totCCPallet;
                        availableOrder.TotalAGBULK = _totArgPallet;
                        availableOrder.OrderStatus = _orderStatus;
                        availableOrder.OrderNo = !breakOrderPreview.Any() ? _orderNo : Constants.NEW_ORDER;
                    }
                    availableOrder.Containers.Add(item.ContainerName);
                    switch (_sequenceName)
                    {
                        case Constants.VALID_PARMS_FULLPALLETS:
                            availableOrder.FullPalletPallets += 1;
                            break;
                        case Constants.VALID_PARMS_SUNDRYPALLETS:
                            availableOrder.SundryPallet += 1;
                            break;
                        case Constants.VALID_PARMS_TEMPPALLETS:
                            availableOrder.TempRepackKPallets += 1;
                            break;
                        case Constants.VALID_PARMS_LAMIPALLETS:
                            availableOrder.LamiPallets += 1;
                            break;
                        case Constants.VALID_PARMS_ENVELOPEPALLETS:
                            availableOrder.EN_Pallets += 1;
                            break;
                        case Constants.VALID_PARMS_CCARTONPALLETS:
                            availableOrder.CC_Pallets += 1;
                            break;
                        case Constants.VALID_PARMS_AGBULK:
                            availableOrder.AGBULK += 1;
                            break;
                    }
                    if (newOrder)
                    {
                        breakOrderPreview.Add(availableOrder);
                    }
                }
            }
            return breakOrderPreview;
        }
        public string GetSeqDesc(string containerNo)
        {
            return containerNo.Contains(Constants.FULLPALLETS_INIT) ? Constants.VALID_PARMS_FULLPALLETS : containerNo.Contains(Constants.SUNDRYPALLETS_INIT) ? Constants.VALID_PARMS_SUNDRYPALLETS :
                  containerNo.Contains(Constants.TEMPPALLETS_INIT) ? Constants.VALID_PARMS_TEMPPALLETS : containerNo.Contains(Constants.LAMIPALLETS_INIT) ? Constants.VALID_PARMS_LAMIPALLETS :
                  containerNo.Contains(Constants.ENVELOPEPALLETS_INIT) ? Constants.VALID_PARMS_ENVELOPEPALLETS : containerNo.Contains(Constants.CCARTONPALLETS_INIT) ? Constants.VALID_PARMS_CCARTONPALLETS :
                  Constants.VALID_PARMS_AGBULK;
        }
        public void GetTotPallet(dynamic sequence)
        {
            foreach (var seq in sequence)
            {
                if (seq.SequenceDesc == Constants.VALID_PARMS_FULLPALLETS)
                    _totFullPallet = _allPalletList.Where(p => p.ContainerName.Contains(Constants.FULLPALLETS_INIT)).Select(x => new { x.ContainerName, x.weight }).Distinct().Count();
                else if (seq.SequenceDesc == Constants.VALID_PARMS_SUNDRYPALLETS)
                    _totSundryPallet = _allPalletList.Where(p => p.ContainerName.Contains(Constants.SUNDRYPALLETS_INIT)).Select(x => new { x.ContainerName, x.weight }).Distinct().Count();
                else if (seq.SequenceDesc == Constants.VALID_PARMS_TEMPPALLETS)
                    _totTempPallet = _allPalletList.Where(p => p.ContainerName.Contains(Constants.TEMPPALLETS_INIT)).Select(x => new { x.ContainerName, x.weight }).Distinct().Count();
                else if (seq.SequenceDesc == Constants.VALID_PARMS_LAMIPALLETS)
                    _totLamiPallet = _allPalletList.Where(p => p.ContainerName.Contains(Constants.LAMIPALLETS_INIT)).Select(x => new { x.ContainerName, x.weight }).Distinct().Count();
                else if (seq.SequenceDesc == Constants.VALID_PARMS_ENVELOPEPALLETS)
                    _totEnvelopePallet = _allPalletList.Where(p => p.ContainerName.Contains(Constants.ENVELOPEPALLETS_INIT)).Select(x => new { x.ContainerName, x.weight }).Distinct().Count();
                else if (seq.SequenceDesc == Constants.VALID_PARMS_CCARTONPALLETS)
                    _totCCPallet = _allPalletList.Where(p => p.ContainerName.Contains(Constants.CCARTONPALLETS_INIT)).Select(x => new { x.ContainerName, x.weight }).Distinct().Count();
                else if (seq.SequenceDesc == Constants.VALID_PARMS_AGBULK)
                    _totArgPallet = _allPalletList.Where(p => p.ContainerName.Contains(Constants.AGBULK_INIT)).Select(x => new { x.ContainerName, x.weight }).Distinct().Count();


            }
        }



        public TlCustOrderPart InsertOrderPart(string orderNo, string partNo, short orderQty, TlCustOrderPart oldPart)
        {
            //var partPalletDetails = _orderRepository.GetPartPalletsByOrderNo(_orderNo).Result.Where(x => x.PartNo == partNo).ToList().FirstOrDefault();
            var partDetails = _orderRepository.GetMasterPartById(partNo).Result.FirstOrDefault();
            TlCustOrderPart part = new TlCustOrderPart();
            part.OrderNo = orderNo;
            part.OrigPartNo = partNo;
            part.ArgPartNo = partNo;
            part.ExtraLineNo = 0;
            part.CommentInd = "N";
            part.ItemPoNo = oldPart.ItemPoNo;
            part.TotShipQty = 0;
            part.CreditQty = 0;
            part.LineCreditInd = oldPart.LineCreditInd;
            part.AddOnPartInd = "N";

            part.PartUidNo = partDetails.PartUidNo;
            part.ItemPoNo = part.ItemPoNo;
            part.PartNo = partNo;
            part.LineNo = (short)_lineNo;
            part.OrderQty = Convert.ToInt16(orderQty);
            part.OrigOrderQty = part.OrderQty;
            part.ReleaseQty = part.OrderQty;
            part.PartDesc = partDetails.PartDesc;
            part.UomCd = "EA";
            part.LineOfBusinessCd = "ARG";
            part.PriceNo = oldPart.PriceNo;
            part.PriceCd = oldPart.PriceCd;
            part.SpaPriceEffDt = oldPart.SpaPriceEffDt;
            part.SpaRejObsInd = oldPart.SpaRejObsInd;
            part.VolBreakQty = oldPart.VolBreakQty;
            part.ItemDestCd = oldPart.ItemDestCd;
            part.ItemCustDestCd = oldPart.ItemCustDestCd;
            part.ItemProgramId = oldPart.ItemProgramId;
            part.ItemProgramOrderId = oldPart.ItemProgramOrderId;
            part.RejObsCd = oldPart.RejObsCd;
            part.RejObsPct = oldPart.RejObsPct;
            part.RejObsUnitAmt = 0;
            part.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
            part.UserId = _userService.GetLoggedOnUserId().Result;
            //US/CAN VERSIONS - 
            part.CanPartUidNo = oldPart.CanPartUidNo;
            part.CanArgPartNo = oldPart.CanArgPartNo;
            return part;

        }

        private List<PartDetails> GetAllPartNo(List<string> containerName)
        {
            return _allPalletList.Where(x => containerName.Contains(x.ContainerName)).Select(x => new PartDetails()
            {
                PartNo = x.PartNo,
                Quantity = x.OrderQty
            }).ToList();
        }
        public async Task<List<BreakOrderSeqPreviewViewModel>> GetBreakOrderPreview(string orderNo, int loadMaxPallet, int loadMaxWeight)
        {
            _orderNo = orderNo;
            if (orderNo != null)
            {
                var sequence = await _orderRepository.GetBreakOrderSequence(orderNo);
                if (sequence.Count() == 0)
                {
                    var validParmList = await _orderRepository.GetValidParmsList();
                    var validParmSeq = validParmList.Where(o => o.ParmNm == Constants.BREAK_ORDER_SEQUENCE).Select(x => new BreakOrderSequenceViewModel() { SequenceDesc = x.ParmDesc, SequenceCD = int.Parse(x.ParmCd) }); // Check the conversion.
                    sequence = _mapper.Map<IEnumerable<TlBreakOrderSequence>>(validParmSeq);
                }
                var sequenceItems = sequence.Select(p => new { SequenceCD = p.BreakOrderSequence, SequenceDesc = p.Category }).OrderBy(x => x.SequenceCD);
                var orderDetails = await _orderRepository.GetOrderByOrderNo(orderNo);
                _orderStatus = orderDetails.OrderStatusCd;

                var partPalletDetails = await _orderRepository.GetPartPalletsByOrderNo(orderNo);
                var fullPalletParts = partPalletDetails.Where(x => x.ContainerNo.Contains(Constants.FULLPALLETS_INIT)).Select(x => x.PartNo.Replace(" ", "")).ToList();
                var envelopPartDetail = partPalletDetails.Where(x => x.ContainerNo.Contains(Constants.FULLPALLETS_INIT)).Select(x => new PartDetails()
                {
                    PartNo = x.PartNo,
                    Quantity = x.OrderQty
                }).ToList();
                var envelopParts = await _orderRepository.GetEnvelopPartFromMaster(fullPalletParts);
                if (envelopParts.Any())
                {
                    _envelopPart.AddRange(envelopPartDetail.Where(y => envelopParts.Select(x => x.ArgPartNo).ToList().Contains(y.PartNo)));
                    var envelopPart = envelopParts.Select(x => x.ArgPartNo.Replace(" ", "")).ToList();
                    //Remove envelop parts
                    partPalletDetails = partPalletDetails.Where(x => !envelopPart.Contains(x.PartNo.Replace(" ", "")));
                }
                var TotalPalletWgt = partPalletDetails.Sum(p => p.PartWgt);
                _totPallet = partPalletDetails.Select(p => new { p.ContainerNo }).Distinct().Count();
                _maxAllowedPallet = loadMaxPallet;
                _maxAllowedWeight = loadMaxWeight;
                _allPalletList = partPalletDetails.
                             Select(p => new PalletList
                             {
                                 ContainerName = p.ContainerNo,
                                 weight = (int)p.PartWgt,
                                 SeqDesc = GetSeqDesc(p.ContainerNo)
                             }).Distinct().OrderBy(x => x.ContainerName).ToList();
                _allPalletList = _allPalletList.GroupBy(x => (x.weight, x.ContainerName)).Select(x => x.FirstOrDefault()).ToList();
                GetTotPallet(sequenceItems);
                List<PalletList> allPalletList = new List<PalletList>();
                foreach (var seq in sequenceItems)
                {
                    char seqContain = Char.MinValue;
                    if (seq.SequenceDesc == Constants.VALID_PARMS_FULLPALLETS)
                    {
                        _sequenceName = Constants.VALID_PARMS_FULLPALLETS;
                        seqContain = Constants.FULLPALLETS_INIT;
                    }
                    else if (seq.SequenceDesc == Constants.VALID_PARMS_SUNDRYPALLETS)
                    {
                        _sequenceName = Constants.VALID_PARMS_SUNDRYPALLETS;
                        seqContain = Constants.SUNDRYPALLETS_INIT;
                    }
                    else if (seq.SequenceDesc == Constants.VALID_PARMS_TEMPPALLETS)
                    {
                        _sequenceName = Constants.VALID_PARMS_TEMPPALLETS;
                        seqContain = Constants.TEMPPALLETS_INIT;
                    }
                    else if (seq.SequenceDesc == Constants.VALID_PARMS_LAMIPALLETS)
                    {
                        _sequenceName = Constants.VALID_PARMS_LAMIPALLETS;
                        seqContain = Constants.LAMIPALLETS_INIT;
                    }
                    else if (seq.SequenceDesc == Constants.VALID_PARMS_ENVELOPEPALLETS)
                    {
                        _sequenceName = Constants.VALID_PARMS_ENVELOPEPALLETS;
                        seqContain = Constants.ENVELOPEPALLETS_INIT;
                    }
                    else if (seq.SequenceDesc == Constants.VALID_PARMS_CCARTONPALLETS)
                    {
                        _sequenceName = Constants.VALID_PARMS_CCARTONPALLETS;
                        seqContain = Constants.CCARTONPALLETS_INIT;
                    }
                    else if (seq.SequenceDesc == Constants.VALID_PARMS_AGBULK)
                    {
                        _sequenceName = Constants.VALID_PARMS_AGBULK;
                        seqContain = Constants.AGBULK_INIT;
                    }

                    var palletLists = partPalletDetails.Where(p => p.ContainerNo.Contains(seqContain))
                         .Select(p => new PalletList { ContainerName = p.ContainerNo, weight = (int)p.PartWgt, SeqDesc = _sequenceName }).
                        Distinct().OrderBy(x => x.ContainerName).ToList();
                    allPalletList.AddRange(palletLists.GroupBy(x => (x.weight, x.ContainerName)).Select(x => x.FirstOrDefault()).ToList());
                }
                return CalculatePallet(allPalletList);
            }

            return null;
        }
        private bool CalculatePalletAndWgt(char PalletName, int palletCount)
        {
            return false;
        }
        private async Task<bool> ReCalculatePalletAndWgt(List<BreakOrderEditViewModel> breakOrders)
        {
            string orderNo = breakOrders.Where(x => x.OrderNo != Constants.NEW_ORDER).FirstOrDefault().OrderNo;

            var previewItems = await GetBreakOrderPreview(orderNo, _maxAllowedPallet, _maxAllowedWeight);
            var partPalletDetails = await _orderRepository.GetPartPalletsByOrderNo(orderNo);
            _allPalletList = partPalletDetails.
                            Select(p => new PalletList
                            {
                                ContainerName = p.ContainerNo,
                                weight = (int)p.PartWgt,
                                PartNo = p.PartNo,
                                SeqDesc = GetSeqDesc(p.ContainerNo),
                                OrderQty = p.OrderQty
                            }).Distinct().OrderBy(x => x.ContainerName).ToList();
            bool palletNotMatched = false;
            foreach (var item in breakOrders)
            {
                item.PartDetails = new List<PartDetails>();
                int palletQty = 0;
                var prevItem = previewItems.FirstOrDefault();
                if (prevItem.FullPalletPallets != item.FullPalletPallets)
                {
                    palletNotMatched = true;
                }
                if (prevItem.SundryPallet != item.SundryPallet)
                {
                    palletNotMatched = true;
                }
                if (prevItem.LamiPallets != item.LamiPallets)
                {
                    palletNotMatched = true;
                }
                if (prevItem.TempRepackKPallets != item.TempRepackKPallets)
                {
                    palletNotMatched = true;
                }
                palletQty = Convert.ToInt32(item.FullPalletPallets) + Convert.ToInt32(item.SundryPallet) + Convert.ToInt32(item.LamiPallets) +
                     Convert.ToInt32(item.TempRepackKPallets);
                if (palletQty > _maxAllowedPallet || item.TotalWgt > _maxAllowedWeight || palletNotMatched)
                    return false;
                if (!palletNotMatched && item.TotalWgt == prevItem.TotalWgt)
                    item.PartDetails.AddRange(GetAllPartNo(prevItem.Containers));
                previewItems.Remove(prevItem);
            }

            return true;
        }
        public async Task<(bool result, string lstOrderNosCreated)> UpdateBreakOrders(List<BreakOrderEditViewModel> breakOrders, int loadMaxPallet, int loadMaxWeight)
        {
            _maxAllowedPallet = loadMaxPallet;
            _maxAllowedWeight = loadMaxWeight;
            var validation = ReCalculatePalletAndWgt(breakOrders).Result;
            if (validation)
            {
                List<TlCustOrderPart> lstPart = new List<TlCustOrderPart>();
                List<OrderCommentsViewModel> lstCmnts = new List<OrderCommentsViewModel>();
                OrderCommentsViewModel cmntObj = new OrderCommentsViewModel();
                List<TlCustOrderCmnt> lstPartCmnts = new List<TlCustOrderCmnt>();
                OrderAltHeaderViewModel objOrderAltHeader = new OrderAltHeaderViewModel();
                List<string> lstOrderNos = new List<string>();

                var parentOrder = breakOrders.Where(x => x.OrderNo != Constants.NEW_ORDER).FirstOrDefault();
                _orderNo = parentOrder.OrderNo;
                var part = await _orderRepository.GetCustOrderPartInfo(_orderNo);
                //Need line comments to be copied
                var cmnts = await _orderRepository.GetOrderLinesInfoFromCmnt(_orderNo);
                var orderCmnts = cmnts.Where(x => x.LineNo == 99999).ToList();
                var lineCmnts = cmnts.Where(x => x.LineNo != 99999).Select(y => y);
                if (cmnts.Any())
                {
                    foreach (var item in cmnts)
                    {
                        cmntObj = _mapper.Map<OrderCommentsViewModel>(item);
                        cmntObj.isAdded = false;
                        cmntObj.PartNo = part.Where(x => x.LineNo == cmntObj.LineNo).Select(y => y.PartNo).FirstOrDefault();
                        lstCmnts.Add(cmntObj);
                    }
                }
                //NILA - BREAK ORDER - To create Stockout order
                var lstAllCmnts = lstCmnts;

                //Need to delete parent order parts via stored procedure
                var parameters = new[] {
                new OracleParameter("in_order_no", OracleDbType.Varchar2)
                {
                  Direction = ParameterDirection.Input,
                  Value = _orderNo
                } };
                await _orderRepository.DeleteOrderPart(parameters);
                var orderDetails = await _orderRepository.GetOrderByOrderNo(_orderNo);
                //Add part for parent order
                parentOrder.PartDetails.AddRange(_envelopPart);
                foreach (var item in parentOrder.PartDetails)
                {
                    short quantity = Convert.ToInt16(item.Quantity);
                    if (!lstPart.Any(x => x.PartNo == item.PartNo))
                    {
                        _lineNo += 1;
                        lstPart.Add(InsertOrderPart(_orderNo, item.PartNo, quantity, part.FirstOrDefault()));
                    }
                    else
                    {
                        lstPart.Where(x => x.PartNo == item.PartNo).ToList().ForEach(x =>
                        {
                            x.OrderQty += quantity;
                            x.ReleaseQty += quantity;
                            x.OrigOrderQty += quantity;
                        });
                    }
                }
                await _orderRepository.SaveOrderPart(lstPart);

                //NILA BREAK ORDER - RETAIN ORIG_ORDER_QTY OF PARTS - 2 Jun 2025
                //Save the order parts in a new list to check if there are any stockout parts
                List<TlCustOrderPart> lstNewParts = new List<TlCustOrderPart>();
                lstNewParts.AddRange(lstPart);

                //SAVE ORDER LINE COMMENTS
                if (lstCmnts.Any() && lstPart.Any())
                {
                    foreach (var obj in lstCmnts.ToList())
                    {
                        TlCustOrderCmnt objCmn = new TlCustOrderCmnt();
                        var partFound = lstPart.Where(y => y.PartNo == obj.PartNo);
                        if (partFound.Any())
                        {
                            obj.LineNo = lstPart.Where(x => x.PartNo == obj.PartNo).Select(y => y.LineNo).FirstOrDefault();
                            obj.OrderNo = lstPart.Select(x => x.OrderNo).FirstOrDefault();
                            int extrline = await _orderRepository.GetMaxCustOrderCmntEtxtraLineNo(obj.OrderNo, (int)obj.LineNo);
                            var existingLinCmnt = lstPartCmnts.Where(x => x.LineNo == obj.LineNo).Select(y => y.ExtraLineNo);
                            if (existingLinCmnt.Any())
                                obj.ExtraLineNo = existingLinCmnt.Max() + 1;
                            else
                                obj.ExtraLineNo = extrline + 1;

                            obj.isAdded = true;
                            objCmn = _mapper.Map<TlCustOrderCmnt>(obj);
                            //_mapper.Map(obj, objCmn);
                            lstPartCmnts.Add(objCmn);
                            lstCmnts.Remove(obj);
                        }
                    }
                }
                await _orderRepository.SaveOrderComnts(lstPartCmnts);

                lstPart.Clear();
                lstPartCmnts.Clear();
                _lineNo = 0;

                // Create break order
                foreach (var item in breakOrders.Where(x => x.OrderNo == Constants.NEW_ORDER))
                {

                    //var altRes = await _orderRepository.GetAltHeaderInfo(orderDetails.ShipToNo);
                    objOrderAltHeader = _mapper.Map<OrderAltHeaderViewModel>(orderDetails);
                    objOrderAltHeader.CustomerName = orderDetails.ShipToCustNm;
                    var retValue = SaveOrderDetails(objOrderAltHeader);
                    string newOrderNo = retValue.Result.OrderNo.ToString();
                    lstOrderNos.Add(newOrderNo);

                    //Create partItem
                    foreach (var childItem in item.PartDetails)
                    {
                        short quantity = Convert.ToInt16(childItem.Quantity);
                        if (!lstPart.Any(x => x.PartNo == childItem.PartNo))
                        {
                            _lineNo += 1;
                            lstPart.Add(InsertOrderPart(newOrderNo, childItem.PartNo, quantity, part.FirstOrDefault()));
                        }
                        else
                        {
                            lstPart.Where(x => x.PartNo == childItem.PartNo).ToList().ForEach(x =>
                            {
                                x.OrderQty += quantity;
                                x.ReleaseQty += quantity;
                                x.OrigOrderQty += quantity;
                            });
                        }

                    }
                    await _orderRepository.SaveOrderPart(lstPart);

                    //NILA BREAK ORDER - RETAIN ORIG_ORDER_QTY OF PARTS - 2 Jun 2025
                    //Save the order parts in a new list to check if there are any stockout parts
                    lstNewParts.AddRange(lstPart);
                    lstCmnts = lstAllCmnts;

                    //SAVE ORDER LINE COMMENTS
                    if (lstCmnts.Any() && lstPart.Any())
                    {
                        foreach (var itemcmnt in lstCmnts.ToList())
                        {
                            TlCustOrderCmnt objCmn = new TlCustOrderCmnt();
                            var partFound = lstPart.Where(y => y.PartNo == itemcmnt.PartNo);
                            if (partFound.Any())
                            {
                                itemcmnt.LineNo = lstPart.Where(x => x.PartNo == itemcmnt.PartNo).Select(y => y.LineNo).FirstOrDefault();
                                itemcmnt.OrderNo = lstPart.Select(x => x.OrderNo).FirstOrDefault();
                                int extrline = await _orderRepository.GetMaxCustOrderCmntEtxtraLineNo(itemcmnt.OrderNo, (int)itemcmnt.LineNo);
                                var existingLinCmnt = lstPartCmnts.Where(x => x.LineNo == itemcmnt.LineNo).Select(y => y.ExtraLineNo);
                                if (existingLinCmnt.Any())
                                    itemcmnt.ExtraLineNo = existingLinCmnt.Max() + 1;
                                else
                                    itemcmnt.ExtraLineNo = extrline + 1;

                                itemcmnt.isAdded = true;
                                objCmn = _mapper.Map<TlCustOrderCmnt>(itemcmnt);
                                lstPartCmnts.Add(objCmn);
                                lstCmnts.Remove(itemcmnt);
                            }
                        }
                    }
                    await _orderRepository.SaveOrderComnts(lstPartCmnts);
                    if (orderCmnts.Any())
                    {
                        orderCmnts.ForEach(x =>
                        {
                            x.OrderNo = newOrderNo;
                            x.LineNo = 99999;
                            x.ExtraLineNo = orderCmnts.IndexOf(x) + 1;
                            x.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                            x.UserId = _userService.GetLoggedOnUserId().Result;

                        });
                        if (orderCmnts.Any())
                            await _orderRepository.SaveOrderComnts(orderCmnts);
                    }

                    lstPart.Clear();
                    lstPartCmnts.Clear();
                    _lineNo = 0;

                    //Update Load Details
                    var loadDetails = await _orderRepository.GetLoadDetailsByLoadNo(orderDetails.LoadNo);
                    loadDetails.LoadMaxPallets = loadMaxPallet;
                    loadDetails.LoadMaxWgt = loadMaxWeight;
                    await _orderRepository.UpdateLoad(loadDetails);
                }
                // NILA -  BREAK ORDER - CREATE NEW STOCKOUT ORDER FOR ALL THE STOCKED OUT LINES
                // FIND IF THERE ARE ANY STOCKEOUT LINES 
                lstNewParts = lstNewParts.GroupBy(l => new { l.PartNo, l.ItemPoNo }, (x, y) => new TlCustOrderPart
                {
                    PartNo = y.FirstOrDefault().PartNo,
                    PartDesc = y.FirstOrDefault().PartDesc,
                    OrderQty = y.Sum(a => a.OrderQty),
                    OrigOrderQty = y.Sum(a => a.OrigOrderQty),
                    ItemPoNo = y.FirstOrDefault().ItemPoNo,
                    //   part.OrderNo = orderNo;
                    OrigPartNo = y.FirstOrDefault().PartNo,
                    ArgPartNo = y.FirstOrDefault().PartNo,
                    ExtraLineNo = 0,
                    CommentInd = "N",
                    TotShipQty = 0,
                    CreditQty = 0,
                    LineCreditInd = y.FirstOrDefault().LineCreditInd,
                    AddOnPartInd = "N",
                    PartUidNo = y.FirstOrDefault().PartUidNo,
                    ReleaseQty = y.Sum(a => a.ReleaseQty),
                    UomCd = "EA",
                    LineOfBusinessCd = "ARG",
                    PriceNo = y.FirstOrDefault().PriceNo,
                    PriceCd = y.FirstOrDefault().PriceCd,
                    SpaPriceEffDt = y.FirstOrDefault().SpaPriceEffDt,
                    SpaRejObsInd = y.FirstOrDefault().SpaRejObsInd,
                    VolBreakQty = y.FirstOrDefault().VolBreakQty,
                    ItemDestCd = y.FirstOrDefault().ItemDestCd,
                    ItemCustDestCd = y.FirstOrDefault().ItemCustDestCd,
                    ItemProgramId = y.FirstOrDefault().ItemProgramId,
                    ItemProgramOrderId = y.FirstOrDefault().ItemProgramOrderId,
                    RejObsCd = y.FirstOrDefault().RejObsCd,
                    RejObsPct = y.FirstOrDefault().RejObsPct,
                    RejObsUnitAmt = 0,
                    InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result,
                    UserId = _userService.GetLoggedOnUserId().Result,
                    //US/CAN VERSIONS - 
                    CanPartUidNo = y.FirstOrDefault().CanPartUidNo,
                    CanArgPartNo = y.FirstOrDefault().CanArgPartNo
                }).ToList();

                List<TlCustOrderPart> lstStockoutParts = new List<TlCustOrderPart>();
                // part - original order parts collecttion
                // lstNewParts = break order parts collection --  use join 

                var result = (from p in part
                              join q in lstNewParts
                              on p.PartNo equals q.PartNo
                              where p.ItemPoNo == q.ItemPoNo
                              select new TlCustOrderPart
                              {
                                  PartNo = p.PartNo,
                                  PartDesc = p.PartDesc,
                                  OrderQty = 0,
                                  OrigOrderQty = p.OrigOrderQty - q.OrigOrderQty,
                                  ItemPoNo = p.ItemPoNo,
                                  //   part.OrderNo = orderNo;
                                  OrigPartNo = p.PartNo,
                                  ArgPartNo = p.PartNo,
                                  ExtraLineNo = 0,
                                  CommentInd = "N",
                                  TotShipQty = 0,
                                  CreditQty = 0,
                                  LineCreditInd = p.LineCreditInd,
                                  AddOnPartInd = "N",
                                  PartUidNo = p.PartUidNo,
                                  ReleaseQty = 0,
                                  UomCd = "EA",
                                  LineOfBusinessCd = "ARG",
                                  PriceNo = p.PriceNo,
                                  PriceCd = p.PriceCd,
                                  SpaPriceEffDt = p.SpaPriceEffDt,
                                  SpaRejObsInd = p.SpaRejObsInd,
                                  VolBreakQty = p.VolBreakQty,
                                  ItemDestCd = p.ItemDestCd,
                                  ItemCustDestCd = p.ItemCustDestCd,
                                  ItemProgramId = p.ItemProgramId,
                                  ItemProgramOrderId = p.ItemProgramOrderId,
                                  RejObsCd = p.RejObsCd,
                                  RejObsPct = p.RejObsPct,
                                  RejObsUnitAmt = 0,
                                  InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result,
                                  UserId = _userService.GetLoggedOnUserId().Result,
                                  //US/CAN VERSIONS - 
                                  CanPartUidNo = p.CanPartUidNo,
                                  CanArgPartNo = p.CanArgPartNo
                              });
                lstStockoutParts = result.Where(x => x.OrigOrderQty != 0).ToList();
                lstStockoutParts.AddRange(part.Where(p => p.OrderQty == 0).ToList());

                if (lstStockoutParts.Any())
                {
                    //CREATE A NEW STOCK OUT ORDER
                    objOrderAltHeader = _mapper.Map<OrderAltHeaderViewModel>(orderDetails);
                    objOrderAltHeader.CustomerName = orderDetails.ShipToCustNm;
                    var retValue = SaveOrderDetails(objOrderAltHeader);
                    var stockOutOrderNo = retValue.Result.OrderNo.ToString();
                    lstOrderNos.Add(stockOutOrderNo);
                    //Save Order Parts
                    lstStockoutParts.ForEach(x =>
                                            {
                                                x.OrderNo = stockOutOrderNo;
                                                x.LineNo = (short)(lstStockoutParts.IndexOf(x) + 1);
                                                x.ExtraLineNo = 0;
                                            });
                    await _orderRepository.SaveOrderPart(lstStockoutParts);
                    //Save Order line comments details
                    lstPartCmnts.Clear();
                    if (lstStockoutParts.Any() && lstAllCmnts.Any())
                    {
                        foreach (var obj in lstAllCmnts.ToList())
                        {
                            TlCustOrderCmnt objCmn = new TlCustOrderCmnt();
                            var partFound = lstStockoutParts.Where(y => y.PartNo == obj.PartNo);
                            if (partFound.Any())
                            {
                                obj.LineNo = lstStockoutParts.Where(x => x.PartNo == obj.PartNo).Select(y => y.LineNo).FirstOrDefault();
                                obj.OrderNo = stockOutOrderNo;
                                int extrline = await _orderRepository.GetMaxCustOrderCmntEtxtraLineNo(obj.OrderNo, (int)obj.LineNo);
                                var existingLinCmnt = lstAllCmnts.Where(x => x.LineNo == obj.LineNo).Select(y => y.ExtraLineNo);
                                if (existingLinCmnt.Any())
                                    obj.ExtraLineNo = existingLinCmnt.Max() + 1;
                                else
                                    obj.ExtraLineNo = extrline + 1;

                                obj.isAdded = true;
                                objCmn = _mapper.Map<TlCustOrderCmnt>(obj);
                                //_mapper.Map(obj, objCmn);
                                lstPartCmnts.Add(objCmn);
                                lstAllCmnts.Remove(obj);
                            }
                        }
                        if (lstPartCmnts.Any())
                            await _orderRepository.SaveOrderComnts(lstPartCmnts);

                    }
                    if (orderCmnts.Any())
                    {
                        orderCmnts.ForEach(x =>
                        {
                            x.OrderNo = stockOutOrderNo;
                            x.LineNo = 99999;
                            x.ExtraLineNo = orderCmnts.IndexOf(x) + 1;
                            x.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                            x.UserId = _userService.GetLoggedOnUserId().Result;

                        });
                        if (orderCmnts.Any())
                            await _orderRepository.SaveOrderComnts(orderCmnts);
                    }

                }

                await SendOrderDetailsToAimbocs(_orderNo);
                await SendOrderDetailsToAimbocs(string.Join(",", lstOrderNos.ToArray()));
                //Send Orders for Pricing
                await SendOrdersforPricing(_orderNo);
                await SendOrdersforPricing(string.Join(",", lstOrderNos.ToArray()));
                return (true, string.Join(",", lstOrderNos.ToArray()));
            }
            else
                return (false, null);
        }


        public async Task<string> SaveBuildLoadDetails1(List<BuildLoadSorting> orderList, string userName)
        {
            List<TlCustOrder> orderlst = new List<TlCustOrder>();
            List<TlLoad> oLoad = new List<TlLoad>();
            List<int> lstLoadNo = new List<int>();
            TlCustOrder oCustOrder = new TlCustOrder();
            // TlLoad objLoad = new TlLoad();
            List<TlLoad> obNewLoad = new List<TlLoad>();
            string strOrders;
            int locNo = 329; // Hardcoded for an unused method call.
            var arryOrders = orderList.Select(x => x.OrderNo).ToArray();
            strOrders = string.Join(",", arryOrders);
            try
            {
                var validatePacker = orderList.Where(x => x.PackersEstimated == null).Select(x => x.PackersEstimated).ToList();
                if (validatePacker?.Count() > 0)
                    return "Cant Build a load because the Packers Estimated is not available for one of the orders.";
                var validateList = orderList.GroupBy(x => (x.RouteNumber));
                foreach (var item in validateList)
                {
                    int routeCount = item.Count();
                    int modeCount = item.GroupBy(x => (x.Mode)).Select(x => x).FirstOrDefault().Count();
                    int scheduleDtCount = item.GroupBy(x => (x.ShedulePackDt)).Select(x => x).FirstOrDefault().Count();
                    int arivalTimeCount = item.GroupBy(x => (x.ArrivalTime)).Select(x => x).FirstOrDefault().Count();
                    if (modeCount != routeCount || scheduleDtCount != routeCount || arivalTimeCount != routeCount)
                    {
                        return "Arrival Time, Mode and Scheduled Pack Date should be same when selected Orders have same route number.";
                    }
                    var sequenceNumbers = item.OrderBy(x => x.Sequence).Select(x => x.Sequence).ToList();
                    for (int i = 1; i <= sequenceNumbers.Count(); i++)
                    {
                        if (i != sequenceNumbers[i - 1])
                        {
                            return "Please fix the Sequence Numbers for Route No " + item.FirstOrDefault()?.RouteNumber;
                        }
                    }
                }
                var duplicate = orderList.GroupBy(x => (x.RouteNumber, x.Sequence)).Where(x => x.Count() > 1).Select(x => x).ToList();

                if (!duplicate.Any())
                {
                    var dateRanges = orderList.GroupBy(x => x.ShedulePackDt?.ToString("dd-MMM-yy"))
                        .Select(x => new
                        {
                            count = x.Sum(y => y.PackersEstimated),
                            x.Key
                        }).ToList();

                    foreach (var item in dateRanges)
                    {
                        var getPackerAvailable = await _orderRepository.GetAvailablePackersByDate(item.Key, locNo);
                        var todayorderList = await _orderRepository.GetEstimatedSum(item.Key, locNo);
                        var dateRange = todayorderList.GroupBy(x => x.ScheduleDt?.ToString("dd-MMM-yy"))
                            .Select(x => new
                            {
                                count = x.Sum(y => y.EstimatedPackers)
                            }).ToList();

                        decimal? total = dateRange.Count + item.count;
                        if (getPackerAvailable.Count() > 0)
                        {
                            if (getPackerAvailable?.FirstOrDefault().AvailablePackers < total)
                            {
                                return "Packers Not Available for date " + item.Key + "";
                            }
                        }
                    }
                    _orderRepository.TransactionBegin();
                    if (orderList.Count > 0)
                    {

                        int? loadNo = 0;

                        foreach (var item in orderList.OrderByDescending(x => x.RouteNumber))
                        {
                            var getOrderDtls = await _orderRepository.GetOrderByOrderNo(item.OrderNo);
                            loadNo = getOrderDtls.LoadNo;
                            if (!obNewLoad.Where(x => x.RouteNumber == item.RouteNumber).Any())
                            {
                                getOrderDtls.LoadNo = getOrderDtls.LoadNo;
                                TlLoad objLoad = new TlLoad();
                                objLoad.RouteNumber = item.RouteNumber;
                                objLoad.ActiveInd = "Y";
                                if (item.ArrivalTime != null)
                                {
                                    DateTime parseDate;
                                    if (DateTime.TryParseExact(item.ArrivalTime?.ToString("hh:mm tt"), "hh:mm tt", null, DateTimeStyles.None, out parseDate))
                                        objLoad.ArrivalTime = parseDate;
                                }

                                objLoad.Carrier = item.Carrier;
                                objLoad.BookingNo = item.BookingNumber;
                                objLoad.LoadNo = Convert.ToInt32(getOrderDtls.LoadNo);
                                obNewLoad.Add(objLoad);
                            }
                            else
                                getOrderDtls.LoadNo = obNewLoad.Where(x => x.RouteNumber == item.RouteNumber).FirstOrDefault().LoadNo;


                            if (item.Mode == "TL")
                            {
                                getOrderDtls.RoutingDesc = Constants.ROUTINGDESC_TRUCKLOAD;
                            }
                            else if (item.Mode == "LTL")
                                getOrderDtls.RoutingDesc = Constants.ROUTINGDESC_LTL;
                            getOrderDtls.ScheduleDt = item.ShedulePackDt;
                            getOrderDtls.EstimatedPackers = item.PackersEstimated;
                            getOrderDtls.LoadSequence = item.Sequence;
                            getOrderDtls.OrderStatusCd = Constants.ORDERSTATUSSCHEDULED;
                            orderlst.Add(getOrderDtls);

                            if (!orderlst.Where(x => x.LoadNo == (int)loadNo).Any())
                            {
                                //lstLoadNo.Add((int)loadNo
                                var loadDtls = _orderRepository.GetLoadDetailsByLoadNo(loadNo).Result;
                                if (loadDtls != null)
                                {
                                    loadDtls.ActiveInd = "N";
                                    oLoad.Add(loadDtls);
                                }
                            }
                        }
                    }
                    var result = _mapper.Map<List<TlCustOrder>>(orderlst);
                    bool updateOrderDtls = false;
                    foreach (var item in result)
                    {
                        item.UpdateUserId = await _userService.GetLoggedOnUserId();
                        item.UpdateDate = await _convertDate.ConvertToEasternTime(DateTime.UtcNow);
                        updateOrderDtls = await _orderRepository.UpdateOrder(item);
                    }
                    if (updateOrderDtls == false)
                    {
                        _orderRepository.RollBackTransaction();
                        return "Save Failed";
                    }
                    if (oLoad.Any())
                    {
                        var loadDetails = _mapper.Map<List<TlLoad>>(oLoad);
                        //var updateLoadDtls = await _orderRepository.UpdateLoadDetailsForBuildLoad(loadDetails);
                        bool updateLoadDtls = false;
                        foreach (var item in loadDetails)
                        {
                            item.UpdateUserId = await _userService.GetLoggedOnUserId();
                            item.UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                            updateLoadDtls = await _orderRepository.SaveLoadDetailsForCombineOrder(item);
                        }
                    }

                    if (obNewLoad.Any())
                    {
                        var loadDtls = _orderRepository.GetLoadDetailsByLoadNo(obNewLoad.FirstOrDefault().LoadNo).Result;
                        if (loadDtls != null)
                        {
                            var newLoadDetails = _mapper.Map<List<TlLoad>>(obNewLoad);
                            bool saveLoadDtls = false;
                            foreach (var item in newLoadDetails)
                            {
                                item.UpdateUserId = await _userService.GetLoggedOnUserId();
                                item.UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                                saveLoadDtls = await _orderRepository.SaveLoadDetailsForCombineOrder(item);
                            }
                            if (saveLoadDtls == false)
                            {
                                _orderRepository.RollBackTransaction();
                                return "Save Failed";
                            }

                        }
                        else
                        {
                            _orderRepository.RollBackTransaction();
                            return "Load number not available for one of the selected order in";
                        }
                    }
                    _orderRepository.CommitTransaction();
                    var order_no = String.Join(",", result.Select(p => p.OrderNo));
                    await GetScheduleCSV(order_no);
                    await SendOrderDetailsToAimbocs(order_no);
                    //Pricing Job
                    await SendOrdersforPricing(order_no);

                    return "Success";

                }

                else
                {
                    string routeNo = duplicate.FirstOrDefault().Key.RouteNumber.ToString();
                    return "Route No " + routeNo + " is having Same Sequence no " + duplicate.FirstOrDefault().Key.Sequence;
                }

            }
            catch (Exception)
            {
                _orderRepository.RollBackTransaction();
            }
            return Constants.MESSAGE_ERROR;

        }
        public async Task<BuildLoadHistorySummary> GetBuldLoadHistoryDetails(int locNo, string orderNo, int? loadNo, string fromDt, string toDt, BuildLoadViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            var buildLoad = new BuildLoadViewModel();
            var buildLoadListHistSummary = new BuildLoadHistorySummary();
            List<TlCustOrder> objCustOrderDetail = new List<TlCustOrder>();
            List<TlLoad> objLoadDetail = new List<TlLoad>();
            List<BuildLoadViewModel> oLoad = new List<BuildLoadViewModel>();
            if (fromDt != null)
                fromDt = DateTime.ParseExact(fromDt, "MM/dd/yy", CultureInfo.InvariantCulture)
                         .ToString("MMM-dd-yy");
            if (toDt != null)
                toDt = DateTime.ParseExact(toDt, "MM/dd/yy", CultureInfo.InvariantCulture)
                         .ToString("MMM-dd-yy");

            var orderDetail = await _orderRepository.GetOrderListForBuildLoadHistory(orderNo, loadNo, fromDt, toDt, Constants.ORDERSTATUSSCHEDULED);
            orderDetail = orderDetail.Where(x => x.LocNo == locNo && (x.OrderStatusCd == Constants.ORDERSTATUSSCHEDULED || x.OrderStatusCd == Constants.ORDERSTATUSTRANSMITTED || x.OrderStatusCd == Constants.ORDERSTATUSADDON)).Select(y => y);
            objCustOrderDetail = orderDetail.ToList();

            if (orderDetail.Count() > 0)
            {
                string strOrderno = null;

                if (loadNo != null && loadNo != 0)
                {
                    decimal? packEstimation = 0;
                    foreach (TlCustOrder orderDetails in orderDetail)
                    {
                        strOrderno = strOrderno + orderDetails.OrderNo + ",";
                        packEstimation = packEstimation + orderDetails.EstimatedPackers;
                    }
                    if (strOrderno.Count() > 0)
                    {
                        var distincLoad = orderDetail.Where(x => x.LoadNo == loadNo).Distinct().FirstOrDefault();
                        var getUserName = _orderRepository.GetLoadDetailsByLoadNo(loadNo).Result;
                        var result = (new BuildLoadViewModel
                        {
                            OrderNo = strOrderno?.Remove(strOrderno.Length - 1),
                            PackersEstimated = packEstimation,
                            LoadNumber = distincLoad.LoadNo,
                            CreatedBy = getUserName?.UserId,
                            Date = distincLoad.ScheduleDt?.ToString("MM/dd/yy")
                        });
                        oLoad.Add(result);
                    }

                }
                else if (fromDt != null && toDt != null)
                {

                    foreach (TlCustOrder orderDetails in orderDetail.OrderByDescending(x => x.LoadNo))
                    {
                        if (!oLoad.Where(x => x.LoadNumber == (int)orderDetails.LoadNo).Any())
                        {
                            decimal? packEstimation = 0;
                            string strDt = null;
                            List<string> loadList = orderDetail.Where(y => y.LoadNo == orderDetails.LoadNo).Select(x => x.OrderNo).ToList();
                            foreach (var item in loadList)
                            {
                                strDt = strDt + item + ",";
                            }
                            if (orderDetails.EstimatedPackers != null)
                            {
                                List<decimal> packersList = orderDetail.Where(y => y.LoadNo == orderDetails.LoadNo).Select(x => Convert.ToDecimal(x.EstimatedPackers)).ToList();
                                foreach (var item in packersList)
                                {
                                    packEstimation = packEstimation + item;
                                }
                            }
                            else
                            {
                                packEstimation = orderDetails.EstimatedPackers;
                            }

                            var getUserName = _orderRepository.GetLoadDetailsByLoadNo(orderDetails?.LoadNo).Result;
                            var result = (new BuildLoadViewModel
                            {
                                OrderNo = strDt?.Remove(strDt.Length - 1),
                                PackersEstimated = packEstimation,
                                LoadNumber = orderDetails.LoadNo,
                                CreatedBy = getUserName?.UserId,
                                Date = orderDetails.ScheduleDt?.ToString("MM/dd/yy")
                            });

                            oLoad.Add(result);
                        }
                    }
                }
                else
                {
                    foreach (TlCustOrder orderDetails in orderDetail)
                    {
                        strOrderno = orderDetails.OrderNo;
                        var getUserName = _orderRepository.GetLoadDetailsByLoadNo(orderDetails?.LoadNo).Result;
                        var result = (new BuildLoadViewModel
                        {
                            OrderNo = strOrderno,
                            PackersEstimated = orderDetails.EstimatedPackers,
                            LoadNumber = orderDetails.LoadNo,
                            CreatedBy = getUserName?.UserId,
                            Date = orderDetails.ScheduleDt?.ToString("MM/dd/yy")
                        });

                        oLoad.Add(result);
                    }
                }
            }

            if (filters.OrderNo != null || filters.LoadNumber != null || filters.PackersEstimated != null || filters.Date != null || filters.CreatedBy != null)
            {
                oLoad = oLoad.Where(x => filters.OrderNo != null && x.OrderNo != null && x.OrderNo.Contains(filters.OrderNo.FirstOrDefault()) || filters.OrderNo == null)
                    .Where(x => filters.LoadNumber != null && x.LoadNumber != null && x.LoadNumber == filters.LoadNumber || filters.LoadNumber == null)
                    .Where(x => filters.PackersEstimated != null && x.PackersEstimated != null && x.PackersEstimated == filters.PackersEstimated || filters.PackersEstimated == null)
                    .Where(x => filters.Date != null && x.Date != null && x.Date == filters.Date || filters.Date == null)
                    .Where(x => filters.CreatedBy != null && x.CreatedBy != null && x.CreatedBy.Contains(filters.CreatedBy) || filters.CreatedBy == null)
                    .ToList();
            }

            var orderByProperty = typeof(BuildLoadViewModel).GetProperty(sortColumn);
            var pagedData = PagedList<BuildLoadViewModel>.ToPagedList(oLoad, pageNumber,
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
            buildLoadListHistSummary.buildLoadHistoryListview = pagedData;
            buildLoadListHistSummary.pagingMetaDataForBuildLoadHistory = pagingMetadata;

            return buildLoadListHistSummary;
        }

        public async Task<BuildLoadHistoryDetailsSummary> GetBuldLoadHistoryDetailsList(int loadNo, BuildLoadHistoryViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            var buildLoadListHistDtlsSummary = new BuildLoadHistoryDetailsSummary();
            List<TlCustOrder> objCustOrderDetail = new List<TlCustOrder>();
            List<TlLoad> objLoadDetail = new List<TlLoad>();

            List<BuildLoadHistoryViewModel> oLoadDtls = new List<BuildLoadHistoryViewModel>();
            var custAbvNames = await _orderRepository.GetCustomerAbvName();

            var orderDetail = await _orderRepository.GetOrderListForBuildLoadHistory(null, loadNo, null, null, Constants.ORDERSTATUSSCHEDULED);
            orderDetail = orderDetail.Where(x => x.OrderStatusCd == Constants.ORDERSTATUSSCHEDULED || x.OrderStatusCd == Constants.ORDERSTATUSTRANSMITTED || x.OrderStatusCd == Constants.ORDERSTATUSADDON).Select(y => y);
            objCustOrderDetail = orderDetail.ToList();

            foreach (TlCustOrder orderDetails in orderDetail)
            {
                var custShipToDetails = custAbvNames.Where(x => x.OrderNo == orderDetails.OrderNo);
                var custLadDetails = await _orderRepository.GetLoadDetailsByLoadNo(orderDetails.LoadNo);

                var result = (new BuildLoadHistoryViewModel
                {
                    OrderNo = orderDetails.OrderNo,
                    CustomerName = custShipToDetails.FirstOrDefault()?.CustAbvName,
                    City = orderDetails.ShipToCityNm,
                    PackersEstimated = orderDetails.EstimatedPackers,
                    LoadSequence = orderDetails.LoadSequence,
                    ShedulePackDt = orderDetails.ScheduleDt,
                    SheduleTime = custLadDetails?.ArrivalTime?.ToString("hh:mm tt"),
                    Status = orderDetails.OrderStatusCd

                });
                oLoadDtls.Add(result);
            }


            if (filters.OrderNo != null || filters.CustomerName != null || filters.City != null || filters.PackersEstimated != null
                || filters.LoadSequence != null || filters.ShedulePackDt != null || filters.SheduleTime != null || filters.Status != null)
            {
                oLoadDtls = oLoadDtls.Where(x => filters.OrderNo != null && x.OrderNo != null && x.OrderNo.Contains(filters.OrderNo) || filters.OrderNo == null)
                    .Where(x => filters.CustomerName != null && x.CustomerName != null && x.CustomerName.Contains(filters.CustomerName) || filters.CustomerName == null)
                    .Where(x => filters.City != null && x.City != null && x.City.Contains(filters.City) || filters.City == null)
                    .Where(x => filters.PackersEstimated != null && x.PackersEstimated != null && x.PackersEstimated == filters.PackersEstimated || filters.PackersEstimated == null)
                    .Where(x => filters.LoadSequence != null && x.LoadSequence != null && x.LoadSequence == filters.LoadSequence || filters.LoadSequence == null)
                    .Where(x => filters.ShedulePackDt != null && x.ShedulePackDt != null && x.ShedulePackDt == filters.ShedulePackDt || filters.ShedulePackDt == null)
                    .Where(x => filters.SheduleTime != null && x.SheduleTime != null && x.SheduleTime == filters.SheduleTime || filters.SheduleTime == null)
                    .Where(x => filters.Status != null && x.Status != null && x.Status.Contains(filters.Status) || filters.Status == null)
                    .ToList();
            }

            var orderByProperty = typeof(BuildLoadHistoryViewModel).GetProperty(sortColumn);
            var pagedData = PagedList<BuildLoadHistoryViewModel>.ToPagedList(oLoadDtls, pageNumber,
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
            buildLoadListHistDtlsSummary.buildLoadHistoryDetailListview = pagedData;
            buildLoadListHistDtlsSummary.pagingMetaDataForBuildLoadHistoryDetails = pagingMetadata;

            return buildLoadListHistDtlsSummary;
        }
        public async Task<LoadSummary> GetLoadByOrderNo(string orderNo, int pageSize, int pageNumber)
        {
            var loadsummary = new LoadSummary();
            var orderDetail = await _orderRepository.GetOrderByOrderNo(orderNo);
            int LoadNo;
            // var ClosedorderDetails;
            if (orderDetail == null)
            {
                var ClosedorderDetails = await _orderRepository.GetClosedOrderInfo(orderNo);
                LoadNo = Convert.ToInt32(ClosedorderDetails.FirstOrDefault().LoadNo);
            }
            else
                LoadNo = Convert.ToInt32(orderDetail.LoadNo);

            var loadLst = await _orderRepository.GetOrderByLoadView(Convert.ToInt32(LoadNo));
            var result = loadLst.Select(x => new LoadViewModel()
            {
                Order_no = x.OrderNo,
                CustNameAndCity = x.ShipToNmCity,
                LoadSequence = x.LoadSequence

            }).OrderBy(x => x.LoadSequence).ToList();

            var pagedData = PagedList<LoadViewModel>.ToPagedList(result, pageNumber,
            pageSize);

            PagingMetadata pagingMetadata = new PagingMetadata()
            {
                CurrentPage = pagedData.CurrentPage,
                HasNext = pagedData.HasNext,
                HasPrevious = pagedData.HasPrevious,
                PageSize = pagedData.PageSize,
                TotalCount = pagedData.TotalCount,
                TotalPages = pagedData.TotalPages
            };
            loadsummary.orderLoadListview = pagedData;
            loadsummary.pagingMetaDataFororderLoadListview = pagingMetadata;
            return loadsummary;
        }

        public async Task<bool> DeleteOpenOrder(string orderNo)
        {
            string userId = await _userService.GetLoggedOnUserId();
            var order = await _orderRepository.GetOrderByOrderNo(orderNo);
            if (order != null)
            {
                var parameters = new[] {
                new OracleParameter("in_order_no", OracleDbType.Varchar2)
                {
                  Direction = ParameterDirection.Input,
                  Value = orderNo
                },
                new OracleParameter("in_user_id", OracleDbType.Varchar2)
                {
                  Direction = ParameterDirection.Input,
                  Value = userId
                }
              };
                await _orderRepository.DeleteOpenOrder(parameters);
            }
            else
                return false;
            return true;
        }
        public async Task<bool> DeleteOpenOrder1(string orderNo)
        {
            try
            {
                _orderRepository.TransactionBegin();
                var order = await _orderRepository.GetOrderByOrderNo(orderNo);
                if (order != null)
                {
                    string userId = await _userService.GetLoggedOnUserId();
                    //Move order in cancel table
                    var ordercancel = _mapper.Map<TlCustOrderCancel>(order);
                    ordercancel.CancelDt = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                    var saveOrderCancel = await _orderRepository.SaveOrderInCancel(ordercancel);



                    //move Order Part in Cancel table
                    var orderPart = await _orderRepository.GetCustOrderPartInfo(orderNo);
                    if (orderPart.Any())
                    {
                        var orderPartCancel = _mapper.Map<List<TlCustOrderPartCancel>>(orderPart);
                        //orderPartCancel.ForEach(x => { x.UserId = userId; x.InsertDate = DateTime.UtcNow; });
                        await _orderRepository.SaveMultipleOrderLineInCancel(orderPartCancel);
                        var lstPartUidNo = orderPart.Select(x => Convert.ToInt32(x.PartUidNo)).ToList();
                        var lstInventory = await _orderRepository.GetAllPartInventory(lstPartUidNo);
                        //Update part quantity in tl_invt table
                        List<TLInvt> lstInvt = new List<TLInvt>();
                        foreach (var item in orderPart.Where(x => x.OrderQty > 0))
                        {
                            if (item.PartUidNo != null)
                            {
                                var inventory = lstInventory.FirstOrDefault(x => x.PartUidNo == item.PartUidNo);
                                if (inventory != null && inventory.AssignedQty > 0)
                                {
                                    inventory.UpdateUserId = userId;
                                    inventory.UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                                    inventory.PrevAssignedQty = inventory.AssignedQty;
                                    inventory.AssignedQty = (int)(inventory.AssignedQty - item.OrderQty);//NIla
                                    if (lstInvt.Any(x => x.PartUidNo == item.PartUidNo))
                                    {
                                        lstInvt.Where(x => x.PartUidNo == item.PartUidNo).FirstOrDefault().AssignedQty -= (int)item.OrderQty;
                                    }
                                    else
                                        lstInvt.Add(inventory);
                                }
                            }
                        }
                        //Update part quantity in tl_invt table
                        await _orderRepository.UpdatePartInventoryQuantity(lstInvt);
                        //Delete Order Part
                        await _orderRepository.DeleteOrderPart(orderPart.ToList());


                    }

                    //Move comments in cmnt cancel
                    var orderCmnt = await _orderRepository.GetOrderLinesInfoFromCmnt(orderNo);
                    if (orderCmnt.Any())
                    {
                        var orderCmntMap = _mapper.Map<List<TlCustOrderCmntCancel>>(orderCmnt);
                        //orderCmntMap.ForEach(x => { x.UserId = userId; x.InsertDate = DateTime.UtcNow; });
                        await _orderRepository.SaveOrderCmntDetailsInCancel(orderCmntMap);

                        //Delete OrderCmnt 
                        await _orderRepository.DeleteCmntOrders(orderCmnt.ToList());
                    }

                    //Update cust order export table
                    var orderExport = await _orderRepository.GetCustOrderExport(orderNo);
                    if (orderExport.Any())
                    {
                        orderExport.FirstOrDefault().ActiveInd = Constants.ACTIVE_IND_N;
                        orderExport.FirstOrDefault().UpdateUserId = userId;
                        orderExport.FirstOrDefault().UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                        await _orderRepository.UpdateCustOrderExportProfile(orderExport.FirstOrDefault());
                    }

                    //Update cust order profile
                    var orderProfile = await _orderRepository.GetCustOrderProfileById(orderNo);
                    if (orderProfile != null)
                    {
                        orderProfile.UpdateUserId = userId;
                        orderProfile.UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                        orderProfile.ActiveInd = Constants.ACTIVE_IND_N;
                        await _orderRepository.UpdateCustOrderProfile(orderProfile);
                    }

                    //Delete Break order sequence table
                    var breakOrderSeq = await _orderRepository.GetBreakOrderSequence(orderNo);
                    if (breakOrderSeq.Any())
                        await _orderRepository.DeleteBreakOrderSequence(breakOrderSeq.ToList());


                    //Delete order in order table
                    if (saveOrderCancel == true)
                        await _orderRepository.DeleteOpenOrder(order);

                    //Call Delete sp
                    await SendDeletedOrderDetailstoAimbocs(orderNo);
                    _orderRepository.CommitTransaction();
                    return true;
                }
                else
                    return false;
            }
            catch (Exception ex)
            {
                _orderRepository.RollBackTransaction();
                return false;
            }
        }
        public async Task<bool> SendOrdersforPricing(string orderNo)
        {
            var parameters = new[] {
                new OracleParameter("in_order_no", OracleDbType.Clob)
                {
                  Direction = ParameterDirection.Input,
                  Value = orderNo
                }
            };
            return await _orderRepository.SendOrdersforPricing(parameters);
        }

        public async Task<bool> SendDeletedOrderDetailstoAimbocs(string orderNo)
        {
            var parameters = new[] {
                new OracleParameter("in_order_no", OracleDbType.Clob)
                {
                  Direction = ParameterDirection.Input,
                  Value = orderNo
                }
            };
            return await _orderRepository.SendOrdersforPricing(parameters);
        }
        public async Task<string> SendSORforBatch(string orderNo, string source)
        {
            MailService objMailService = new MailService(_mailSettings);
            var resStockReport = new StockReport();
            var getOrderDetails = await _orderRepository.GetOrderByOrderNo(orderNo);
            bool sendStockoutRpt = true;

            if (getOrderDetails != null)
            {
                if (getOrderDetails?.CreditMemoCd == Constants.CREDIT_MEMO_YES)
                    return Constants.STKOUT_CREDITMEMO;

                var CustDetails = await _customerRepository.GetShipToCustomersById((long)getOrderDetails?.ShipToNo);
                if (source == "EOS")
                {
                    var stockoutvw = await _orderRepository.ValidateCustforStockout((long)getOrderDetails?.ShipToNo);
                    if (stockoutvw != null && stockoutvw.Any())
                        sendStockoutRpt = true;
                    else
                    {
                        return Constants.STKOUT_NORPTCUST;
                    }
                }
                if (sendStockoutRpt)
                {
                    string custEmail = String.Empty;
                    // if (getOrderDetails != null)
                    //  {
                    if (CustDetails?.CsrInits != null)
                    {
                        var csrDetails = await _orderRepository.GetUserDetailsByCSR(CustDetails.CsrInits);
                        if (csrDetails != null && csrDetails.Count() > 0)
                        {

                            custEmail = csrDetails.FirstOrDefault().Email;
                        }
                        else
                        {
                            return Constants.NO_MAILID_FOUND;
                        }
                    }
                    //}

                    if (!string.IsNullOrEmpty(custEmail))
                    {
                        resStockReport = await CompileStockoutReport(orderNo);
                        await objMailService.SendEmailAsync(resStockReport, custEmail);
                        return "Success";
                    }
                    else
                    {
                        return Constants.NO_MAILID_FOUND;
                    }
                }
            }
            return null;
        }


        public async Task<StockReport> CompileStockoutReport(string orderNo)
        {
            StockReport oStockReport = new StockReport();
            var getOrderDetails = await _orderRepository.GetOrderByOrderNo(orderNo);

            if (getOrderDetails != null)
            {
                var CustDetails = await _customerRepository.GetShipToCustomersById((long)getOrderDetails?.ShipToNo);
                var partDtls = await _orderRepository.GetCustOrderPartInfo(getOrderDetails.OrderNo);
                var psrts = partDtls.Where(x => x.PartNo != x.OrigPartNo || x.OrigOrderQty != x.OrderQty).Select(a => a).ToList();

                //var custOrderCmnts = await _orderRepository.GetOrderLinesInfoFromCmnt(getOrderDetails.OrderNo);


                var getPalletDetails = await _orderRepository.GetPartPalletsByOrderNo(orderNo);
                var loadOrderdtls = await _orderRepository.GetAIMBOCSDetails(orderNo);


                var resultDetails = psrts.Select(m => new ReportData
                {
                    OrderdPart = m.OrigPartNo,
                    SuppliedPart = m.OrigPartNo != m.PartNo ? m.PartNo : string.Empty,
                    OrderdQty = m.OrigOrderQty,
                    WillShipQty = m.OrderQty,
                    ETA = getOrderDetails.RequestedDt?.ToString("MM-dd-yyyy"),
                    ActualErrorComments = m.OrigPartNo != m.PartNo ? ("INTERCHANGE" + System.Environment.NewLine) : string.Empty + "WILL SHIP " + m.OrderQty + " OF " + m.OrigOrderQty
                }).ToList();

                //string emailid = String.Empty;
                if (getOrderDetails != null)
                {
                    if (CustDetails?.CsrInits != null)
                    {
                        var csrDetails = await _orderRepository.GetUserDetailsByCSR(CustDetails.CsrInits);
                        if (csrDetails != null && csrDetails.Count() > 0)
                        {
                            oStockReport.StockDetail.CsrName = csrDetails?.FirstOrDefault().FirstName.ToUpper() + " " + csrDetails?.FirstOrDefault().LastName.ToUpper();
                            oStockReport.StockDetail.CsrPhoneNumber = csrDetails?.FirstOrDefault().PhoneNumber?.ToString();
                        }
                    }
                    oStockReport.StockDetail.CustomerName = CustDetails.CustNm;
                    oStockReport.StockDetail.CustomerPO = getOrderDetails.CustPoNo;
                    oStockReport.StockDetail.PPGCustomerCode = Convert.ToInt64(getOrderDetails.ShipToNo);
                    oStockReport.StockDetail.OldCustomerNo = CustDetails.OldShipToNo;
                    oStockReport.StockDetail.OrderReceivedDate = getOrderDetails.OrderDt;
                    oStockReport.StockDetail.PPGOrderNumber = Convert.ToInt64(getOrderDetails.OrderNo);
                }

                if (getPalletDetails?.Count() > 0)
                {
                    if (loadOrderdtls != null && loadOrderdtls.Count() > 0)
                    {
                        //Units to Ship (Pieces) from tl_load_order 
                        oStockReport.TruckInfor.FullUnits = Convert.ToInt64(loadOrderdtls.Select(x => x.FullPalletPieces).FirstOrDefault());
                        oStockReport.TruckInfor.TemperedUnits = Convert.ToInt64(loadOrderdtls.Select(x => x.TempRepackPieces).FirstOrDefault());
                        oStockReport.TruckInfor.LaminatedUnits = Convert.ToInt64(loadOrderdtls.Select(x => x.LamiRepackPieces).FirstOrDefault());
                        oStockReport.TruckInfor.SundryUnits = Convert.ToInt64(loadOrderdtls.Select(x => x.SundryRepackPieces).FirstOrDefault());

                        oStockReport.TruckInfor.TotalUnits = oStockReport.TruckInfor.FullUnits + oStockReport.TruckInfor.TemperedUnits +
                                                            oStockReport.TruckInfor.LaminatedUnits + oStockReport.TruckInfor.SundryUnits;

                        //Pallets from tl_load_order
                        oStockReport.TruckInfor.FullPallets = Convert.ToInt64(loadOrderdtls.Select(x => x.FullPalletPallets).FirstOrDefault());
                        oStockReport.TruckInfor.TemperedPallets = Convert.ToInt64(loadOrderdtls.Select(x => x.TempRepackPallets).FirstOrDefault());
                        oStockReport.TruckInfor.LaminatedPallet = Convert.ToInt64(loadOrderdtls.Select(x => x.LamiRepackPallets).FirstOrDefault());
                        oStockReport.TruckInfor.SundryPallets = Convert.ToInt64(loadOrderdtls.Select(x => x.SundryRepackPallets).FirstOrDefault());

                        oStockReport.TruckInfor.TotalPallets = oStockReport.TruckInfor.FullPallets + oStockReport.TruckInfor.TemperedPallets +
                                                                oStockReport.TruckInfor.LaminatedPallet + oStockReport.TruckInfor.SundryPallets;
                    }

                    var fullweightPallets = getPalletDetails.Where(x => x.ContainerNo.Contains("F")).ToList().Select(y => y.PartWgt).ToList();
                    foreach (var item in fullweightPallets)
                    {
                        oStockReport.TruckInfor.FullWeight = Convert.ToInt64(oStockReport.TruckInfor.FullWeight + item);
                    }

                    var tempweightPallets = getPalletDetails.Where(x => x.ContainerNo.Contains("T")).ToList().Select(y => new { y.PartWgt, y.ContainerNo }).Distinct().ToList();
                    foreach (var item in tempweightPallets)
                    {
                        oStockReport.TruckInfor.TemperedWeight = Convert.ToInt64(oStockReport.TruckInfor.TemperedWeight + item.PartWgt);
                    }

                    var lemiweightPallets = getPalletDetails.Where(x => x.ContainerNo.Contains("L")).ToList().Select(y => new { y.PartWgt, y.ContainerNo }).Distinct().ToList();
                    foreach (var item in lemiweightPallets)
                    {
                        oStockReport.TruckInfor.LaminatedWeight = Convert.ToInt64(oStockReport.TruckInfor.LaminatedWeight + item.PartWgt);
                    }

                    var sundryweightPallets = getPalletDetails.Where(x => x.ContainerNo.Contains("S")).ToList().Select(y => new { y.PartWgt, y.ContainerNo }).Distinct().ToList();
                    foreach (var item in sundryweightPallets)
                    {
                        oStockReport.TruckInfor.SundryWeight = Convert.ToInt64(oStockReport.TruckInfor.SundryWeight + item.PartWgt);
                    }

                    oStockReport.TruckInfor.TotalWeight = oStockReport.TruckInfor.FullWeight + oStockReport.TruckInfor.TemperedWeight +
                                                          oStockReport.TruckInfor.LaminatedWeight + oStockReport.TruckInfor.SundryWeight;

                }

                oStockReport.ReportData = resultDetails;
                return oStockReport;
            }
            return null;
        }
        public async Task<OrderDetailsAltViewModel> SaveCreditMemo(OrderAltHeaderViewModel orderDetails)
        {
            bool retValue = false;
            bool resLoad = false;
            bool resExport = false;
            TlLoad tlLoad = new TlLoad();
            OrderDetailsAltViewModel orderDetailsAltViewModel = new OrderDetailsAltViewModel();
            //GET LOGGED IN USER EMAIL
            var emailID = await _userService.GetLoggedOnUserEmailId();
            if (orderDetails != null)
            {
                // GET CUST AND SHIP TO DETAILS
                var shiptoDetails = await _orderRepository.GetAltHeaderInfo(orderDetails.ShipToNo);
                orderDetails.CustNo = shiptoDetails.Where(x => x.ShipToNo == orderDetails.ShipToNo).FirstOrDefault().CustNo;
                var CustDetails = await _customerRepository.GetCustomerById((long)orderDetails.CustNo);

                // ORDER HEADER DETAILS
                orderDetails.OrderNo = await GenerateNewOrderNumber();
                orderDetails.CreditMemoCd = orderDetails.CreditDebitInd == "C" ? Constants.CREDIT_MEMO_YES : Constants.CREDIT_MEMO_NO;
                // orderDetails.OrderStatusCd = Status.New.ToString().ToUpper();
                orderDetails.OldShipToNo = shiptoDetails.Where(x => x.ShipToNo == orderDetails.ShipToNo).FirstOrDefault().OldShipToNo;
                orderDetails.ShipToCustNm = orderDetails.ShipToCustNm ?? shiptoDetails.Where(x => x.ShipToNo == orderDetails.ShipToNo).FirstOrDefault().CustNm;
                orderDetails.ShipToAddr1 = orderDetails.ShipToAddr1 ?? shiptoDetails.Where(x => x.ShipToNo == orderDetails.ShipToNo).FirstOrDefault().Addr1;
                orderDetails.ShipToAddr2 = orderDetails.ShipToAddr2 ?? shiptoDetails.Where(x => x.ShipToNo == orderDetails.ShipToNo).FirstOrDefault().Addr2;
                orderDetails.ShipToAddr3 = orderDetails.ShipToAddr3 ?? shiptoDetails.Where(x => x.ShipToNo == orderDetails.ShipToNo).FirstOrDefault().Addr3;
                orderDetails.BillToNo = shiptoDetails.Where(x => x.ShipToNo == orderDetails.ShipToNo).FirstOrDefault().BillToNo;
                orderDetails.TopsCode = shiptoDetails.Where(x => x.ShipToNo == orderDetails.ShipToNo).FirstOrDefault().TopsCode;
                orderDetails.ShipToCountryCd = orderDetails.ShipToCountryCd ?? shiptoDetails.Where(x => x.ShipToNo == orderDetails.ShipToNo).FirstOrDefault().CountryCd;
                orderDetails.ShipToCityNm = orderDetails.ShipToCityNm ?? shiptoDetails.Where(x => x.ShipToNo == orderDetails.ShipToNo).FirstOrDefault().CityNm;
                orderDetails.ShipToStateCd = orderDetails.ShipToStateCd ?? shiptoDetails.Where(x => x.ShipToNo == orderDetails.ShipToNo).FirstOrDefault().StateCd;
                orderDetails.RoutingDesc = shiptoDetails.Where(x => x.ShipToNo == orderDetails.ShipToNo).FirstOrDefault().shipVia;
                orderDetails.OldBillToNo = CustDetails.OldCustNo;
                orderDetails.OldCustNo = CustDetails.OldCustNo;
                orderDetails.ArNo = CustDetails.ArNo;
                orderDetails.ArCustNo = (int)CustDetails.CustNo;
                orderDetails.PaymtTermsCd = CustDetails.PaymtTermsCd;
                orderDetails.AllowBackOrders = CustDetails.AllowBackOrders;
                // orderDetails.LocNo = 329;
                orderDetails.OrderDt = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                //UPDATE INVOICE NO
                var parameters = new OracleParameter("result", OracleDbType.Decimal, null, System.Data.ParameterDirection.Output);
                orderDetails.InvoiceNo = await _orderRepository.GetInvoiceNextSequenceValue(parameters);
                orderDetails.PreInvoiceNo = orderDetails.InvoiceNo;
                orderDetails.SalesPersonCd = shiptoDetails.Where(x => x.ShipToNo == orderDetails.ShipToNo).FirstOrDefault().SalesPersonCd;
                orderDetails.FullSteelRackInd = shiptoDetails.Where(x => x.ShipToNo == orderDetails.ShipToNo).FirstOrDefault().FullSteelRackInd + shiptoDetails.Where(x => x.ShipToNo == orderDetails.ShipToNo).FirstOrDefault().RepackSteelRackInd; ;


                var result = _mapper.Map<TlCustOrder>(orderDetails);
                result.CreditMemoReasonCd = orderDetails.CreditMemoReasonCd;

                //DEFAULT VALUES               
                result.ContainerChgAmt = 0;
                result.FreightAmt = 0;
                result.FreightSurchargeAmt = 0;
                result.TariffChgAmt = 0;

                //SHIPDT AND INVOICEDT
                string shipDtstr = Convert.ToDateTime(orderDetails.ShipDt).ToUniversalTime().ToString("dd-MMM-yy 00:00:00");
                result.ShipDt = DateTime.Parse(shipDtstr);
                if (orderDetails.InvoiceDt != null)
                {
                    string invoiceDtstr = Convert.ToDateTime(orderDetails.InvoiceDt).ToUniversalTime().ToString("dd-MMM-yy 00:00:00");
                    result.InvoiceDt = DateTime.Parse(invoiceDtstr);
                }

                result.HoldCd = false;
                result.OrigOrderNo = 0;
                result.InvoiceHoldInd = Constants.ACTIVE_IND_N;
                result.InvoicedInd = Constants.ACTIVE_IND_N;
                result.EstimateInd = Constants.ACTIVE_IND_N;
                result.DirectShipCd = Constants.ACTIVE_IND_N;
                result.MiscChgAmt = 0;
                result.AddOn1Amt = 0;
                result.AddOn2Amt = 0;
                result.AddOn3Amt = 0;
                result.LastLoadDt = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                result.OrigCreditMemoCd = orderDetails.CreditMemoCd;
                result.InlandFreightAmt = 0;
                result.DelSurchGstAmt = 0;
                result.DelSurchTaxAmt = 0;
                result.RepackTaxAmt = 0;
                result.RepackGstAmt = 0;
                result.ContainerGstAmt = 0;
                result.ContainerTaxAmt = 0;

                result.RetPalletCd = orderDetails.FullSteelRackInd;
                result.OrderPalletQty = 0;
                result.OrderWgt = 0;
                result.DeliveryDt = orderDetails.ShipDt;
                result.RequestedDt = orderDetails.ShipDt;
                result.LoadSequence = 1;

                result.OrderTakenByNm = await _userEngine.GetCSRInitsbyEmail(emailID);
                result.RemitToNm = CustDetails.CustNm;
                result.RemitToAddr1 = CustDetails.Addr1;
                result.RemitToAddr2 = CustDetails.Addr2;
                result.RemitToCountryCd = CustDetails.CountryCd;
                result.RemitToCityNm = CustDetails.CityNm;
                result.RemitToZipCd = CustDetails.ZipCd;
                result.RemitToStateCd = CustDetails.StateCd;
                result.UserId = await _userService.GetLoggedOnUserId();
                result.SoldToCustNm = CustDetails.CustNm;
                result.SoldToAddr1 = CustDetails.Addr1;
                result.SoldToAddr2 = CustDetails.Addr2;
                result.SoldToAddr3 = CustDetails.Addr3;
                result.SoldToCityNm = CustDetails.CityNm;
                result.SoldToCountryCd = CustDetails.CountryCd;
                result.SoldToStateCd = CustDetails.StateCd;
                result.SoldToZipCd = CustDetails.ZipCd;
                //INSERT LOAD DETAILS
                tlLoad.LoadMaxPallets = shiptoDetails.FirstOrDefault().MaxPalletQty;
                tlLoad.LoadMaxWgt = shiptoDetails.FirstOrDefault().MaxWgtQty;
                tlLoad.UserId = await _userService.GetLoggedOnUserId();
                tlLoad.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                tlLoad.ActiveInd = "Y";
                resLoad = await _orderRepository.SaveLoadDetails(tlLoad);
                result.LoadNo = tlLoad.LoadNo;

                retValue = await _orderRepository.SaveOrderDetails(result);
                //SAVE EXPORT PROFILE DETAILS
                if (orderDetails.OrderTypeCd == Constants.ORDER_TYPECD_EXP)
                {
                    var exportDetails = _orderRepository.GetCustExport((long)orderDetails.ShipToNo);
                    if (exportDetails.Result.Count() != 0)
                    {
                        var exportResult = exportDetails.Result.FirstOrDefault();
                        var resExportDetails = _mapper.Map<TlCustOrderExport>(exportResult);
                        resExportDetails.OrderNo = orderDetails.OrderNo.ToString();
                        resExportDetails.UserId = await _userService.GetLoggedOnUserId();
                        resExportDetails.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                        resExport = await _orderRepository.SaveCustOrderExportDetails(resExportDetails);
                    }
                    else
                        resExport = false;
                }
                //SAVE CUST ORDER PROFILE DATA
                var CustomerDetail = await _customerRepository.GetShipToCustomersById((long)orderDetails.ShipToNo);
                if (CustomerDetail != null)
                {
                    var resCustDetails = _mapper.Map<TlCustOrderProfile>(CustomerDetail);
                    resCustDetails.OrderNo = orderDetails.OrderNo.ToString();
                    resCustDetails.CustNo = (int)orderDetails.ShipToNo.Value;
                    resCustDetails.ArNo = orderDetails.ArNo;
                    resCustDetails.TopsCode = orderDetails.TopsCode;
                    resCustDetails.UserId = await _userService.GetLoggedOnUserId();
                    resCustDetails.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                    if (CustDetails != null)
                    {
                        resCustDetails.InvoicingFormat = CustDetails.InvoiceFormatCd;
                        resCustDetails.CreditMgrNm = CustDetails.CreditMgrNm;
                        resCustDetails.CreditRatingCd = CustDetails.CreditRatingCd;
                    }
                    resExport = await _orderRepository.SaveCustOrderDetails(resCustDetails);
                }
                else
                    resExport = false;

                // SAVE RBC NOTES OF CUSTOMER
                var CustomerNotes = await _customerRepository.GetMasterAndShipTOCustomerNotes((long)orderDetails.CustNo, (long)orderDetails.ShipToNo);
                // var CustomerNotes = await _orderRepository.GetCustomerNoteXrefDetails((long)orderDetails.CustNo, (long)orderDetails.ShipToNo);
                var RBCNotes = await _customerRepository.GetRBCCustomerNoteDetails();
                RBCNotes = from cn in CustomerNotes
                           join rn in RBCNotes on cn.CustNoteId equals rn.CustNoteId
                           select rn;
                var CustRBCNotes = new List<TlCustOrderCmnt>();
                var extraLineNo = 1;
                if (RBCNotes != null && RBCNotes.Count() > 0)
                {
                    foreach (TlCustomerNotes custNotes in RBCNotes)
                    {
                        var custOrderRBCNotes = new TlCustOrderCmnt();
                        custOrderRBCNotes.OrderNo = orderDetails.OrderNo.ToString();
                        custOrderRBCNotes.LineNo = 99999;
                        custOrderRBCNotes.CmntTypeCd = ":::";
                        custOrderRBCNotes.ExtraLineNo = extraLineNo;
                        custOrderRBCNotes.CmntText = custNotes.Note;
                        custOrderRBCNotes.UserId = await _userService.GetLoggedOnUserId();
                        custOrderRBCNotes.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                        CustRBCNotes.Add(custOrderRBCNotes);
                        extraLineNo++;
                    }
                    await _orderRepository.SaveOrderNotesRBC(CustRBCNotes.ToList());
                }
                orderDetailsAltViewModel.OrderNo = orderDetails.OrderNo;
                if (resExport == true && retValue == true && resLoad == true)
                    return orderDetailsAltViewModel;
                else
                if (retValue == true && resLoad == true)
                    return orderDetailsAltViewModel;
                else
                    return orderDetailsAltViewModel;
            }
            return orderDetailsAltViewModel;
        }

        public async Task<(List<BuildLoadViewModel> orders, string errorMsg)> GetOrdersByLoadNO(int loadNo)
        {
            if (loadNo > 0)
            {
                var loadDtls = await _orderRepository.GetLoadDetailsByLoadNo(loadNo);
                if (loadDtls == null)
                    return (null, Constants.MESSAGE_NO_LOAD_AVAILABLE);
                if (loadDtls.ActiveInd == Constants.ACTIVE_IND_N)
                    return (null, Constants.MESSAGE_INACTIVE_LOAD);

                var orders = await _orderRepository.GetOrdersByLoadNo(loadNo);
                var unwantedOrderStatus = orders.Where(x => x.OrderStatusCd == Constants.ORDERSTATUSADDON || x.OrderStatusCd == Constants.ORDERSTATUSTRANSMITTED
                  || x.OrderStatusCd == Constants.ORDERSTATUSSHIPPED);
                if (unwantedOrderStatus.Any())
                    return (null, Constants.MESSAGE_BUILD_LOAD_STATUS);
                if (orders.Any())
                {
                    var abvNames = await _orderRepository.GetCustomerAbvName();

                    var lstOrder = orders.Select(x => new BuildLoadViewModel()
                    {
                        OrderNo = x.OrderNo,
                        LoadNumber = x.LoadNo,
                        Sequence = x.LoadSequence,
                        OldShipToNo = x.OldShipToNo,
                        CustAbvName = abvNames.Where(y => y.OrderNo == x.OrderNo).FirstOrDefault()?.CustAbvName,
                        ShipToNo = x.ShipToNo
                    }).ToList();
                    return (lstOrder, string.Empty);
                }
                else
                    return (null, Constants.MESSAGE_NO_ORDER_LOAD);
            }
            else
                return (null, string.Empty);
        }

        public async Task<string> ValidateOrders(List<string> lstOrderNo, int locNo)
        {

            if (lstOrderNo.Any())
            {
                string strErrorMsg = string.Empty;
                var orders = await _orderRepository.GetOpenOrderByOrderNo(lstOrderNo);
                //CHECK FOR ORDERS FROM SAME LOC
                var locOrders = orders.Where(x => x.LocNo != locNo).Select(y => y.OrderNo).ToList();
                if (locOrders.Any())
                {
                    return "Orders " + string.Join(",", locOrders) + " are from different location";
                }
                var aimbocsCheck = await CheckAimbocsProcessingFlag(lstOrderNo);
                if (!string.IsNullOrEmpty(aimbocsCheck))
                    return aimbocsCheck;
                foreach (var item in orders)
                {
                    var order = orders.Where(x => x.OrderNo == item.OrderNo && (x.RoutingDesc == "TRUCKLOAD" || x.RoutingDesc == "LTL")).ToList();
                    if (order.Any())
                    {
                        if (order.FirstOrDefault().CreditMemoReasonCd != null)
                            return "Order(" + item.OrderNo + ") is either Credit/Debit Memo";
                        if (order.FirstOrDefault().RoutingDesc == "TRUCKLOAD")
                        {
                            if (order.FirstOrDefault().OrderStatusCd != Constants.ORDERSTATUSOPTIMIZED && order.FirstOrDefault().OrderStatusCd != Constants.ORDERSTATUSSCHEDULED)
                                return "The status of the Order(" + item.OrderNo + ") is not OPTIMIZED or SCHEDULED";
                        }
                        else
                        {
                            if (order.FirstOrDefault().OrderStatusCd != Constants.ORDERSTATUSRELEASED && order.FirstOrDefault().OrderStatusCd != Constants.ORDERSTATUSSCHEDULED)
                                return "The status of the Order(" + item.OrderNo + ") is not RELEASED or SCHEDULED";
                        }
                        var load = await _orderRepository.GetLoadDetailsByLoadNo(item.LoadNo);
                        if (load == null)
                            return "There is no aimbocs data for this order (" + item.OrderNo + ")";
                    }
                    else
                    {
                        return "The Order " + item.OrderNo + " routing is not TRUCKLOAD or LTL";
                    }
                }
                var validOrderNo = orders.Select(x => x.OrderNo).ToList();
                var invalidOrderNo = lstOrderNo.Where(x => !validOrderNo.Contains(x));
                if (invalidOrderNo.Any())
                    return strErrorMsg = "The  order(" + string.Join(",", invalidOrderNo.ToArray()) + ") does not exist";
                return strErrorMsg;
            }
            return string.Empty;
        }
        public async Task<(BuildLoadSummary buildLoad, string errorMsg)> BuilLoadPreview(int locNo, List<BuildLoadPrevInputViewModel> orders, int loadNo, BuildLoadSorting filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            string errorMsg = await ValidateOrders(orders.Select(x => x.OrderNo).ToList(), locNo);
            if (!string.IsNullOrEmpty(errorMsg))
                return (null, errorMsg);


            var buildLoadListSummary = new BuildLoadSummary();
            List<TlCustOrder> objCustOrderDetail = new List<TlCustOrder>();
            List<BuildLoadSorting> oLoad = new List<BuildLoadSorting>();
            var orderDetail = await _orderRepository.GetOpenOrderByOrderNo(orders.Select(x => x.OrderNo).ToList());
            if (orderDetail.Any())
            {
                foreach (var orderDetails in orderDetail)
                {
                    var lstParts = await _orderRepository.GetCustOrderPartInfo(orderDetails.OrderNo);
                    //If order has no part or order qty 0 then don't show this order
                    bool validPartAvailable = lstParts.Any(x => x.OrderQty > 0);
                    if (validPartAvailable)
                    {
                        var loadDetails = await _orderRepository.GetAIMBOCSFromTlLoad(orderDetails.LoadNo);
                        var loadOrderDetails = await _orderRepository.GetAIMBOCSDetails(orderDetails.OrderNo);

                        if (loadDetails.Any() && loadOrderDetails.Any())
                        {
                            var custShipToDetails = await _orderRepository.GetAltHeaderInfo(orderDetails.ShipToNo);
                            var abvNames = await _orderRepository.GetCustomerAbvName();
                            var CustNm = abvNames.Where(x => x.OrderNo == orderDetails.OrderNo).FirstOrDefault().CustAbvName;

                            var result = (new BuildLoadSorting
                            {
                                OrderNo = orderDetails.OrderNo,
                                LoadNo = loadNo,
                                Mode = orderDetails.RoutingDesc == Constants.ROUTINGDESC_TRUCKLOAD ? "TL" : "LTL",
                                ShiptoAddress = custShipToDetails.FirstOrDefault().CityNm + "," + custShipToDetails.FirstOrDefault().StateCd,
                                PackersEstimated = orderDetails.EstimatedPackers,
                                OrderPalletQty = orderDetails.OrderPalletQty,
                                OrderWeight = orderDetails.OrderWgt,
                                ShedulePackDt = orderDetails.ScheduleDt,
                                Sequence = orders.Where(x => x.OrderNo == orderDetails.OrderNo).FirstOrDefault().Sequence,
                                AimbocsProcessing = orderDetails.AimbocsProcessing,
                                RouteNumber = 1,
                                CustKeyword = custShipToDetails.FirstOrDefault().OldShipToNo,
                                CustNm = CustNm
                            });
                            oLoad.Add(result);
                            buildLoadListSummary.TotalPallet += Convert.ToInt32(orderDetails.OrderPalletQty);
                            buildLoadListSummary.TotalWeight += Convert.ToInt32(orderDetails.OrderWgt);
                            buildLoadListSummary.TotalPackers += orderDetails.EstimatedPackers;
                        }
                    }

                }
                if (filters.OrderNo != null || filters.ShiptoAddress != null || filters.Mode != null || filters.OrderPalletQty != null
                    || filters.OrderWeight != null || filters.PackersEstimated != null || filters.CustNm != null || filters.CustKeyword != null)
                {
                    oLoad = oLoad.Where(x => filters.OrderNo != null && x.OrderNo != null && x.OrderNo.Contains(filters.OrderNo) || filters.OrderNo == null)
                        .Where(x => filters.ShiptoAddress != null && x.ShiptoAddress != null && x.ShiptoAddress.Contains(filters.ShiptoAddress) || filters.ShiptoAddress == null)
                        .Where(x => filters.Mode != null && x.Mode != null && x.Mode.Contains(filters.Mode) || filters.Mode == null)
                        .Where(x => filters.OrderPalletQty != null && x.OrderPalletQty != null && x.OrderPalletQty == filters.OrderPalletQty || filters.OrderPalletQty == null)
                        .Where(x => filters.OrderWeight != null && x.OrderWeight != null && x.OrderWeight == filters.OrderWeight || filters.OrderWeight == null)
                        .Where(x => filters.PackersEstimated != null && x.PackersEstimated != null && x.PackersEstimated == filters.PackersEstimated || filters.PackersEstimated == null)
                        .Where(x => filters.CustKeyword != null && x.CustKeyword != null && x.CustKeyword.Contains(filters.CustKeyword) || filters.CustKeyword == null)
                        .Where(x => filters.CustNm != null && x.CustNm != null && x.CustNm.Contains(filters.CustNm) || filters.CustNm == null)
                        .ToList();
                }


                var orderByProperty = typeof(BuildLoadSorting).GetProperty(sortColumn);
                var pagedData = PagedList<BuildLoadSorting>.ToPagedList(oLoad, pageNumber,
                1000, sortOrder, x => orderByProperty.GetValue(x));

                PagingMetadata pagingMetadata = new PagingMetadata()
                {
                    CurrentPage = pagedData.CurrentPage,
                    HasNext = pagedData.HasNext,
                    HasPrevious = pagedData.HasPrevious,
                    PageSize = pagedData.PageSize,
                    TotalCount = pagedData.TotalCount,
                    TotalPages = pagedData.TotalPages
                };
                buildLoadListSummary.buildLoadListview = pagedData;
                buildLoadListSummary.pagingMetaDataForBuildLoad = pagingMetadata;

                return (buildLoadListSummary, string.Empty);
            }

            return (null, string.Empty);
        }

        public async Task<(string Message, int LoadNo)> SaveBuildLoadDetails(List<BuildLoadSorting> orderList, int loadNo, int locNo)
        {
            List<string> lstOrderNo = new List<string>();
            string userId = await _userService.GetLoggedOnUserId();
            try
            {
                if (orderList.Count > 0)
                {
                    #region Build load Validation
                    var validatePacker = orderList.Where(x => x.PackersEstimated == null).Select(x => x.PackersEstimated).ToList();
                    if (validatePacker?.Count() > 0)
                        return ("Cant Build a load because the Packers Estimated is not available for one of the orders.", 0);
                    var validateList = orderList.GroupBy(x => (x.RouteNumber));
                    foreach (var item in validateList)
                    {
                        int routeCount = item.Count();
                        int modeCount = item.GroupBy(x => (x.Mode)).Select(x => x).FirstOrDefault().Count();
                        int scheduleDtCount = item.GroupBy(x => (x.ShedulePackDt.Value.Date)).Select(x => x).FirstOrDefault().Count();
                        // int arivalTimeCount = item.GroupBy(x => (x.ArrivalTime)).Select(x => x).FirstOrDefault().Count();
                        if (modeCount != routeCount || scheduleDtCount != routeCount)
                        {
                            return ("Mode and Scheduled Pack Date should be same for all Orders in the Load.", 0);
                        }
                        var sequenceObjesct = item.OrderBy(x => x.Sequence).GroupBy(x => x.Sequence).Select(x => x.First());
                        var sequenceNumbers = sequenceObjesct.Select(x => x.Sequence).ToList();
                        for (int i = 1; i <= sequenceNumbers.Count(); i++)
                        {
                            if (i != sequenceNumbers[i - 1])
                            {
                                return ("The Load Sequences are not in Order", 0);
                            }
                        }
                        var duplicate = orderList.GroupBy(x => (x.RouteNumber, x.Sequence)).Where(x => x.Count() > 1).Select(x => x).ToList();
                        if (duplicate.Any())
                            return ("Load has duplicate Load Sequences, Please fix it.", 0);
                    }

                    var dateRanges = orderList.GroupBy(x => x.ShedulePackDt?.ToString("dd-MMM-yy"))
                        .Select(x => new
                        {
                            count = x.Sum(y => y.PackersEstimated),
                            x.Key
                        }).ToList();

                    foreach (var item in dateRanges)
                    {
                        var getPackerAvailable = await _orderRepository.GetAvailablePackersByDate(item.Key, locNo);
                        var todayorderList = await _orderRepository.GetEstimatedSum(item.Key, locNo);
                        var dateRange = todayorderList.GroupBy(x => x.ScheduleDt?.ToString("dd-MMM-yy"))
                            .Select(x => new
                            {
                                count = x.Sum(y => y.EstimatedPackers)
                            }).ToList();

                        decimal? total = dateRange.Count + item.count;
                        if (getPackerAvailable.Count() <= 0)
                        {
                            return ("Packers Not Available for date " + item.Key + "", 0);
                        }
                        else if (getPackerAvailable?.FirstOrDefault().Serviciblity == "0")
                        {
                            return ("Packers Service Not Available for date " + item.Key + "", 0);
                        }

                        if (getPackerAvailable.Count() > 0)
                        {
                            if (getPackerAvailable?.FirstOrDefault().AvailablePackers <= 0 && getPackerAvailable?.FirstOrDefault().Serviciblity != "0")
                            {
                                return ("Packers Not Available for date " + item.Key + "", 0);
                            }
                            else if (getPackerAvailable?.FirstOrDefault().AvailablePackers < total)
                            {
                                return ("Packers Not Available for date " + item.Key + "", 0);
                            }
                        }
                    }
                    #endregion

                    #region Save ,Update ,Delete Functionality

                    _orderRepository.TransactionBegin();

                    //Get Newly added Order                    
                    var availableOrderInDb = await _orderRepository.GetOrdersByLoadNo(loadNo);
                    var availableOrderInUI = orderList.Where(x => x.LoadNo > 0).Select(x => x.OrderNo).ToList();
                    var deletedOrderFromLoad = availableOrderInDb.Where(x => !availableOrderInUI.Contains(x.OrderNo));
                    lstOrderNo.AddRange(deletedOrderFromLoad.Select(x => x.OrderNo).ToList());
                    lstOrderNo.AddRange(orderList.Select(x => x.OrderNo).ToList());
                    if (loadNo > 0)
                    {

                        //Deleted order
                        if (deletedOrderFromLoad.Any())
                        {
                            foreach (var item in deletedOrderFromLoad)
                            {
                                var order = await _orderRepository.GetOrderByOrderNo(item.OrderNo);
                                int newLoadNo = await CreateLoad((long)item.ShipToNo);
                                order.OrderStatusCd = order.RoutingDesc == Constants.ROUTINGDESC_TRUCKLOAD ? Constants.ORDERSTATUSOPTIMIZED :
                                    order.RoutingDesc == Constants.ROUTINGDESC_LTL ? Constants.ORDERSTATUSRELEASED : order.OrderStatusCd;
                                order.LoadNo = newLoadNo;
                                order.UpdateUserId = userId;
                                order.LoadSequence = 1;
                                order.UpdateDate = await _convertDate.ConvertToEasternTime(DateTime.UtcNow);
                                await _orderRepository.UpdateOrder(order);
                            }
                        }
                    }
                    //Create New build load
                    int newLoadNO = 0;
                    if (orderList.Any() && loadNo == 0)
                    {
                        TlLoad objLoad = new TlLoad();
                        objLoad.RouteNumber = 1;
                        objLoad.ActiveInd = "Y";
                        objLoad.LoadMaxPallets = Constants.LOAD_MAX_PALLETS;
                        objLoad.LoadMaxWgt = Constants.LOAD_MAX_WEIGHT;
                        if (orderList.FirstOrDefault().ArrivalTime != null)
                        {
                            DateTime parseDate;
                            if (DateTime.TryParseExact(orderList.FirstOrDefault().ArrivalTime?.ToString("hh:mm tt"), "hh:mm tt", null, DateTimeStyles.None, out parseDate))
                                objLoad.ArrivalTime = parseDate;
                        }

                        objLoad.Carrier = orderList.FirstOrDefault().Carrier;
                        objLoad.BookingNo = orderList.FirstOrDefault().BookingNumber;
                        objLoad.UserId = userId;
                        objLoad.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                        await _orderRepository.SaveLoadDetails(objLoad);
                        newLoadNO = objLoad.LoadNo;
                    }
                    foreach (var item in orderList)
                    {
                        var order = await _orderRepository.GetOrderByOrderNo(item.OrderNo);
                        if (loadNo == 0)
                        {
                            order.LoadNo = newLoadNO;
                        }
                        else
                            order.LoadNo = loadNo;
                        order.LoadSequence = item.Sequence;
                        string scheduleDatestr = Convert.ToDateTime(item.ShedulePackDt).ToUniversalTime().ToString("dd-MMM-yy 00:00:00");
                        order.ScheduleDt = DateTime.Parse(scheduleDatestr);

                        if (item.Mode == "TL")
                        {
                            order.RoutingDesc = Constants.ROUTINGDESC_TRUCKLOAD;
                        }
                        else if (item.Mode == "LTL")
                            order.RoutingDesc = Constants.ROUTINGDESC_LTL;

                        order.EstimatedPackers = item.PackersEstimated;
                        order.OrderStatusCd = Constants.ORDERSTATUSSCHEDULED;
                        order.UpdateUserId = userId;
                        order.UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                        await _orderRepository.UpdateOrder(order);

                    }


                    _orderRepository.CommitTransaction();

                    string strOrders = string.Join(",", lstOrderNo.ToArray());

                    await GetScheduleCSV(strOrders);
                    await SendOrderDetailsToAimbocs(strOrders);
                    //Pricing Job
                    await SendOrdersforPricing(strOrders);
                    return ("Success", loadNo > 0 ? loadNo : newLoadNO);
                    #endregion
                }
            }
            catch (Exception)
            {
                _orderRepository.RollBackTransaction();
            }
            return (Constants.MESSAGE_ERROR, 0);

        }
        private async Task<int> CreateLoad(long shipToNo)
        {
            var userId = await _userService.GetLoggedOnUserId();
            var shipTO = await _customerRepository.GetShipToCustomersById(shipToNo);
            TlLoad load = new TlLoad();
            load.ActiveInd = Constants.ACTIVE_IND_Y;
            load.LoadMaxPallets = shipTO.MaxPalletQty;
            load.LoadMaxWgt = shipTO.MaxWgtQty;
            load.UserId = userId;
            load.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
            //load.LoadNo = GenerateNewLoadNumber().Result;
            var loadResult = await _orderRepository.SaveLoadDetails(load);
            return load.LoadNo;
        }

        public async Task<bool> InsertPartforCreditMemo(CreateOrderLineViewModel orderLine)
        {
            bool retresult = false;
            bool addCanPartComments = false;

            if (orderLine != null)
            {
                var orderHeader = await _orderRepository.GetOrderByOrderNo(orderLine.OrderNo);

                var partMasterResultSet = await _orderRepository.GetMasterPartById(orderLine?.PartNo);
                var result = _mapper.Map<TlCustOrderPart>(orderLine);

                if (partMasterResultSet.Any())
                {
                    result.PartDesc = partMasterResultSet.FirstOrDefault().PartDesc;
                    result.ArgPartNo = orderLine.PartNo;
                    result.OrigPartNo = result.PartNo;
                    result.PartUidNo = partMasterResultSet.FirstOrDefault().PartUidNo;
                }
                else
                {
                    result.PartNo = orderLine.PartNo;
                    result.PartDesc = orderLine.PartNo;
                    result.OrigPartNo = result.PartNo;
                }

                result.PrismPrice = orderLine.PrismPrice;
                result.TlPrice = orderLine.PrismPrice;
                var orderDetail = await _orderRepository.GetOrderByOrderNo(orderLine.OrderNo);
                result.LineNo = (short)await GenerateNewLineOrderNumber(orderLine.OrderNo);
                result.CreditMemoReasonCd = orderDetail.CreditMemoReasonCd;
                result.ItemCustDestCd = orderDetail.CustDestCd;
                result.ItemDestCd = orderDetail.DestCd;
                result.ItemProgramId = orderDetail.ProgramId;
                result.UserId = await _userService.GetLoggedOnUserId();
                result.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                result.ExtraLineNo = 0;
                result.LineCreditInd = "Y";
                result.RejObsUnitAmt = 0;
                result.LineOfBusinessCd = "ARG";
                result.AddOnPartInd = Constants.ACTIVE_IND_N;
                result.CommentInd = Constants.ACTIVE_IND_N;
                result.RejObsPct = 0;

                //PRICE NO RELATED DATA
                var masterCust = _customerRepository.GetCustomerById((long)orderHeader.CustNo).Result;
                if (masterCust != null)
                {
                    result.RejObsCd = masterCust.RejObsInd;
                    result.PriceNo = masterCust.PriceNo;
                    if (result.PriceNo != null)
                    {
                        if (result.PartUidNo != null)
                        {
                            var priceInfo = await _orderRepository.GetSPAPrice((int)result.PriceNo, (int)result.PartUidNo);
                            priceInfo = priceInfo.OrderByDescending(x => x.EffDt);
                            if (priceInfo.Any())
                            {
                                result.PriceCd = priceInfo.FirstOrDefault().PriceTypeCd;
                                result.SpaPriceEffDt = priceInfo.FirstOrDefault().EffDt;
                                result.SpaRejObsInd = priceInfo.FirstOrDefault().RegObsInd;
                                result.VolBreakQty = (short)priceInfo.FirstOrDefault().VolBreakQty;
                            }
                        }
                    }
                }

                if (result.PartUidNo != null)
                {
                    var custShiptoDtls = await _customerRepository.GetShipToCustomersById((long)orderHeader.ShipToNo);
                    //UPDATE THE CAN VERSIONS OF THE PART IF THE PART IS SUNDRY AND CUSTOMER IS CANADIAN 
                    if ((partMasterResultSet.FirstOrDefault().PartGroupCd == "S") && (custShiptoDtls.salesRespCd == 2 || custShiptoDtls.salesRespCd == 3 || custShiptoDtls.salesRespCd == 8))
                    {
                        var usCanPartDtls = _orderRepository.GetUsCanPartsXref((int)result.PartUidNo).Result;
                        if (usCanPartDtls.Any())
                        {
                            result.CanArgPartNo = usCanPartDtls.FirstOrDefault().CanArgPartNo;
                            result.CanPartUidNo = usCanPartDtls.FirstOrDefault().CanPartUidNo;
                            addCanPartComments = true;
                        }
                    }
                }

                // QAUANTITY REMAINS -VE FOR CREDIT MEMO , +VE FOR DEBIT MEMO
                if (orderHeader.CreditMemoCd == "Y" && orderHeader.CreditMemoReasonCd != null)
                {
                    result.ReleaseQty = orderLine.OrigOrderQty * -1;
                    result.OrderQty = (short?)((short)orderLine.OrigOrderQty * -1);
                    result.ShipQty = (short?)((short)orderLine.OrigOrderQty * -1);
                    result.TotShipQty = (short?)((short)orderLine.OrigOrderQty * -1);
                    result.CreditQty = (short?)((short)orderLine.OrigOrderQty * -1);
                    result.OrigOrderQty = orderLine.OrigOrderQty * -1;
                }
                else
                {
                    result.ReleaseQty = orderLine.OrigOrderQty;
                    result.OrderQty = (short)orderLine.OrigOrderQty;
                    result.ShipQty = (short)orderLine.OrigOrderQty;
                    result.TotShipQty = (short)orderLine.OrigOrderQty;
                    result.CreditQty = (short)orderLine.OrigOrderQty;
                    result.OrigOrderQty = orderLine.OrigOrderQty;
                }
                retresult = await _orderRepository.SaveOrderLine(result);
                if (!string.IsNullOrEmpty(orderLine.ClosedOrderNo) && orderLine.ClosedLineNo != null && orderLine.ClosedLineNo != 0)
                {
                    orderDetail.OrigOrderNo = Convert.ToInt32(orderLine.ClosedOrderNo);
                    await _orderRepository.UpdateOrder(orderDetail);
                    var closedOrder = await _orderRepository.GetClosedOrderByOrderNumber(orderLine.ClosedOrderNo);
                    if (closedOrder.Any())
                    {
                        int? locNo = closedOrder.FirstOrDefault().LocNo;
                        string cmntText1 = string.Format("FRM:O    {0}    I  {1} L {2}", orderLine.ClosedOrderNo,
                            closedOrder.FirstOrDefault().InvoiceNo.ToString().Replace(Convert.ToString(locNo), ""), Convert.ToString(orderLine.ClosedLineNo));
                        string cmntText2 = string.Format("FROM:INVOICE DATE {0}", closedOrder.FirstOrDefault().InvoiceDt.Value.ToString("MM/dd/yyyy"));
                        await CreateComments(orderDetail.OrderNo, cmntText1, result.LineNo, 1);
                        await CreateComments(orderDetail.OrderNo, cmntText2, result.LineNo, 2);
                    }
                }
                //ADD COMMENTS FOR CANADIAN SUNDRY PARTS
                if (addCanPartComments)
                {
                    int extLineNo = (int)await GenerateNewCustOrderCmntNumber(result.OrderNo, result.LineNo);
                    await CreateComments(result.OrderNo, "WILL INVOICE AS " + result.CanArgPartNo, result.LineNo, extLineNo);
                }
            }
            return retresult;

        }
        public async Task<(bool result, string strError)> UpdateCreditMemo(OrderDetailViewModel orderDetails)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            if (orderDetails != null)
            {
                var result = await _orderRepository.GetOrderByOrderNo(orderDetails.OrderNo);
                string[] creditMemoCodes = { "A", "B", "C", "D" };
                bool validPartsCreditReason = creditMemoCodes.Contains(orderDetails.CreditMemoReasonCd);
                bool existingValidCreditReason = creditMemoCodes.Contains(result.CreditMemoReasonCd);
                if (validPartsCreditReason || existingValidCreditReason)
                {
                    var partList = await _orderRepository.GetCustOrderPartInfo(orderDetails.OrderNo);
                    if (partList.Any())
                    {
                        var invalidParts = partList.Where(x => x.PartUidNo == null);
                        if (invalidParts.Any())
                            return (false, "Order has invalid Parts, please delete those parts or change the Credit Memo Reason Cd");
                    }
                }
                var orderEditData = result;
                orderEditData.OrderStatusCd = orderDetails.OrderStatusCd;
                orderEditData.OrderNo = orderDetails.OrderNo;
                orderEditData.ShipToCustNm = orderDetails.shipToCustNm;
                orderEditData.ShipToAddr1 = orderDetails.ShipToAddr1;
                orderEditData.ShipToAddr2 = orderDetails.ShipToAddr2;
                orderEditData.ShipToCityNm = orderDetails.ShipToCityNm;
                orderEditData.ShipToStateCd = orderDetails.ShipToStateCd;
                orderEditData.ShipToCountryCd = orderDetails.ShipToCountryCd;
                orderEditData.ShipToZipCd = orderDetails.ShipToZipCd;
                orderEditData.CustPoNo = orderDetails.CustPoNo;
                orderEditData.PriceTypeCd = orderDetails.PriceTypeCd;
                orderEditData.TermsDiscPct = orderDetails.TermsDiscPct;
                orderEditData.AddOn1Cd = orderDetails.AddOn1Cd;
                orderEditData.AddOn2Cd = orderDetails.AddOn2Cd;
                orderEditData.AddOn3Cd = orderDetails.AddOn3Cd;
                orderEditData.Discount = orderDetails.Discount;
                orderEditData.OrderSourceCd = orderDetails.OrderSourceCode;
                orderEditData.ProgramId = orderDetails.ProgramID;
                orderEditData.DestCd = orderDetails.DestCd;
                orderEditData.CustDestCd = orderDetails.CustDestCd;
                orderEditData.ProgramOrderId = orderDetails.ProgramOrderId;
                orderEditData.CreditMemoCd = orderDetails.CreditDebitInd == "C" ? Constants.CREDIT_MEMO_YES : Constants.CREDIT_MEMO_NO;
                orderEditData.CreditMemoReasonCd = orderDetails.CreditMemoReasonCd;
                orderEditData.PhoneNo = orderDetails.PhoneNo;
                orderEditData.TaxCd = orderDetails.TaxCode;
                orderEditData.UpdateUserId = await _userService.GetLoggedOnUserId();
                orderEditData.UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                orderEditData.ShipDt = DateTime.Parse(Convert.ToDateTime(orderDetails.ShipDt).ToUniversalTime().ToString("dd-MMM-yy 00:00:00"));
                if (orderDetails.InvoiceDt != null)
                    orderEditData.InvoiceDt = DateTime.Parse(Convert.ToDateTime(orderDetails.InvoiceDt).ToUniversalTime().ToString("dd-MMM-yy 00:00:00"));
                var res = await _orderRepository.UpdateOrder(orderEditData);
                orderDetails.ShipToNo = result.ShipToNo;
                var resCustProfile = UpdateCustomerProfile(orderDetails).Result;

                if (orderEditData.OrderTypeCd == Constants.ORDER_TYPECD_EXP)
                {
                    var resExportProfile = UpdateExportProfile(orderDetails).Result;
                    if (resExportProfile == true && resCustProfile == true && res == true)
                        return (true, string.Empty);
                }
                else
                {
                    if (resCustProfile == true && res == true)
                        return (true, string.Empty);
                }

                return (false, string.Empty);

            }
            return (false, "Order Details not found");

        }
        public async Task<bool> UpdateCreditMemoPart(OrderLineViewModel orderLines)
        {
            var orderDetail = await _orderRepository.GetOrderByOrderNo(orderLines.OrderNo);

            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            var updateOrderLineResult = false;
            if (orderLines != null)
            {
                var result = await _orderRepository.GetCustOrderPartInfo(orderLines.OrderNo);
                var orderLineEditData = result.Where(x => x.PartNo == orderLines.PartNo && x.LineNo == orderLines.LineNo).FirstOrDefault();

                var partDetails = await _orderRepository.GetMasterPartById(orderLines.PartNo);
                // QAUANTITY REMAINS -VE FOR CREDIT MEMO , +VE FOR DEBIT MEMO
                if (orderDetail.CreditMemoCd == "Y" && orderDetail.CreditMemoReasonCd != null) // CREDIT MEMO, HENCE -VE
                {
                    orderLineEditData.ReleaseQty = orderLines.OrderQty * -1;
                    orderLineEditData.ShipQty = (short?)((short)orderLines.OrderQty * -1);
                    orderLineEditData.TotShipQty = (short?)((short)orderLines.OrderQty * -1);
                    orderLineEditData.CreditQty = (short?)((short)orderLines.OrderQty * -1);
                    orderLineEditData.OrderQty = (short?)((short)orderLines.OrderQty * -1);
                }
                else
                {
                    orderLineEditData.ReleaseQty = orderLines.OrderQty;
                    orderLineEditData.OrderQty = orderLines.OrderQty;
                    orderLineEditData.ShipQty = (short)orderLines.OrderQty;
                    orderLineEditData.TotShipQty = (short)orderLines.OrderQty;
                    orderLineEditData.CreditQty = (short)orderLines.OrderQty;
                }

                //Order Line
                orderLineEditData.PrismPrice = orderLines.PrismPrice;
                orderLineEditData.TlPrice = orderLines.PrismPrice;
                orderLineEditData.UomCd = orderLines.UomCd;
                orderLineEditData.ItemProgramOrderId = orderLines.ItemProgramOrderId;
                orderLineEditData.ItemPoNo = orderLines.ItemPoNo;
                orderLineEditData.ReleaseQty = orderLines.OrderQty;
                orderLineEditData.UpdateUserId = await _userService.GetLoggedOnUserId();
                orderLineEditData.UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                orderLineEditData.CustPartNo = orderLines.OEMPartNo;
                updateOrderLineResult = await _orderRepository.UpdateOrderLine(orderLineEditData);


            }
            return (updateOrderLineResult);

        }
        public async Task<IEnumerable<CreditMemoReasonViewModel>> GetCreditMemoReasons()
        {
            var validParmList = await _orderRepository.GetValidParmsList();

            var result = validParmList.Where(o => o.ParmNm == Constants.CREDIT_MEMO_REASONS).Select(x => new CreditMemoReasonViewModel() { ReasonDesc = x.ParmCd + " - " + x.ParmDesc, ReasonCd = x.ParmCd }).OrderBy(y => y.ReasonDesc);

            if (result != null && result.Count() > 0)
            {
                return result;
            }
            return null;
        }
        public async Task<string> GetCreditMemoReasonDesc(string creditMemoCd)
        {
            var validParmList = await _orderRepository.GetValidParmsList();
            string result = string.Empty;
            result = validParmList.Where(o => o.ParmNm == Constants.CREDIT_MEMO_REASONS && o.ParmCd == creditMemoCd).Select(x => x.ParmCd + " - " + x.ParmDesc).FirstOrDefault();
            return result;

        }
        public async Task<IEnumerable<PartMasterResultSetViewModel>> GetCreditMemoParts(string creditMemoCd, string partNo)
        {
            if (creditMemoCd != null)
            {
                var creditMemoPartResult = await _orderRepository.GetCreditMemoParts(creditMemoCd, partNo);
                if (creditMemoPartResult != null && creditMemoPartResult.Count() > 0)
                {
                    var creditMemoParts = creditMemoPartResult.Select(x => new PartMasterResultSetViewModel()
                    { ArgPartNo = x.ArgPartNo, PartDesc = x.PartDesc, PriceRequired = x.PriceRequired }).OrderBy(x => x.ArgPartNo);
                    return creditMemoParts;
                }
            }
            return null;
        }

        public async Task<string> ReinvoiceCreditMemo(string orderNo)
        {
            var lstOrder = await _orderRepository.GetClosedOrderByOrderNumber(orderNo);
            var order = lstOrder.FirstOrDefault();
            bool isCreditMemo = order.CreditMemoCd == Constants.ACTIVE_IND_Y;
            try
            {
                _orderRepository.TransactionBegin();
                //Create credit Memo Reinvoice order
                string creditMemoOrderNo = await CreateOrder(order, Constants.ACTIVE_IND_Y, true);
                await CreateReinvoicePart(orderNo, isCreditMemo ? false : true, creditMemoOrderNo);
                await CreateCustOrderProfile(orderNo, creditMemoOrderNo);
                await CreateCustExport(orderNo, creditMemoOrderNo);
                string cmntText1 = isCreditMemo ? "REINVOICE" : "UNINVOICE";
                await CreateComments(creditMemoOrderNo, string.Format("{0} OF ORDER     {1}", cmntText1, orderNo));

                //Create Debit Memo Reinvoice order
                cmntText1 = string.Empty;
                cmntText1 = isCreditMemo ? "UNINVOICE" : "REINVOICE";
                string DebitMemoOrderNo = await CreateOrder(order, Constants.ACTIVE_IND_N, true);
                await CreateReinvoicePart(orderNo, isCreditMemo ? true : false, DebitMemoOrderNo);
                await CreateCustOrderProfile(orderNo, DebitMemoOrderNo);
                await CreateCustExport(orderNo, DebitMemoOrderNo);
                await CreateComments(DebitMemoOrderNo, string.Format("{0} OF ORDER     {1}", cmntText1, orderNo));
                _orderRepository.CommitTransaction();
                await SendOrdersforPricing(creditMemoOrderNo + "," + DebitMemoOrderNo);
                return string.Format("Order ({0}) reinvoiced to new {1},{2}", orderNo, creditMemoOrderNo, DebitMemoOrderNo);
            }
            catch (Exception ex)
            {
                _orderRepository.RollBackTransaction();
                return string.Empty;
            }
        }
        private async Task<bool> CreateReinvoicePart(string orderNo, bool qtyCalculation, string newOrderNo)
        {
            var histParts = await _orderRepository.GetClosedOrderLinesInfo(orderNo);
            if (histParts.Any())
            {
                var userId = await _userService.GetLoggedOnUserId();
                var parts = _mapper.Map<List<TlCustOrderPart>>(histParts);
                parts.ForEach(x =>
                {
                    if (qtyCalculation)
                    {
                        x.OrderQty = (short)(Convert.ToInt32(x.OrderQty) * (-1));
                        x.OrigOrderQty = (short)(Convert.ToInt32(x.OrigOrderQty) * (-1));
                        x.TotShipQty = (short)(Convert.ToInt32(x.TotShipQty) * (-1));
                        x.CreditQty = (short)(Convert.ToInt32(x.CreditQty) * (-1));
                        x.ReleaseQty = (short)(Convert.ToInt32(x.ReleaseQty) * (-1));
                        x.ShipQty = (short)(Convert.ToInt32(x.ShipQty) * (-1));
                    }

                    x.CreditMemoReasonCd = Constants.ACTIVE_IND_Y;
                    x.OrderNo = newOrderNo;
                    x.UserId = userId;
                    x.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                });

                return await _orderRepository.SaveOrderPart(parts);
            }
            return false;
        }
        private async Task<string> CreateOrder(TlCustOrderHist orderHist, string creditMemoCd, bool isCreditMemo = false)
        {

            var newOrder = _mapper.Map<TlCustOrder>(orderHist);
            newOrder.LoadNo = await CreateLoad((long)newOrder.ShipToNo);
            newOrder.OrderNo = await _validate.GenerateNewOrderNumber();
            newOrder.OrigOrderNo = Convert.ToInt32(orderHist.OrderNo);
            newOrder.OrderPrimeNo = Convert.ToInt32(newOrder.OrderNo);
            var parameters = new OracleParameter("result", OracleDbType.Decimal, null, System.Data.ParameterDirection.Output);
            newOrder.InvoiceNo = await _orderRepository.GetInvoiceNextSequenceValue(parameters);
            newOrder.PreInvoiceNo = newOrder.InvoiceNo;
            newOrder.OrderDt = await _convertDate.ConvertToEasternTime(DateTime.UtcNow);
            newOrder.UserId = await _userService.GetLoggedOnUserId();
            newOrder.InsertDt = await _convertDate.ConvertToEasternTime(DateTime.UtcNow);
            newOrder.CreditMemoCd = creditMemoCd;
            if (isCreditMemo)
                newOrder.OrderStatusCd = Constants.ORDERSTATUSHOLD;
            else
            {
                newOrder.OrderStatusCd = Constants.ORDERSTATUSSHIPPED;
            }
            newOrder.CreditMemoReasonCd = Constants.ACTIVE_IND_Y;


            var emailID = await _userService.GetLoggedOnUserEmailId();
            newOrder.OrderTakenByNm = await _userEngine.GetCSRInitsbyEmail(emailID);
            newOrder.AimbocsProcessing = Constants.ACTIVE_IND_N;
            newOrder.CreditMemoCd = creditMemoCd;
            newOrder.InvoicedInd = "N";
            newOrder.InvoiceHoldInd = "N";
            newOrder.HoldCd = false;
            newOrder.InvoicePdfCreateDt = null;
            newOrder.InvoicePdfFileNm = null;
            newOrder.InvoicePdfProcDt = null;
            newOrder.InvoicePrintDt = null;
            newOrder.InvoiceDt = null;
            newOrder.RevealPdfCreateDt = null;
            newOrder.RevealPdfFileNm = null;
            newOrder.AcctDt = null;
            newOrder.ShipAcctDt = null;
            newOrder.BatchProcessInd = Constants.ACTIVE_IND_N;
            newOrder.LastLoadDt = await _convertDate.ConvertToEasternTime(DateTime.UtcNow);
            newOrder.GstTaxAmt = orderHist.GstTaxAmt == null ? null : orderHist.GstTaxAmt * -1;
            newOrder.GstTaxPct = orderHist.GstTaxPct == null ? null : orderHist.GstTaxPct * -1;
            newOrder.ContainerChgAmt = orderHist.ContainerChgAmt == 0 ? 0 : orderHist.ContainerChgAmt * -1;
            newOrder.FreightAmt = orderHist.FreightAmt == 0 ? 0 : orderHist.FreightAmt * -1;
            newOrder.FreightSurchargeAmt = orderHist.FreightSurchargeAmt == 0 ? 0 : orderHist.FreightSurchargeAmt * -1;
            newOrder.RepackHandlingFeeAmt = orderHist.RepackHandlingFeeAmt == null ? null : orderHist.RepackHandlingFeeAmt * -1;
            newOrder.SalesTaxAmt = orderHist.SalesTaxAmt == null ? null : orderHist.SalesTaxAmt * -1;
            newOrder.TariffChgAmt = orderHist.TariffChgAmt == 0 ? 0 : orderHist.TariffChgAmt * -1;
            newOrder.TransChgAmt = orderHist.TransChgAmt == null ? null : orderHist.TransChgAmt * -1;
            newOrder.TransChgUnitAmt = orderHist.TransChgUnitAmt == null ? null : orderHist.TransChgUnitAmt * -1;
            await _orderRepository.SaveOrder(newOrder);
            return newOrder.OrderNo;

        }

        private async Task<bool> CreateCustOrderProfile(string oldOrderNo, string newOrderNo)
        {
            var orderPrfileHistory = await _orderRepository.GetCustOrderProfileHistById(oldOrderNo);
            if (orderPrfileHistory != null)
            {
                var orderPrfile = _mapper.Map<TlCustOrderProfile>(orderPrfileHistory);
                orderPrfile.UserId = await _userService.GetLoggedOnUserId();
                orderPrfile.InsertDate = await _convertDate.ConvertToEasternTime(DateTime.UtcNow);
                orderPrfile.OrderNo = newOrderNo;
                orderPrfile.ActiveInd = Constants.ACTIVE_IND_Y;
                return await _orderRepository.SaveCustOrderDetails(orderPrfile);
            }
            return false;
        }

        private async Task<bool> CreateCustExport(string oldOrderNo, string newOrderNo)
        {
            var exportHist = await _orderRepository.GetCustOrderExportHist(oldOrderNo);
            if (exportHist.Any())
            {
                var export = _mapper.Map<TlCustOrderExport>(exportHist.FirstOrDefault());
                export.OrderNo = newOrderNo;
                export.ActiveInd = Constants.ACTIVE_IND_Y;
                export.UserId = await _userService.GetLoggedOnUserId();
                export.InsertDate = await _convertDate.ConvertToEasternTime(DateTime.UtcNow);
                return await _orderRepository.SaveCustOrderExportDetails(export);
            }
            return false;
        }

        private async Task<bool> CreateComments(string orderNo, string text, int lineNo = 0, int extraLineNo = 0)
        {
            TlCustOrderCmnt cmnt = new TlCustOrderCmnt();
            cmnt.OrderNo = orderNo;
            cmnt.LineNo = lineNo == 0 ? 99999 : lineNo;
            cmnt.ExtraLineNo = extraLineNo;
            cmnt.CmntTypeCd = "/";
            cmnt.CmntText = text;
            cmnt.UserId = await _userService.GetLoggedOnUserId();
            cmnt.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
            return await _orderRepository.SaveCustOrderCmnt(cmnt);

        }
        private async Task<string> CheckAimbocsProcessingFlag(List<string> lstOrderNos)
        {
            string result = string.Empty;
            if (lstOrderNos.Any())
            {
                var orderList = await _orderRepository.GetOpenOrderByOrderNo(lstOrderNos);
                if (orderList.Any())
                {
                    var ordersAimbocs = orderList.Where(x => x.AimbocsProcessing == "Y").Select(y => y.OrderNo).ToList();
                    if (ordersAimbocs.Any())
                        result = "AIMBOCS still running for Orders " + string.Join(",", ordersAimbocs.ToArray());
                }
            }
            return result;
        }
        public async Task<PartQtyViewModel> GetPartQtyInfo(string partNo, int locNo)
        {
            var partMaster = await _orderRepository.GetMasterPartById(partNo);
            if (partMaster.Any())
            {
                var lstInventory = await _orderRepository.GetPartInventoryByPartUidNo(partMaster.FirstOrDefault().PartUidNo, locNo);
                var qtyDetail = new PartQtyViewModel()
                {
                    OnHandQty = lstInventory.Where(y => y.PartUidNo == partMaster.FirstOrDefault().PartUidNo).FirstOrDefault()?.OnHandQty,
                    AvailableQty = lstInventory.Where(y => y.PartUidNo == partMaster.FirstOrDefault().PartUidNo).FirstOrDefault()?.OnHandQty
                    - lstInventory.Where(y => y.PartUidNo == partMaster.FirstOrDefault().PartUidNo).FirstOrDefault()?.AssignedQty
                };
                return qtyDetail;
            }
            return null;
        }

        public async Task<ClosedOrderPartsSummary> GetClosedOrderPartCreditMemo(int locNo, long custNo, int orderNo, string partNo, ClosedOrderPartsCreditMemo filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            IEnumerable<TlCustOrderHist> closedOrder;
            IEnumerable<TlCustOrderPartHist> allClosedOrderPart = new List<TlCustOrderPartHist>();
            List<string> lstOrderNo = new List<string>();
            ClosedOrderPartsSummary partSummary = new ClosedOrderPartsSummary();


            var openOrder = await _orderRepository.GetOrderByOrderNo(orderNo.ToString());
            string memoCd = openOrder.CreditMemoCd == Constants.CREDIT_MEMO_YES ? Constants.CREDIT_MEMO_NO : Constants.CREDIT_MEMO_YES;
            if (openOrder != null && openOrder.OrigOrderNo != null && openOrder.OrigOrderNo != 0)
            {
                closedOrder = await _orderRepository.GetClosedOrderByOrderNumber(openOrder.OrigOrderNo.ToString());
                closedOrder = closedOrder.Where(x => x.LocNo == locNo);
                var closedPart = await _orderRepository.GetClosedOrderLinesInfo(openOrder.OrigOrderNo.ToString());
                allClosedOrderPart = closedPart.Where(x => x.PartNo == partNo && x.OrderQty != 0);
                if (!closedOrder.Any() || !allClosedOrderPart.Any())
                    return null;
            }
            else
            {
                allClosedOrderPart = await _orderRepository.GetClosedOrderPartForCreditMemoByPartNo(partNo);
                if (!allClosedOrderPart.Any())
                    return null;
                lstOrderNo = allClosedOrderPart.Select(x => x.OrderNo).Distinct().ToList();
                closedOrder = await _orderRepository.GetClosedOrderByOrderNo(lstOrderNo, "ALLSTATUS");
                closedOrder = closedOrder.Where(x => x.LocNo == locNo && x.ShipToNo == custNo && x.CreditMemoCd == memoCd);
            }
            if (closedOrder.Any())
            {
                var closedOrderParts = allClosedOrderPart.Join(closedOrder, p => p.OrderNo, o => o.OrderNo, (p, o) => new ClosedOrderPartsCreditMemo()
                {
                    OrderNo = o.OrderNo,
                    InvoiceNo = Convert.ToInt64(o.InvoiceNo.ToString().Replace(Convert.ToString(o.LocNo), "")),
                    InvoiceDt = o.InvoiceDt,
                    CustPoNo = o.CustPoNo,
                    PartNo = p.PartNo,
                    LineNo = p.LineNo,
                    OrderQty = p.OrderQty,
                    TlPrice = p.TlPrice,
                    UomCd = p.UomCd,
                    OrderDt = o.OrderDt
                }).ToList();

                if (filters.OrderNo != null || filters.InvoiceNo != null || filters.InvoiceDt != null || filters.CustPoNo != null || filters.PartNo != null || filters.LineNo != 0 || filters.OrderQty != null || filters.TlPrice != null || filters.UomCd != null)
                {
                    closedOrderParts = closedOrderParts.Where(x => filters.OrderNo != null && x.OrderNo != null && x.OrderNo.Contains(filters.OrderNo) || filters.OrderNo == null)
                       .Where(x => filters.InvoiceNo != null && x.InvoiceNo != null && x.InvoiceNo.ToString().Substring(3) == filters.InvoiceNo.ToString() || filters.InvoiceNo == null)
                       .Where(x => filters.InvoiceDt != null && x.InvoiceDt != null && x.InvoiceDt == filters.InvoiceDt || filters.InvoiceDt == null)
                       .Where(x => filters.CustPoNo != null && x.CustPoNo != null && x.CustPoNo.Contains(filters.CustPoNo.ToUpper()) || filters.CustPoNo == null)
                       .Where(x => filters.PartNo != null && x.PartNo != null && x.PartNo.Contains(filters.PartNo.ToUpper()) || filters.PartNo == null)
                       .Where(x => filters.UomCd != null && x.UomCd != null && x.UomCd.Contains(filters.UomCd.ToUpper()) || filters.UomCd == null)
                       .Where(x => filters.LineNo != 0 && x.LineNo != 0 && x.LineNo == filters.LineNo || filters.LineNo == 0)
                       .Where(x => filters.TlPrice != null && x.TlPrice != null && x.TlPrice == filters.TlPrice || filters.TlPrice == null)
                       .Where(x => filters.OrderQty != null && x.OrderQty != null && x.OrderQty == filters.OrderQty || filters.OrderQty == null)
                       .ToList();
                }

                var orderByProperty = typeof(ClosedOrderPartsCreditMemo).GetProperty(sortColumn);
                var pagedData = PagedList<ClosedOrderPartsCreditMemo>.ToPagedList(closedOrderParts, pageNumber,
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
                partSummary.ClosedOrderPartsCreditMemo = pagedData;
                partSummary.pagingMetaData = pagingMetadata;
                return partSummary;
            }
            else
                return null;
        }

        public async Task<bool> InsertTlInvtRow(int partUidNo, int? locNo)
        {
            TLInvt invtrow = new TLInvt();
            invtrow.PartUidNo = partUidNo;
            invtrow.AssignedQty = 0;
            invtrow.OnHandQty = 0;
            invtrow.PrevAssignedQty = 0;
            invtrow.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
            invtrow.UserId = await _userService.GetLoggedOnUserId();
            invtrow.LocNo = locNo;
            return await _orderRepository.SaveIlInvt(invtrow);
        }
        public async Task<TransmitOrderSummary> GetTransmitOrderbyOrderNo(int orderNo, string status, string scheduleDt, TransmitOrderFilterViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            var transmitOrder = new List<TransmitOrderViewModel>();
            var objTransmitOrderSummary = new TransmitOrderSummary();
            List<TlCustOrder> objCustOrderDetail = new List<TlCustOrder>();
            var transmitDetails = new List<TransmitLoadNo>();
            int? loadNo = 0;
            if (orderNo == null || orderNo == 0)
                return null;

            if (orderNo > 0)
            {
                var loaddetails = await _orderRepository.GetOrderByOrderNo(orderNo.ToString());
                loadNo = loaddetails?.LoadNo;
                if (loadNo == null || loadNo == 0)
                    return null;

                var orderDetail = await _orderRepository.GetTransmitOrders((int)loadNo, "ALL", null);
                objCustOrderDetail = orderDetail.Where(x => (x.OrderStatusCd == Constants.ORDERSTATUSSCHEDULED || x.OrderStatusCd == Constants.ORDERSTATUSADDON) &&
                x.ShipToNo != null).ToList();
            }
            foreach (TlCustOrder orderDetail in objCustOrderDetail)
            {
                var custShipToDetails = await _orderRepository.GetAltHeaderInfo(orderDetail.ShipToNo);
                var loadDetails = await _orderRepository.GetAIMBOCSFromTlLoad(orderDetail.LoadNo);
                var loadOrderDetails = await _orderRepository.GetAIMBOCSDetails(orderDetail.OrderNo);
                var ordersWithLoadDetails = from a in objCustOrderDetail
                                            join b in loadOrderDetails on a.OrderNo equals b.OrderNo
                                            select a;

                var lstParts = await _orderRepository.GetCustOrderPartInfo(orderDetail.OrderNo);
                //If order has no part or order qty 0 then don't show this order
                bool validPartAvailable = lstParts.Any(x => x.OrderQty > 0);

                if (loadDetails != null && loadDetails.Count() > 0 && ordersWithLoadDetails != null && ordersWithLoadDetails.Count() > 0 && validPartAvailable)
                {
                    var TransmitOrderDetails = (new TransmitLoadNo
                    {
                        LoadNo = (int)orderDetail.LoadNo.GetValueOrDefault(),
                        OrderNo = orderDetail.OrderNo,
                        CustNm = custShipToDetails.FirstOrDefault().CustNm,
                        CityNm = custShipToDetails.FirstOrDefault().CityNm,
                        ScheduleTime = orderDetail.ScheduleTime == null ? null : DateTime.Parse(orderDetail.ScheduleTime?.ToString("yyyy-MM-dd hh:mm tt")),
                        ScheduleTimeSpan = orderDetail.ScheduleTime == null ? null : orderDetail.ScheduleTime?.ToString("yyyy-MM-dd hh:mm tt"),
                        ScheduleDt = orderDetail.ScheduleDt == null ? null : DateTime.Parse(orderDetail.ScheduleDt?.ToUniversalTime().ToString("dd-MMM-yy 00:00:00")),
                        OrderStatusCd = orderDetail.OrderStatusCd,
                        Pad = orderDetail.PadId,
                        EstimatedPackers = orderDetail.EstimatedPackers,
                        AimbocsProcessing = orderDetail.AimbocsProcessing
                    });
                    transmitDetails.Add(TransmitOrderDetails);
                }
            }

            transmitDetails = transmitDetails.Where(x => filters.Order_No != null && x.OrderNo != null && x.OrderNo.Contains(filters.Order_No) || filters.Order_No == null)
                   .Where(x => filters.Schedule_Dt != null && x.ScheduleDt != null && Convert.ToDateTime(x.ScheduleDt).ToShortDateString() == filters.Schedule_Dt || filters.Schedule_Dt == null)
                   .Where(x => filters.Schedule_Time != null && x.ScheduleTime != null && Convert.ToDateTime(x.ScheduleTime).ToShortDateString() == filters.Schedule_Time || filters.Schedule_Time == null)
                   .Where(x => filters.CustName != null && x.CustNm != null && x.CustNm.Contains(filters.CustName.ToUpper()) || filters.CustName == null)
                   .Where(x => filters.City != null && x.CityNm != null && x.CityNm.Contains(filters.City.ToUpper()) || filters.City == null)
                   .Where(x => filters.Load_No != null && x.LoadNo != null && x.LoadNo == filters.Load_No || filters.Load_No == null)
                   .Where(x => filters.OrderStatus != null && x.OrderStatusCd != null && x.OrderStatusCd == filters.OrderStatus || filters.OrderStatus == null)
                   .Where(x => filters.Pad_Id != null && x.Pad != null && x.Pad == filters.Pad_Id || filters.Pad_Id == null)
                   .Where(x => filters.Estimated_Packers != null && x.EstimatedPackers != null && x.EstimatedPackers == filters.Estimated_Packers || filters.Estimated_Packers == null)
                   .ToList();

            var sort = ConvertTransmitSort(sortColumn);
            var orderByProperty = typeof(TransmitLoadNo).GetProperty(sort);
            var pagedData = PagedList<TransmitLoadNo>.ToSortedList(transmitDetails, sortOrder, x => orderByProperty.GetValue(x));
            pagedData.Select(x =>
            {
                x.OrderInfo = GetOrderInfo(x.OrderNo, "OPEN").Result.ToList();
                return x;
            }).ToList();
            var results = pagedData.GroupBy(
                  p => p.LoadNo, (key, g) => new TransmitOrderViewModel() { LoadNo = key, TransmitLoadNos = g.ToList() }).ToList();

            var pagedDataResult = PagedList<TransmitOrderViewModel>.ToPagedList(results, pageNumber,
            pageSize);

            PagingMetadata pagingMetadata = new PagingMetadata()
            {
                CurrentPage = pagedDataResult.CurrentPage,
                HasNext = pagedDataResult.HasNext,
                HasPrevious = pagedDataResult.HasPrevious,
                PageSize = pagedDataResult.PageSize,
                TotalCount = pagedDataResult.TotalCount,
                TotalPages = pagedDataResult.TotalPages
            };
            objTransmitOrderSummary.pagingMetaData = pagingMetadata;
            objTransmitOrderSummary.transmitOrderModelList = pagedDataResult;
            if (objTransmitOrderSummary.transmitOrderModelList.Count > 0)
                return objTransmitOrderSummary;
            else
                return null;
        }

        public async Task<OrderSummary> SearchByCustPo(int locNo, string keyword, OrderFilterViewModel filters, Status status, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            if (keyword != null)
            {
                keyword = keyword.Replace("%2F", "/");
                keyword = keyword.Replace("%5C", "\"");
                OrderViewModel objCustomerOrderViewModel = new OrderViewModel();
                string status_str = status.ToString().ToUpper();
                if (status_str == "ADD_ON")
                {
                    status_str = "ADD-ON";
                }
                var orderDetails = await _orderRepository.GetOpenordersByPo(keyword, status_str);
                orderDetails = ResultFilter<TlCustOrder>(orderDetails);
                orderDetails = orderDetails.Where(x => x.LocNo == locNo);
                List<OrderViewModel> lstOrderDetails = new List<OrderViewModel>();
                var objCustomerOrder = new OrderSummary();
                foreach (TlCustOrder orderDetail in orderDetails)
                {
                    objCustomerOrderViewModel = _mapper.Map<OrderViewModel>(orderDetail);
                    lstOrderDetails.Add(objCustomerOrderViewModel);
                }
                if (filters.order_No != null || filters.orderStatus != null || filters.orderDt != null || filters.cust_PO_NO != null || filters.keyword != null || filters.custName != null || filters.city != null || filters.pallets != null)
                {
                    lstOrderDetails = lstOrderDetails.Where(x => filters.order_No != null && x.ORDERNO != null && x.ORDERNO.Contains(filters.order_No) || filters.order_No == null)
                       .Where(x => filters.orderStatus != null && x.ORDERSTATUSCD != null && x.ORDERSTATUSCD.Contains(filters.orderStatus.ToUpper()) || filters.orderStatus == null)
                       .Where(x => filters.orderDt != null && x.ORDERDT != null && Convert.ToDateTime(x.ORDERDT).ToShortDateString() == filters.orderDt || filters.orderDt == null)
                       .Where(x => filters.cust_PO_NO != null && x.CUSTPONO != null && x.CUSTPONO.Contains(filters.cust_PO_NO.ToUpper()) || filters.cust_PO_NO == null)
                       .Where(x => filters.keyword != null && x.OLDSHIPTONO != null && x.OLDSHIPTONO.Contains(filters.keyword.ToUpper()) || filters.keyword == null)
                       .Where(x => filters.custName != null && x.SHIPTOCUSTNM != null && x.SHIPTOCUSTNM.Contains(filters.custName.ToUpper()) || filters.custName == null)
                       .Where(x => filters.city != null && x.SHIPTOCITYNM != null && x.SHIPTOCITYNM.Contains(filters.city.ToUpper()) || filters.city == null)
                       .Where(x => filters.pallets != null && x.ORDERPALLETQTY != null && x.ORDERPALLETQTY == filters.pallets || filters.pallets == null)
                       .ToList();
                }
                var orderByProperty = typeof(OrderViewModel).GetProperty(sortColumn.ToUpper());
                var pagedData = PagedList<OrderViewModel>.ToPagedList(lstOrderDetails, pageNumber,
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
                pagedData.Select(x =>
                {
                    x.ORDERINFO = GetOrderInfo(x.ORDERNO, "OPEN").Result.ToList();
                    return x;
                }).ToList();
                objCustomerOrder.orderList = pagedData;
                objCustomerOrder.pagingMetaData = pagingMetadata;
                //if (objCustomerOrder.orderList.Count > 0)
                return objCustomerOrder;
            }
            else
                return null;
        }
        public async Task<bool> GetOrderDeatilsinCSV(string orderNo, string userID)
        {
            var parameters = new[] {
                new OracleParameter("in_order_no", OracleDbType.Varchar2)
                {
                  Direction = ParameterDirection.Input,
                  Value = orderNo
                },
                new OracleParameter("in_user_id", OracleDbType.Varchar2)
                {
                  Direction = ParameterDirection.Input,
                  Value = userID
                }
            };
            return await _orderRepository.GetOrderDeatilsinCSV(parameters);
        }

        public async Task<bool> UpdateBillingOnlyOrders(string orderNo, DateTime shipDate, string userID)
        {
            var parameters = new[] {
                new OracleParameter("in_order_no", OracleDbType.Varchar2)
                {
                  Direction = ParameterDirection.Input,
                  Value = orderNo
                },
                new OracleParameter("in_ship_dt", OracleDbType.Date)
                {
                  Direction = ParameterDirection.Input,
                  Value = shipDate
        },
                new OracleParameter("in_user_id", OracleDbType.Varchar2)
                {
                  Direction = ParameterDirection.Input,
                  Value = userID
                }
            };
            return await _orderRepository.UpdateBillingOnly(parameters);
        }
        public async Task<(bool, string)> RestoreDeletedOrder(string orderNo, string invtUpdateInd, int locNo)
        {
            string ConnString = _configuration.GetConnectionString("OracleDBConnection");
            string UserID = await _userService.GetLoggedOnUserId();
            if (string.IsNullOrEmpty(ConnString))
            {
                return (false, Constants.ORADB_INVALID_CONNECTION);
            }
            var result = await _orderRepository.RestoreOrder(orderNo, UserID, invtUpdateInd, ConnString, locNo);
            return ((result.Item1 == "1"), result.Item2);
        }
        public async Task<List<VwOemParts>> GetOemParts(string partNo)
        {
            if (partNo != null)
            {
                var partMasterDetails = await _orderRepository.GetOemParts(partNo.ToUpper());
                var partLst = partMasterDetails.Select(x => x).Distinct();
                return partLst.ToList();
            }
            return null;
        }
        public async Task<IEnumerable<PartMasterResultSetViewModel>> GetHeavyTruckParts(string partNo)
        {
            if (partNo != null)
            {
                var partMasterResultSet = await _orderRepository.GetHeavyTruckParts(partNo);
                var lstPartUidNo = partMasterResultSet.Select(x => Convert.ToInt32(x.PartUidNo)).ToList();
                var lstInventory = await _orderRepository.GetAllPartInventory(lstPartUidNo);
                var lstHeavyParts = await _orderRepository.GetOemPartsbyPartUid(lstPartUidNo);
                if (partMasterResultSet != null && partMasterResultSet.Count() > 0)
                {
                    var partMasterResults = partMasterResultSet
                        .Select(x => new PartMasterResultSetViewModel()
                        {
                            OemPartNo = x.OemPartNo,
                            PartDesc = x.ProductDesc,
                            OnhandQty = lstInventory.Where(y => y.PartUidNo == x.PartUidNo).FirstOrDefault()?.OnHandQty,
                            AvailableQty = lstInventory.Where(y => y.PartUidNo == x.PartUidNo).FirstOrDefault()?.OnHandQty - lstInventory.Where(y => y.PartUidNo == x.PartUidNo).FirstOrDefault()?.AssignedQty,
                            ArgParts = lstHeavyParts.Where(y => y.PartUidNo == x.PartUidNo).Select(a => a.ArgPartNo).ToList()

                        }).OrderBy(x => x.ArgPartNo);
                    return partMasterResults;
                }
            }
            return null;
        }

        private async Task<string> CheckAimbocsIncompleteFlag(List<string> lstOrderNos)
        {
            string result = string.Empty;
            if (lstOrderNos.Any())
            {
                var orderList = await _orderRepository.GetOpenOrderByOrderNo(lstOrderNos);
                if (orderList.Any())
                {
                    var ordersIncompleteBocs = orderList.Where(x => x.AimIncompleteFlag == "Y").Select(y => y.OrderNo).ToList();
                    if (ordersIncompleteBocs.Any())
                        result = "AIMBOCS data is incomplete for Orders " + string.Join(",", ordersIncompleteBocs.ToArray());
                }
            }
            return result;
        }

    }

}



