using AutoMapper;
using Lkq.Core.PGWTruckload.Common;
using Lkq.Core.PGWTruckload.Interfaces;
using Lkq.Data.PGWTruckload.Interfaces;
using Lkq.Models.PGWTruckload;
using Lkq.Utilities.PGWTruckload;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lkq.Utilities.PGWTruckload.Interface;
using Lkq.ViewModel.PGWTruckload;
using Microsoft.Extensions.Logging;

namespace Lkq.Core.PGWTruckload
{

    public class CSREngine : ICSREngine
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;
        private readonly IValidate _validate;
        private readonly IUserService _userService;
        private readonly IConvertDate _convertDate;
        private List<TlCustOrderCmnt> lstOrderCmnt;
        private int _extraLineNo = 0;
        private short _lineNo = 1;
        private string _partNumber = string.Empty;
        private string _originalPartNumber = string.Empty;
        private int _partQuantity = 0;
        private int _partUidNo = 0;
        List<TLInvt> lstPartInvetory = new List<TLInvt>();
        private bool _isDuplicatePart = false;
        private readonly IOrderEngine _orderEngine;
        private string _partFailedDueto = string.Empty;
        private string _partDesc = string.Empty;
        private string _partGroupCd = string.Empty;
        public IConfiguration _configuration { get; }
        private readonly ILogger<CSREngine> _logger;

        public CSREngine(ICustomerRepository customerRepository, IOrderRepository orderRepository, IValidate validate, IOrderEngine orderEngine, IMapper mapper, IConfiguration config, IUserService userService, IConvertDate convertDate, ILogger<CSREngine> logger)
        {
            _customerRepository = customerRepository;
            _orderRepository = orderRepository;
            _validate = validate;
            _orderEngine = orderEngine;
            this._mapper = mapper;
            _configuration = config;
            this._userService = userService;
            this._convertDate = convertDate;
            this._logger = logger;
        }

        public async Task<string> CreateOrder(dynamic file, string custEmail, int locNo)
        {

            lstOrderCmnt = new List<TlCustOrderCmnt>();
            TlCustOrder order = new TlCustOrder();
            TlCustomer masterCustomer = new TlCustomer();
            TlCustomerShipto shipTO = new TlCustomerShipto();
            List<TlCustOrderPart> lstOrderPart = new List<TlCustOrderPart>();           


            var errorResult = new StringBuilder();
            using (var reader = new StreamReader(file.OpenReadStream()))
            {
                bool customerVerification = false;

                while (reader.Peek() >= 0)
                {

                    //First record is customer number.
                    if (!customerVerification)
                    {
                        customerVerification = true;
                        var objReader = reader.ReadLineAsync();
                        if (string.IsNullOrEmpty(objReader.Result.ToString()))
                            continue;
                        var customerId = objReader.Result.ToString().Split(',')[0];
                        locNo = objReader.Result.ToString().Split(',').Count() > 2 ? Convert.ToInt32(objReader.Result.ToString().Split(',')[2]) : locNo;
                        long custId;
                        var validInt = long.TryParse(customerId, out custId);
                        if (!validInt)
                        {
                            return Constants.INVALID_CUST_NO;
                        }
                        string errorMsg = ValidateCustomer(custId, ref masterCustomer, ref shipTO);
                        if (!string.IsNullOrEmpty(errorMsg))
                            return errorMsg;
                        else
                        {
                            order.CustPoNo = objReader.Result.ToString().Split(',').Count() > 1 ? objReader.Result.ToString().Split(',')[1] : "NA";
                            order.ShipToNo = custId;
                            order.OldShipToNo = shipTO.OldShipToNo;
                            order.CustNo = shipTO.CustNo;
                            order.PhoneNo = shipTO.PhoneNo.ToString();
                            order.AllowBackOrders = shipTO.AllowBackOrders;
                            order.OrderDt = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                            order.ShipToCustNm = shipTO.CustNm;
                            order.ShipToAddr1 = shipTO.Addr1;
                            order.ShipToAddr2 = shipTO.Addr2;
                            order.ShipToAddr3 = shipTO.Addr3;
                            order.ShipToCountryCd = shipTO.CountryCd;
                            order.ShipToCityNm = shipTO.CityNm;
                            order.ShipToZipCd = shipTO.ZipCd;
                            order.ShipToStateCd = shipTO.StateCd;
                            order.BillToNo = Convert.ToInt32(shipTO.BillToNo);
                            order.OldBillToNo = shipTO.CustomerType;
                            order.LocNo = locNo;
                            order.OrderTypeCd = shipTO.OrderTypeCd;
                            order.LeadTimeDays = (byte)shipTO.LeadTmCd;
                            order.OrderSourceCd = Constants.CSR_ORDER_SOURCE;
                            order.CreditMemoCd = Constants.CREDIT_MEMO_NO;
                            order.InsertDt = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                            order.LoadSequence = 1;
                            order.InvoicedInd = Constants.ACTIVE_IND_N;
                            order.PricedInd = Constants.ACTIVE_IND_N;
                            order.PriceTypeCd = "S";
                            order.SalesPersonCd = shipTO.SalesPersonCd;
                            var validParm = _customerRepository.GetParamsByParamName(Constants.VALID_PARMS_SHIPVIA).Result;
                            var routeDes = validParm?.Where(x => x.ParmCd == shipTO.shipVia).FirstOrDefault()?.ParmDesc;
                            order.RoutingDesc = string.IsNullOrEmpty(routeDes) ? "TRUCKLOAD" : routeDes;
                            //Default Values
                            order.HoldCd = false;
                            order.OrigOrderNo = 0;
                            order.PreInvoiceNo = 0;
                            order.InvoiceNo = 0;
                            order.InvoiceHoldInd = Constants.ACTIVE_IND_N;
                            order.EstimateInd = Constants.ACTIVE_IND_N;
                            order.DirectShipCd = Constants.ACTIVE_IND_N;
                            order.FreightAmt = 0;
                            order.MiscChgAmt = 0;
                            order.AddOn1Amt = 0;
                            order.AddOn2Amt = 0;
                            order.AddOn3Amt = 0;
                            order.AddOn1Cd = 0;
                            order.AddOn2Cd = 0;
                            order.AddOn3Cd = 0;
                            order.FreightSurchargeAmt = 0;
                            order.LastLoadDt = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                            order.OrigCreditMemoCd = Constants.ACTIVE_IND_N;
                            order.InlandFreightAmt = 0;
                            order.DelSurchGstAmt = 0;
                            order.DelSurchTaxAmt = 0;
                            order.RepackTaxAmt = 0;
                            order.RepackGstAmt = 0;
                            order.TariffChgAmt = 0;
                            order.ContainerChgAmt = 0;
                            order.ContainerGstAmt = 0;
                            order.ContainerTaxAmt = 0;
                            order.TaxCd = 0;
                            //
                            order.RetPalletCd = shipTO.FullSteelRackInd + shipTO.RepackSteelRackInd;
                            order.FullSteelRackInd = order.RetPalletCd;
                            order.OrderPalletQty = 0;
                            order.OrderTakenByNm = "ARG";
                            order.RemitToNm = shipTO.CustNm;
                            order.RemitToAddr1 = shipTO.Addr1;
                            order.RemitToAddr2 = shipTO.Addr2;
                            order.RemitToCountryCd = shipTO.CountryCd;
                            order.RemitToCityNm = shipTO.CityNm;
                            order.RemitToZipCd = shipTO.ZipCd;
                            order.RemitToStateCd = shipTO.StateCd;



                            var masterCust = _customerRepository.GetCustomerById(shipTO.CustNo).Result;
                            if (masterCust != null)
                            {
                                order.Discount = masterCust.Discount;
                                order.CurrencyCd = masterCust.CurrencyCd;
                                order.OldBillToNo = masterCust.OldCustNo;
                                order.BillToNo = Convert.ToInt32(masterCust.CustNo);
                                order.OldCustNo = masterCust.OldCustNo;
                                order.ArNo = masterCust.ArNo;
                                order.ArCustNo = (int)masterCust.CustNo;
                                order.PaymtTermsCd = masterCust.PaymtTermsCd;
                                order.SoldToCustNm = masterCust.CustNm;
                                order.SoldToAddr1 = masterCust.Addr1;
                                order.SoldToAddr2 = masterCust.Addr2;
                                order.SoldToAddr3 = masterCust.Addr3;
                                order.SoldToCityNm = masterCust.CityNm;
                                order.SoldToCountryCd = masterCust.CountryCd;
                                order.SoldToStateCd = masterCust.StateCd;
                                order.SoldToZipCd = masterCust.ZipCd;
                            }

                        }
                    }
                    else
                    {
                        _partFailedDueto = string.Empty;
                        bool addCanPartcomments = false;
                        var objReader = reader.ReadLineAsync();
                        _partNumber = objReader.Result.ToString().Split(',')[0];
                        _originalPartNumber = _partNumber;
                        if (string.IsNullOrEmpty(_partNumber))
                            continue;

                        _isDuplicatePart = lstOrderPart.Where(o => o.PartNo == _partNumber).Any();
                        int originalOrderQty = 0;

                        //Validate Qty
                        string qty = Convert.ToString(objReader.Result).Split(',').Count() > 1 ? Convert.ToString(objReader.Result).Split(',')[1] : "0";
                        string qtyResult = ValidityQuantity(qty);
                        if (!string.IsNullOrEmpty(qtyResult))
                            errorResult.AppendLine("This part number(" + _partNumber + ") contain " + qtyResult);
                        else
                        {
                            _partQuantity = Convert.ToInt32(qty);
                            originalOrderQty = Convert.ToInt32(qty);
                        }

                        //if (_isDuplicatePart)
                        //{
                        //    _partQuantity += (int)lstOrderPart.Where(x => x.PartNo == _partNumber).FirstOrDefault().OrigOrderQty;
                        //    lstOrderPart.Remove(lstOrderPart.Where(x => x.PartNo == _partNumber).FirstOrDefault());
                        //    lstPartInvetory.Remove(lstPartInvetory.Where(x => x.PartNumber == _partNumber).FirstOrDefault());
                        //}

                        //Validate Part

                        string result = await ValidatePart(shipTO.CustNo, shipTO.ShipToNo, shipTO.InterchgInd);
                        if (!string.IsNullOrEmpty(result))
                            errorResult.AppendLine(result);


                        if (string.IsNullOrEmpty(errorResult.ToString())) //Create Order
                        {
                            TlCustOrderPart orderPart = new TlCustOrderPart();
                            orderPart.ItemPoNo = order.CustPoNo;
                            orderPart.ArgPartNo = _partNumber;
                            orderPart.PartDesc = _partDesc;
                            orderPart.PartNo = _partNumber;
                            orderPart.LineNo = _lineNo;
                            orderPart.PartUidNo = _partUidNo;
                            orderPart.UomCd = "EA";
                            orderPart.LineOfBusinessCd = "ARG";
                            orderPart.OrigPartNo = _originalPartNumber;
                            orderPart.OrigInterchgPartNo = _originalPartNumber;
                            orderPart.PartFailedDueto = _partFailedDueto;

                            //Default value
                            orderPart.ExtraLineNo = 0;
                            orderPart.CreditQty = 0;
                            orderPart.LineCreditInd = "0";
                            orderPart.RejObsUnitAmt = 0;
                            orderPart.LineOfBusinessCd = "ARG";
                            orderPart.AddOnPartInd = Constants.ACTIVE_IND_N;
                            orderPart.CommentInd = Constants.ACTIVE_IND_N;
                            orderPart.RejObsPct = 0;
                            var masterCust = _customerRepository.GetCustomerById(shipTO.CustNo).Result;
                            if (masterCust != null)
                            {
                                orderPart.RejObsCd = masterCust.RejObsInd;
                                orderPart.PriceNo = masterCust.PriceNo;
                                if (orderPart.PriceNo != null)
                                {
                                    var priceInfo = await _orderRepository.GetSPAPrice((int)orderPart.PriceNo, (int)orderPart.PartUidNo);
                                    priceInfo = priceInfo.OrderByDescending(x => x.EffDt);
                                    if (priceInfo.Any())
                                    {
                                        orderPart.PriceCd = priceInfo.FirstOrDefault().PriceTypeCd;
                                        orderPart.SpaPriceEffDt = priceInfo.FirstOrDefault().EffDt;
                                        orderPart.SpaRejObsInd = priceInfo.FirstOrDefault().RegObsInd;
                                        orderPart.VolBreakQty = (short)priceInfo.FirstOrDefault().VolBreakQty;
                                    }
                                    else
                                        orderPart.VolBreakQty = 0;
                                }
                            }
                            orderPart.UserId = await _userService.GetLoggedOnUserId();
                            orderPart.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;

                            //UPDATE US/CAN PARTS FOR CANADIAN CUSTOMERS AND SUNDRY PARTS
                            if ((_partGroupCd == "S") && (shipTO.salesRespCd == 2 || shipTO.salesRespCd == 3 || shipTO.salesRespCd == 8))
                            {
                                var usCanPartDtls = _orderRepository.GetUsCanPartsXref((int)orderPart.PartUidNo).Result;
                                if (usCanPartDtls.Any())
                                {
                                    orderPart.CanArgPartNo = usCanPartDtls.FirstOrDefault().CanArgPartNo;
                                    orderPart.CanPartUidNo = usCanPartDtls.FirstOrDefault().CanPartUidNo;
                                    addCanPartcomments = true;
                                }
                            }
                            if (_partQuantity != 0)
                            {
                                TLInvt partInventory = new TLInvt();
                                if (!lstPartInvetory.Where(x => x.PartUidNo == _partUidNo).Any())
                                {
                                    partInventory = _orderRepository.GetPartInventoryByPartUidNo(_partUidNo, locNo).Result.FirstOrDefault();
                                }
                                else
                                {
                                    partInventory = lstPartInvetory.Where(x => x.PartUidNo == _partUidNo).FirstOrDefault();
                                    lstPartInvetory.Remove(lstPartInvetory.Where(x => x.PartUidNo == _partUidNo).FirstOrDefault());
                                }
                                if (partInventory != null && partInventory.OnHandQty > 0)
                                {
                                    int? availableQty = partInventory.OnHandQty - partInventory.AssignedQty - partInventory.WinsOnHandQty;
                                    if (availableQty > 0 && availableQty != null)
                                    {
                                        if (_partQuantity > availableQty)
                                        {
                                            orderPart.OrderQty = (short)availableQty;
                                            orderPart.ShipQty = orderPart.OrderQty;
                                            orderPart.TotShipQty = orderPart.OrderQty;
                                            orderPart.ReleaseQty = (short)availableQty;
                                            partInventory.PrevAssignedQty = partInventory.AssignedQty;
                                            partInventory.AssignedQty = partInventory.AssignedQty + availableQty;

                                        }
                                        else
                                        {
                                            orderPart.OrderQty = (short)_partQuantity;
                                            orderPart.ReleaseQty = (short)_partQuantity;
                                            orderPart.ShipQty = orderPart.OrderQty;
                                            orderPart.TotShipQty = orderPart.OrderQty;
                                            partInventory.PrevAssignedQty = partInventory.AssignedQty;
                                            partInventory.AssignedQty = partInventory.AssignedQty + _partQuantity;

                                        }
                                        partInventory.UpdateUserId = await _userService.GetLoggedOnUserId();
                                        partInventory.UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                                        lstPartInvetory.Add(partInventory);
                                    }
                                    else
                                    {
                                        orderPart.OrderQty = 0;
                                        orderPart.ShipQty = 0;
                                        orderPart.TotShipQty = 0;
                                        orderPart.ReleaseQty = 0;
                                    }
                                }
                                else
                                {
                                    orderPart.OrderQty = 0;
                                    orderPart.ShipQty = 0;
                                    orderPart.TotShipQty = 0;
                                    orderPart.ReleaseQty = 0;
                                }

                            }
                            else
                            {
                                orderPart.OrderQty = (short)_partQuantity;
                                orderPart.ShipQty = (short)_partQuantity;
                                orderPart.TotShipQty = (short)_partQuantity;
                                orderPart.ReleaseQty = (short)_partQuantity;
                            }

                            orderPart.OrigOrderQty = originalOrderQty;
                            _lineNo++;
                            lstOrderPart.Add(orderPart);
                        }



                    }

                }
                if (string.IsNullOrEmpty(errorResult.ToString()))
                {
                    if (lstOrderPart.Count > 0)
                    {
                        string userId = await _userService.GetLoggedOnUserId();
                        //Create Load
                        TlLoad load = new TlLoad();
                        load.ActiveInd = Constants.ACTIVE_IND_Y;
                        load.LoadMaxPallets = shipTO.MaxPalletQty;
                        load.LoadMaxWgt = shipTO.MaxWgtQty;
                        load.UserId = userId;
                        load.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                        //load.LoadNo = GenerateNewLoadNumber().Result;
                        var loadResult = await _orderRepository.SaveLoadDetails(load);
                        //Create Order
                        order.LoadNo = load.LoadNo;
                        order.OrderNo = await _validate.GenerateNewOrderNumber();
                        order.OrderPrimeNo = Convert.ToInt32(order.OrderNo);
                        order.UserId = userId;
                        bool brchCustomer = false;
                        brchCustomer = order.OldShipToNo.Contains("BRCH") || order.OldShipToNo.Contains("PPGC");
                        //order.OrigOrderNo= Convert.ToInt32(order.OrderNo);                        
                        order.OrderStatusCd = brchCustomer ? Constants.ORDERSTATUSRELEASED : (lstOrderCmnt.Any() ? Constants.ORDERSTATUSHOLD : Constants.ORDERSTATUSRELEASED);
                        var orderResult = await _orderRepository.SaveOrder(order);
                        if (orderResult)
                        {
                            //Insert profile table
                            var CustomerDetail = await _customerRepository.GetShipToCustomersById((long)order.ShipToNo);
                            var MasterCustomerDetail = await _customerRepository.GetCustomerById((long)order.CustNo);
                            if (CustomerDetail != null)
                            {
                                var resCustDetails = _mapper.Map<TlCustOrderProfile>(CustomerDetail);
                                resCustDetails.OrderNo = order.OrderNo;
                                resCustDetails.CustNo = (int)order.ShipToNo;
                                resCustDetails.TopsCode = shipTO.TopsCode;
                                resCustDetails.UserId = userId;
                                resCustDetails.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                                if (MasterCustomerDetail != null)
                                {
                                    resCustDetails.InvoicingFormat = MasterCustomerDetail.InvoiceFormatCd;
                                    resCustDetails.CreditMgrNm = MasterCustomerDetail.CreditMgrNm;
                                    resCustDetails.CreditRatingCd = MasterCustomerDetail.CreditRatingCd;
                                }
                                await _orderRepository.SaveCustOrderDetails(resCustDetails);
                            }

                            //Insert Export
                            if (order.OrderTypeCd == Constants.ORDER_TYPECD_EXP)
                            {
                                var exportDetails = _orderRepository.GetCustExport((long)order.ShipToNo);
                                if (exportDetails.Result.Count() != 0)
                                {
                                    var exportResult = exportDetails.Result.FirstOrDefault();
                                    var resExportDetails = _mapper.Map<TlCustOrderExport>(exportResult);
                                    resExportDetails.OrderNo = order.OrderNo;
                                    resExportDetails.UserId = userId;
                                    resExportDetails.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                                    await _orderRepository.SaveCustOrderExportDetails(resExportDetails);
                                }

                            }
                            //Insert RBC comments
                            var custNotemasterDetails = await _customerRepository.GetMasterAndShipTOCustomerNotes(shipTO.CustNo, shipTO.ShipToNo);
                            var custNoteList = await _customerRepository.GetRBCCustomerNoteDetails();
                            if (custNotemasterDetails.Any() && custNoteList.Any())
                            {
                                int extraLine = 1;
                                var result = custNoteList.Join(custNotemasterDetails, custNote => custNote.CustNoteId, noteXref => noteXref.CustNoteId,
                                             (custNote, noteXref) => new { custNote, noteXref }).
                                             Select(x =>
                                             {
                                                 string cmntText = x.custNote.Note?.Length > 36 ? x.custNote.Note.Substring(0, 36).ToString() : x.custNote.Note;
                                                 TlCustOrderCmnt orderCmntModel = new TlCustOrderCmnt();
                                                 orderCmntModel.LineNo = 99999;
                                                 orderCmntModel.ExtraLineNo = extraLine;
                                                 orderCmntModel.CmntTypeCd = ":::";
                                                 orderCmntModel.CmntText = cmntText;
                                                 orderCmntModel.UserId = userId;
                                                 orderCmntModel.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                                                 lstOrderCmnt.Add(orderCmntModel);
                                                 extraLine += 1;
                                                 return x;
                                             }).ToList();
                            }


                            //Create orderPart
                            lstOrderPart.ForEach(x => x.OrderNo = order.OrderNo);
                            await _orderRepository.SaveOrderPart(lstOrderPart);

                            //Update order quantity in inventory part table
                            await _orderRepository.UpdatePartInventoryQuantity(lstPartInvetory);
                            //Insert order comments table if any aversion or restriction parts available.
                            if (lstOrderCmnt.Count() > 0)
                            {
                                lstOrderCmnt.Select(x =>
                                {
                                    x.OrderNo = order.OrderNo;
                                    return x;
                                }).ToList();
                                await _orderRepository.SaveOrderPartComnts(lstOrderCmnt);
                            }

                            await SendOrderDetailsToAimbocs(order.OrderNo);
                            await SendOrdersforPricing(order.OrderNo);
                            await _orderEngine.SendStockOutReport(order.OrderNo);
                        }
                        return order.OrderNo.ToString();
                    }
                    else
                    {
                        return errorResult.Append(Constants.FILE_SHOULD_NOT_EMPTY).ToString();
                    }
                }
                else
                    return errorResult.ToString();

            }

        }

        private string ValidateCustomer(long customerId, ref TlCustomer masterCust, ref TlCustomerShipto shipToCustomer)
        {
            masterCust = _customerRepository.GetCustomerById(customerId).Result;

            if (masterCust == null)
            {
                shipToCustomer = _customerRepository.GetShipToCustomersById(customerId).Result;
                if (shipToCustomer == null)
                    return Constants.INVALID_CUST_NO;
                else
                {
                    if (shipToCustomer.ActiveInd == Constants.ACTIVE_IND_N || shipToCustomer.ActiveInd == null)
                        return Constants.INACTIVE_CUSTOMER;
                    else
                        return "";
                }

            }
            else
            {
                return Constants.ORDER_SHOULD_NOT_ALLOW_MASTER_CUST;
            }
        }


        private async Task<string> ValidatePart(long custNo, long shipToNo, string interchangeInd)
        {
            _extraLineNo = 1;
            var masterPart = _orderRepository.GetMasterPartById(_partNumber).Result.FirstOrDefault();
            var shipToCustomer = _customerRepository.GetShipToCustomersById(shipToNo).Result;
            bool canadianPart = false;
            var canPartNumber = string.Empty;
            if (masterPart == null)
            {
                return _partNumber + " - " + Constants.INVALID_PART_NUMBER;
            }

            else
            {
                if ((masterPart.PartGroupCd == "S") && (shipToCustomer.salesRespCd == 2 || shipToCustomer.salesRespCd == 3 || shipToCustomer.salesRespCd == 8))
                {
                    var usCanPartDtls = _orderRepository.GetUsCanPartsXref((int)masterPart.PartUidNo).Result;
                    if (usCanPartDtls.Any())
                    {                       
                        _partNumber = usCanPartDtls.FirstOrDefault().UsArgPartNo;
                        canPartNumber = usCanPartDtls.FirstOrDefault().CanArgPartNo;
                        masterPart = _orderRepository.GetMasterPartById(_partNumber).Result.FirstOrDefault();
                        canadianPart = true;
                    }
                }
                _partNumber = masterPart.ArgPartNo;
                _originalPartNumber = masterPart.ArgPartNo;
                _partUidNo = masterPart.PartUidNo;
                _partDesc = masterPart.PartDesc;
                _partGroupCd = masterPart.PartGroupCd;
                if (masterPart.OnHoldInd == "Y")
                {
                    _partFailedDueto = _configuration.GetSection("PartValidation:Discontiniue").Value;
                    string cmntText = _partNumber + "     ON HOLD" ;
                    AddOrderCommentList("::", cmntText);
                    return "";
                }
                if (masterPart.PartStatusCd == Constants.DEACTIVE)
                {
                    _partFailedDueto = _configuration.GetSection("PartValidation:Discontiniue").Value;
                    string cmntText = _partNumber + "     " + Constants.DISCONTINUED_PART;
                    AddOrderCommentList("::", cmntText);
                    return "";
                }
                else
                {
                    //Check Interchange
                    var interchgInfo = await _orderRepository.GetInterchgbyPartNo(_partNumber);
                    if (interchgInfo.Any())
                    {
                        var interchg = interchgInfo.Select(x => x).FirstOrDefault();

                        if (interchg != null && interchangeInd == Constants.ACTIVE_IND_N)
                        {
                            _partFailedDueto = _configuration.GetSection("PartValidation:Interchange").Value;
                            string cmdTest = _partNumber + "     " + _partQuantity + "  " + Constants.InterChange;
                            AddOrderCommentList("::", cmdTest);
                            _partQuantity = 0;
                        }
                        else if (interchg != null && interchangeInd == Constants.ACTIVE_IND_Y && interchg.NagsNo != interchg.ReplacementNagsNo)
                        {
                            _partFailedDueto = _configuration.GetSection("PartValidation:InterchangeSucess").Value;
                            _partNumber = interchg != null ? interchg.ReplacementPartNo :
                                         _partNumber;
                            var newMasterPart = _orderRepository.GetMasterPartById(_partNumber).Result.FirstOrDefault();
                            if (newMasterPart != null)
                            {
                                _partUidNo = newMasterPart.PartUidNo;
                                _partDesc = newMasterPart.PartDesc;
                            }
                            else
                                return "For part " + _originalPartNumber + " - Interchange Part Number " + _partNumber + " does not exists";
                            string cmdTest = _partNumber + "     " + _partQuantity + "  " + Constants.InterChange;
                            AddOrderCommentList("::", cmdTest);
                            var masterInterchangePart = _orderRepository.GetMasterPartById(_partNumber).Result.FirstOrDefault();
                            if (masterInterchangePart != null && masterInterchangePart.PartStatusCd == Constants.DEACTIVE)
                            {
                                _partFailedDueto = _configuration.GetSection("PartValidation:Discontiniue").Value;
                                string cmntText = _partNumber + "     " + Constants.DISCONTINUED_PART;
                                AddOrderCommentList("::", cmntText);
                                return "";
                            }
                            if (masterInterchangePart != null && masterInterchangePart.OnHoldInd == "Y")
                            {
                                _partFailedDueto = _configuration.GetSection("PartValidation:Discontiniue").Value;
                                string cmntText = _partNumber + "      ON HOLD"  ;
                                AddOrderCommentList("::", cmntText);
                                return "";
                            }
                            if (masterInterchangePart != null && masterInterchangePart.OnHoldInd == "Y")
                            {
                                _partFailedDueto = _configuration.GetSection("PartValidation:Discontiniue").Value;
                                string cmntText = _partNumber + "      ON HOLD"  ;
                                AddOrderCommentList("/", cmntText);
                                return "";
                            }

                        }
                    }
                    //Restricted Part validation
                    string restrictedResult = _validate.RestrictedPart(custNo, masterPart.PartUidNo).Result;
                    if (string.IsNullOrEmpty(restrictedResult))
                    {
                        //Aversion validation
                        var thisPartHavenotAversion = await _validate.ValidateAversion(_partNumber, custNo, shipToNo);
                        if (!thisPartHavenotAversion)
                        {
                            _partFailedDueto = _configuration.GetSection("PartValidation:Aversion").Value;
                            string cmdTest = _partNumber + "     " + Constants.VALIDATECUSTOMERAVERSION;
                            AddOrderCommentList("::", cmdTest);
                            _partQuantity = 0;
                        }
                    }
                    else
                    {
                        _partFailedDueto = _configuration.GetSection("PartValidation:Restrict").Value;
                        string cmdTest = _partNumber + "     " + Constants.RESTRICT_PART + "-" + masterPart.PartCatgryCd;
                        AddOrderCommentList("::", cmdTest);
                        _partQuantity = 0;
                    }
                    if(canadianPart)
                        AddOrderCommentList("/", "WILL INVOICE AS " + canPartNumber);

                    return "";

                }

            }

        }

        public string ValidityQuantity(string Quantity)
        {
            //Check invalid quantity
            int outValue;
            bool validInt = int.TryParse(Quantity, out outValue);
            if (!validInt || outValue == 0)
                return Constants.INVALID_QUANTITY;
            return "";

            //Check available Quantity
        }


        private void AddOrderCommentList(string cmntType, string cmntText)
        {
            TlCustOrderCmnt orderCmntModel = new TlCustOrderCmnt();
            orderCmntModel.LineNo = _lineNo;
            orderCmntModel.ExtraLineNo = _extraLineNo;
            orderCmntModel.CmntTypeCd = cmntType;
            orderCmntModel.CmntText = cmntText;
            orderCmntModel.UserId = _userService.GetLoggedOnUserId().Result;
            orderCmntModel.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
            lstOrderCmnt.Add(orderCmntModel);
            _extraLineNo += 1;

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
        public async Task<(string resultMsg, bool result)> ValidateBuildLoadUpload(List<BuildLoadSorting> orderList)
        {
            List<TlCustOrder> orderlst = new List<TlCustOrder>();
            List<TlLoad> oLoad = new List<TlLoad>();
            List<int> lstLoadNo = new List<int>();
            TlCustOrder oCustOrder = new TlCustOrder();
            List<TlLoad> obNewLoad = new List<TlLoad>();
            string strOrders;
            int locNo = 329;
            var arryOrders = orderList.Select(x => x.OrderNo).ToList();
            strOrders = string.Join(",", arryOrders);
            try
            {
                var orderDetails = _orderRepository.GetOpenOrderByOrderNo(orderList.Select(x => x.OrderNo).ToList()).Result;
                //CHECK IF ALL ORDERS PRESENT IN OPEN ORDER TABLE 
                if (!orderDetails.Any())
                    return ("Orders in the CSV do not exist in Open Orders", false);

                if (orderDetails.Count() != orderList.Count())
                {
                    var invalidOrders = orderList.Select(x => x.OrderNo).Except(orderDetails.Select(y => y.OrderNo)).ToList();
                    if (invalidOrders.Any())
                        return (string.Format("Order(s) {0} donot exist", string.Join(",", invalidOrders)), false);
                }

                //CHECK IF ORDERS ARE NOT CM/DM
                var creditMemoLst = orderDetails.Where(x => x.CreditMemoReasonCd != null).Select(y => y.OrderNo).ToList();
                if (creditMemoLst.Any())
                    return (string.Format("Order(s) {0} are either Credit / Debit Memos", string.Join(",", creditMemoLst)), false);

                //CHECK AIMBOCS RUNNING FLAG
                var aimRunningOrders = orderDetails.Where(x => x.AimbocsProcessing == "Y").Select(y => y.OrderNo).ToList();
                if (aimRunningOrders.Any())
                    return (string.Format("AIMBOCS processing for Order(s) {0}", string.Join(",", aimRunningOrders)), false);

                //CHECK IF ALL ORDERS HAVE AIMBOCS INFORMATION
                var zeroPalletOrders = orderDetails.Where(x => x.OrderPalletQty == null || x.OrderPalletQty == 0).Select(y => y.OrderNo).ToList();
                if (zeroPalletOrders.Any())
                    return (string.Format("Order(s) {0} does not have AIMBOCS information", string.Join(",", zeroPalletOrders)), false);

                //CHECK IF ESTIMATED PACKERS ARE AVAILABLE FOR ALL ORDERS
                var validatePacker = orderDetails.Where(x => x.EstimatedPackers == null).Select(x => x.OrderNo).ToList();
                if (validatePacker.Any())
                    return (string.Format("Order(s) {0} does not have estimated Packers", string.Join(",", validatePacker)), false);

                //CHECK IF ORDERS ARE IN RELEASED / OPTIMIZED STATUS
                var invalidOrderStatus = orderDetails.Where(x => x.OrderStatusCd != "OPTIMIZED").Select(x => x.OrderNo).ToList();
                if (invalidOrderStatus.Any())
                    return (string.Format("Order(s) {0} are not in OPTIMIZED Status", string.Join(",", invalidOrderStatus)), false);

                var validateList = orderList.GroupBy(x => (x.RouteNumber));
                foreach (var item in validateList)
                {
                    int routeCount = item.Count();
                    int modeCount = item.GroupBy(x => (x.Mode)).Select(x => x).FirstOrDefault().Count();
                    int scheduleDtCount = item.GroupBy(x => (x.ShedulePackDt)).Select(x => x).FirstOrDefault().Count();
                    //  int arivalTimeCount = item.GroupBy(x => (x.ArrivalTime)).Select(x => x).FirstOrDefault().Count();
                    if (modeCount != routeCount || scheduleDtCount != routeCount)
                    {
                        return ("Mode and Scheduled Pack Date should be same when selected Orders have same route number.", false);
                    }
                    var sequenceNumbers = item.OrderBy(x => x.Sequence).Select(x => x.Sequence).ToList();
                    for (int i = 1; i <= sequenceNumbers.Count(); i++)
                    {
                        if (i != sequenceNumbers[i - 1])
                        {
                            return ("Please fix the Sequence Numbers for Route No " + item.FirstOrDefault()?.RouteNumber, false);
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
                                return ("Packers Not Available for date " + item.Key + "", false);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (ex.Message, false);
            }
            return ("", true);
        }
        public async Task<(string resultMsg, bool result)> SaveBuildLoadUpload(List<BuildLoadSorting> orderList)
        {
            List<TlLoad> obNewLoad = new List<TlLoad>();
            List<string> lstLoadNo = new List<string>();
            List<TlCustOrder> orderlst = new List<TlCustOrder>();
            try
            {
                string userId = await _userService.GetLoggedOnUserId();
                _orderRepository.TransactionBegin();
                if (orderList.Count > 0)
                {
                    foreach (var item in orderList.OrderByDescending(x => x.RouteNumber))
                    {
                        var getOrderDtls = await _orderRepository.GetOrderByOrderNo(item.OrderNo);
                        if (!obNewLoad.Where(x => x.RouteNumber == item.RouteNumber).Any())
                        {
                            //Create Load for Order = 1 in Route =item.RouteNumber
                            TlLoad objLoad = new TlLoad();
                            objLoad.ActiveInd = "Y";
                            objLoad.LoadMaxPallets = Constants.LOAD_MAX_PALLETS;
                            objLoad.LoadMaxWgt = Constants.LOAD_MAX_WEIGHT;
                            objLoad.UserId = userId;
                            objLoad.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                            objLoad.RouteNumber = item.RouteNumber;
                            var loadResult = await _orderRepository.SaveLoadDetails(objLoad);
                            obNewLoad.Add(objLoad);
                            lstLoadNo.Add(Convert.ToString(objLoad.LoadNo));
                        }
                        getOrderDtls.LoadNo = obNewLoad.Where(x => x.RouteNumber == item.RouteNumber).FirstOrDefault().LoadNo;
                        getOrderDtls.RoutingDesc = Constants.ROUTINGDESC_TRUCKLOAD;
                        getOrderDtls.ScheduleDt = item.ShedulePackDt;
                        getOrderDtls.LoadSequence = item.Sequence;
                        getOrderDtls.OrderStatusCd = Constants.ORDERSTATUSSCHEDULED;
                        getOrderDtls.UpdateDate = await _convertDate.ConvertToEasternTime(DateTime.UtcNow);
                        getOrderDtls.UpdateUserId= await _userService.GetLoggedOnUserId(); ;
                        orderlst.Add(getOrderDtls);

                        var result = _mapper.Map<TlCustOrder>(getOrderDtls);
                        bool updateOrderDtls = false;
                        updateOrderDtls = await _orderRepository.UpdateOrder(result);
                       
                        if (!updateOrderDtls)
                        {
                            _orderRepository.RollBackTransaction();
                            return ("Error occurred in Saving Order details", false);
                        }
                    }
                        _orderRepository.CommitTransaction();
                        var order_no = String.Join(",", orderlst.Select(p => p.OrderNo));

                        await _orderEngine.GetScheduleCSV(order_no);
                        await SendOrderDetailsToAimbocs(order_no);
                        //Pricing Job
                        await SendOrdersforPricing(order_no);

                        return (string.Format("Build Load Process completed Successfully. New Loads are {0}.", string.Join(",", lstLoadNo.ToArray())), true);
                    
                }
                else
                    return ("No Orders found for Building Loads", false);
            }
            catch (Exception)
            {
                _orderRepository.RollBackTransaction();
            }
            return (Constants.MESSAGE_ERROR, false);
        }
        public async Task<(string resultMsg, bool result)> CreateBuildLoadData(dynamic file, int locNo)
        {
            try
            {
                List<TlBuildLoadTemp> orderList = new List<TlBuildLoadTemp>();
                string userId= await _userService.GetLoggedOnUserId(); 
                using (var reader = new StreamReader(file.OpenReadStream()))
                {
                    bool skipFirstRow = false;

                    while (reader.Peek() >= 0)
                    {

                        //First record is HEADER, skip it.
                        if (!skipFirstRow)
                        {
                            skipFirstRow = true;
                            var objReader = reader.ReadLineAsync();
                        }
                        //ORDERS ARE FROM SECOND ROW
                        else
                        {
                            var objReader = reader.ReadLineAsync();
                            string _routeNumber = objReader.Result.ToString().Split(',')[0];
                            string _loadSequence = objReader.Result.ToString().Split(',')[1];
                            string _scheduledt = objReader.Result.ToString().Split(',')[2];
                            string _orderNo = objReader.Result.ToString().Split(',')[3];                           
                            if (string.IsNullOrEmpty(_routeNumber) || string.IsNullOrEmpty(_loadSequence) || string.IsNullOrEmpty(_scheduledt) || string.IsNullOrEmpty(_orderNo))
                                return ("All Column data in the file are mandatory", false);
                            else
                            {
                                TlBuildLoadTemp newExcelRow = new TlBuildLoadTemp();
                                newExcelRow.OrderNo = _orderNo;
                                newExcelRow.RouteNo = Convert.ToInt32(_routeNumber);
                                newExcelRow.LoadSequence = Convert.ToInt32(_loadSequence);                                
                                newExcelRow.ScheduleDt = Convert.ToDateTime(_scheduledt);
                                orderList.Add(newExcelRow);
                            }
                        }
                    }

                }
                if (orderList.Any())
                {
                    bool insertResult = await _orderRepository.SaveTlBuildLoadTemp(orderList);
                    if (insertResult)
                    {
                        await CallBuildLoadProc(userId, locNo);
                        return ("Build Load Process started. You will receive mail once Build Load is completed", true);
                    }
                    else
                        return ("Build Load - Insert into Temp table failed", false);
                    /* var validateLoadDtls = await ValidateBuildLoadUpload(orderList);
                     if (validateLoadDtls.result)
                     {
                         var saveBuildLoadRes = await SaveBuildLoadUpload(orderList);
                         return saveBuildLoadRes;
                     }
                     else
                         return validateLoadDtls;*/
                }
                else
                    return ("No data found in the Excel/csv sheet", false);

            }
            catch (Exception ex)
            {
                return (ex.Message, false);
            }
        }
        public async Task<bool> CallBuildLoadProc(string userID, int locNo)
        {
            var parameters = new[] {
                new OracleParameter("in_user_id", OracleDbType.Varchar2)
                {
                  Direction = ParameterDirection.Input,
                  Value = userID
                },
                new OracleParameter("in_loc_no", OracleDbType.Varchar2)
                {
                  Direction = ParameterDirection.Input,
                  Value = locNo
                }
            };

            return await _orderRepository.BuildLoadUpdate(parameters);
        }
    }
}
