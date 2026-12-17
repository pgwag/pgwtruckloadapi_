using Lkq.Data.PGWTruckload.Interfaces;
using Lkq.Models.PGWTruckload;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualBasic;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Lkq.Data.PGWTruckload
{
    public partial class OrderRepository : IOrderRepository
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidParmCache _validParmCache;
        public OrderRepository(IUnitOfWork unitOfWork, IValidParmCache validParmCache)
        {
            _unitOfWork = unitOfWork; ;
            _validParmCache = validParmCache;
        }
        //Get order list by Customer No.
        public async Task<IEnumerable<TlCustOrder>> GetOrdersByCustNo(int? custNo, string OrderStatusCd)
        {
            if (OrderStatusCd == "ALLSTATUS")
            {
                return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.ShipToNo == custNo);
            }
            else
                return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.ShipToNo == custNo && a.OrderStatusCd == OrderStatusCd);
        }
        //Get order list by Keyword
        public async Task<IEnumerable<TlCustOrder>> GetOrdersByKeyword(string keyword, string OrderStatusCd)
        {
            if (OrderStatusCd == "ALLSTATUS")
            {
                return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.OldShipToNo.StartsWith(keyword.ToUpper()));
            }
            else
                return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.OldShipToNo.StartsWith(keyword.ToUpper()) && a.OrderStatusCd == OrderStatusCd);
        }
        public async Task<IEnumerable<TlCustOrder>> GetOrdersByStatus(string OrderStatusCd)
        {
            if (OrderStatusCd == "ALLSTATUS")
            {
                return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync();
            }
            else
                return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.OrderStatusCd == OrderStatusCd);
        }
        //Get order list by Order No.
        public async Task<IEnumerable<TlCustOrder>> GetOrdersByOrderNo(string orderNo, string OrderStatusCd)
        {
            if (OrderStatusCd == "ALLSTATUS")
            {
                return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.OrderNo == orderNo);
            }
            else
                return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.OrderNo == orderNo && a.OrderStatusCd == OrderStatusCd);
        }
        public async Task<IEnumerable<TlCustOrder>> GetBreakOrdersByOrderNo(string orderNo, int locNo)
        {
            return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.OrderNo == orderNo && (a.OrderStatusCd == "NEW"  || a.OrderStatusCd == "RELEASED") && a.LocNo ==locNo);
        }

        //Get order list by Part No.
        public async Task<IEnumerable<TlCustOrderPart>> GetOrdersByPartNo(string partNo)
        {
            return await _unitOfWork.Repository<TlCustOrderPart>().FindAllAsync(a => a.PartNo == partNo.ToUpper());
        }

        //Get all list of orders
        public async Task<IEnumerable<TlCustOrder>> GetOrdersListAsync()
        {
            return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync();
        }

        //Get order Info by Order No.
        public async Task<IEnumerable<TlCustOrderHist>> GetClosedOrderInfo(string orderNo)
        {
            return await _unitOfWork.Repository<TlCustOrderHist>().FindAllAsync(a => a.OrderNo == orderNo);
        }

        //Get Alt Header by Order No. from TlCustomerShipto
        public async Task<IEnumerable<TlCustomerShipto>> GetAltHeaderInfo(long? shipToNo)
        {
            return await _unitOfWork.Repository<TlCustomerShipto>().FindAllAsync(a => a.ShipToNo == shipToNo);
        }
        //Get Export Profile by Order No.

        public async Task<IEnumerable<TlCustOrder>> GetExportProfile(string orderNo)
        {
            return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.OrderNo == orderNo);
        }
        public async Task<IEnumerable<TlCustomerExport>> GetCustExport(long shipToNo)
        {
            return await _unitOfWork.Repository<TlCustomerExport>().FindAllAsync(a => a.ShipToNo == shipToNo);
        }
        public async Task<TlCustomerExport> GetCustomerExport(long shipToNo)
        {
            return await _unitOfWork.Repository<TlCustomerExport>().GetByIdAsync(shipToNo);
        }
        public async Task<IEnumerable<TlCustOrderExport>> GetCustOrderExport(string orderNo)
        {
            return await _unitOfWork.Repository<TlCustOrderExport>().FindAllAsync(a => a.OrderNo == orderNo);
        }
        public async Task<IEnumerable<TlCustOrderExportHist>> GetCustOrderExportHist(string orderNo)
        {
            return await _unitOfWork.Repository<TlCustOrderExportHist>().FindAllAsync(a => a.OrderNo == orderNo);
        }
        public async Task<IEnumerable<TlCustOrderCmnt>> GetOrderLinesInfoFromCmnt(string orderNo)
        {
            return await _unitOfWork.Repository<TlCustOrderCmnt>().FindAllAsync(a => a.OrderNo == orderNo);
        }
        public async Task<IEnumerable<TlCustOrderCmnt>> GetOrderLinesNotesInfoFromCmnt(string orderNo, int LineNo)
        {
            return await _unitOfWork.Repository<TlCustOrderCmnt>().FindAllAsync(a => a.OrderNo == orderNo && a.LineNo == LineNo);
        }
        public async Task<IEnumerable<TlCustOrderCmntHist>> GetOrderLinesInfoFromCmntHist(string orderNo)
        {
            return await _unitOfWork.Repository<TlCustOrderCmntHist>().FindAllAsync(a => a.OrderNo == orderNo);
        }
        public async Task<IEnumerable<TlCustOrderPart>> GetCustOrderPartInfo(string orderNo)
        {
            return await _unitOfWork.Repository<TlCustOrderPart>().FindAllAsync(a => a.OrderNo == orderNo);
        }
        public async Task<IEnumerable<TlCustOrderPartHist>> GetClosedOrderLinesInfo(string orderNo)
        {
            return await _unitOfWork.Repository<TlCustOrderPartHist>().FindAllAsync(a => a.OrderNo == orderNo);
        }
        public async Task<IEnumerable<TlCustOrder>> GetOrderLinesInfoFromCustOrder(string orderNo)
        {
            return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.OrderNo == orderNo);
        }
        public async Task<IEnumerable<TlCustOrder>> GetAIMBOCS(string orderNo)
        {
            return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.OrderNo == orderNo);
        }
        public async Task<IEnumerable<TlLoadOrder>> GetAIMBOCSDetails(string orderNo)
        {
            return await _unitOfWork.Repository<TlLoadOrder>().FindAllAsync(a => a.OrderNo == orderNo);
        }
        public async Task<IEnumerable<OrderHeader>> GetAIMBOCSFromOrderHdr(string orderNo)
        {
            return await _unitOfWork.Repository<OrderHeader>().FindAllAsync(a => a.OrderId == orderNo);
        }

        public async Task<IEnumerable<TlLoadOrderHist>> GetAIMBOCSFromLoadOrderHist(string orderNo)
        {
            return await _unitOfWork.Repository<TlLoadOrderHist>().FindAllAsync(a => a.OrderNo == orderNo);
        }
        public async Task<IEnumerable<TlLoadHist>> GetAIMBOCSFromTlLoadHist(int? loadNo)
        {
            return await _unitOfWork.Repository<TlLoadHist>().FindAllAsync(a => a.LoadNo == loadNo);
        }
        public async Task<IEnumerable<TlLoad>> GetAIMBOCSFromTlLoad(int? loadNo)
        {
            return await _unitOfWork.Repository<TlLoad>().FindAllAsync(a => a.LoadNo == loadNo);
        }
        public async Task<TlCustOrder> GetOrderByOrderNo(string orderNo)
        {
            return await _unitOfWork.Repository<TlCustOrder>().GetByIdAsync(orderNo);
        }

        public async Task<IEnumerable<TlCustomerNotes>> GetCustomerNoteDetails(long custNoteId, int RPC, int Man)
        {
            return await _unitOfWork.Repository<TlCustomerNotes>().FindAllAsync(x => x.CustNoteId == custNoteId && (x.NoteTypeId == RPC || x.NoteTypeId == Man));
        }
        public async Task<IEnumerable<TlCustomerNoteXref>> GetCustomerNoteXrefDetails(long custNo)
        {
            return await _unitOfWork.Repository<TlCustomerNoteXref>().FindAllAsync(x => x.CustNo == custNo || x.ShipToNo == custNo);
        }
        public async Task<IEnumerable<TlCustomerShiptoNote>> GetCustomerShiptoNotesDetails(long shiptoNo, string strRPC, string strMan)
        {
            return await _unitOfWork.Repository<TlCustomerShiptoNote>().FindAllAsync(x => x.ShipToNo == shiptoNo && (x.CustNotesType.NoteType == strRPC || x.CustNotesType.NoteType == strMan));
        }
        public async Task<IEnumerable<TlCustomerNoteType>> GetAllCustomerNoteTypeList()
        {
            return await _unitOfWork.Repository<TlCustomerNoteType>().FindAllAsync();
        }
        public async Task<IEnumerable<TlCustOrder>> GetOrderHeaderInfoByOrderNo(string orderNo)
        {
            return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.OrderNo == orderNo);
        }
        public async Task<IEnumerable<TlCustOrderHist>> GetClosedOrdersByOrderNo(string orderNo, string orderStatusCd)
        {
            return await _unitOfWork.Repository<TlCustOrderHist>().FindAllAsync(orderStatusCd == "ALLSTATUS" ?
                        (a => a.OrderNo == orderNo) :
                        (a => a.OrderNo == orderNo && a.OrderStatusCd == orderStatusCd));
        }
        public async Task<IEnumerable<TlCustOrderHist>> GetClosedReInvoiceOrdersByOrderNo(string orderNo, string orderStatusCd)
        {
            return await _unitOfWork.Repository<TlCustOrderHist>().
            FindAllAsync(orderStatusCd == "ALLSTATUS" ?
            (a => a.OrderNo == orderNo && (a.OrderStatusCd == "SHIPPED" || a.OrderStatusCd == "INVOICED"))
            : a => a.OrderNo == orderNo && a.OrderStatusCd == orderStatusCd);
        }
        public async Task<IEnumerable<TlCustOrderHist>> GetClosedOrdersByCustNo(long custNo, string orderStatusCd)
        {
            return await _unitOfWork.Repository<TlCustOrderHist>().FindAllAsync(orderStatusCd == "ALLSTATUS" ?
                        (a => a.ShipToNo == custNo) :
                        (a => a.ShipToNo == custNo && a.OrderStatusCd == orderStatusCd));
        }
        public async Task<IEnumerable<TlCustOrderHist>> GetClosedReInvoiceOrdersByCustNo(long custNo, string orderStatusCd)
        {
            return await _unitOfWork.Repository<TlCustOrderHist>().FindAllAsync(orderStatusCd == "ALLSTATUS" ?
                        (a => a.ShipToNo == custNo && (a.OrderStatusCd == "SHIPPED" || a.OrderStatusCd == "INVOICED")) :
                        (a => a.ShipToNo == custNo && a.OrderStatusCd == orderStatusCd));
        }
        public async Task<IEnumerable<TlCustOrderHist>> GetClosedOrdersByKeyword(string keyword, string orderStatusCd)
        {
            return await _unitOfWork.Repository<TlCustOrderHist>().FindAllAsync(orderStatusCd == "ALLSTATUS" ?
                        (a => a.OldShipToNo.StartsWith(keyword.ToUpper())) :
                        (a => a.OldShipToNo.StartsWith(keyword.ToUpper()) && a.OrderStatusCd == orderStatusCd));
        }
        public async Task<IEnumerable<TlCustOrderHist>> GetClosedReInvoiceOrdersByKeyword(string keyword, string orderStatusCd)
        {
            return await _unitOfWork.Repository<TlCustOrderHist>().FindAllAsync(orderStatusCd == "ALLSTATUS" ?
                        (a => a.OldShipToNo.StartsWith(keyword.ToUpper()) && (a.OrderStatusCd == "SHIPPED" || a.OrderStatusCd == "INVOICED")) :
                        (a => a.OldShipToNo.StartsWith(keyword.ToUpper()) && a.OrderStatusCd == orderStatusCd));
        }
        public async Task<IEnumerable<TlCustOrderPartHist>> GetClosedOrdersByPartNo(string partNo)
        {
            return await _unitOfWork.Repository<TlCustOrderPartHist>().FindAllAsync(a => a.PartNo.ToUpper() == partNo.ToUpper() && a.OrderQty > 0);
        }
        public async Task<IEnumerable<TlCustOrderPartHist>> GetClosedOrderPartForCreditMemoByPartNo(string partNo)
        {
            return await _unitOfWork.Repository<TlCustOrderPartHist>().FindAllAsync(a => a.PartNo.ToUpper() == partNo.ToUpper() && a.OrderQty != 0);
        }
        public async Task<IEnumerable<TlCustOrderHist>> GetClosedOrderByOrderNo(List<string> lstOrderNos, string orderStatusCd)
        {
            return await _unitOfWork.Repository<TlCustOrderHist>().FindAllAsync(orderStatusCd == "ALLSTATUS" ?
                        (a => lstOrderNos.Contains(a.OrderNo)) :
                        (a => lstOrderNos.Contains(a.OrderNo) && a.OrderStatusCd == orderStatusCd));
        }
        public async Task<IEnumerable<TlCustOrderHist>> GetClosedReInvoiceOrderByOrderNo(List<string> lstOrderNos, string orderStatusCd)
        {
            return await _unitOfWork.Repository<TlCustOrderHist>().FindAllAsync(orderStatusCd == "ALLSTATUS" ?
                        (a => lstOrderNos.Contains(a.OrderNo) && (a.OrderStatusCd == "SHIPPED" || a.OrderStatusCd == "INVOICED")) :
                        (a => lstOrderNos.Contains(a.OrderNo) && a.OrderStatusCd == orderStatusCd));
        }
        public async Task<IEnumerable<TlCustOrderHist>> GetClosedOrderByOrderNumber(string orderNo)
        {
            return await _unitOfWork.Repository<TlCustOrderHist>().FindAllAsync(a => a.OrderNo == orderNo);

        }
        public async Task<IEnumerable<TlCustOrderHist>> GetClosedOrderByInvoiceDate(string startInvoiceDt, string endInvoiceDt, string orderStatusCd)
        {
            return await _unitOfWork.Repository<TlCustOrderHist>().FindAllAsync(orderStatusCd == "ALLSTATUS" ?
                        (a => a.InvoiceDt >= Convert.ToDateTime(startInvoiceDt) && a.InvoiceDt <= Convert.ToDateTime(endInvoiceDt)) :
                        (a => a.InvoiceDt >= Convert.ToDateTime(startInvoiceDt) && a.InvoiceDt <= Convert.ToDateTime(endInvoiceDt) && a.OrderStatusCd == orderStatusCd));
        }
        public async Task<IEnumerable<TlCustOrderHist>> GetClosedReInvoiceOrderByInvoiceDate(string startInvoiceDt, string endInvoiceDt, string orderStatusCd)
        {
            return await _unitOfWork.Repository<TlCustOrderHist>().FindAllAsync(orderStatusCd == "ALLSTATUS" ?
                        (a => a.InvoiceDt >= Convert.ToDateTime(startInvoiceDt) && a.InvoiceDt <= Convert.ToDateTime(endInvoiceDt) && (a.OrderStatusCd == "SHIPPED" || a.OrderStatusCd == "INVOICED")) :
                        (a => a.InvoiceDt >= Convert.ToDateTime(startInvoiceDt) && a.InvoiceDt <= Convert.ToDateTime(endInvoiceDt) && a.OrderStatusCd == orderStatusCd));
        }
        public async Task<IEnumerable<TlCustOrder>> GetOrderByOrderedDate(string startDt, string endDt, int locNo)
        {
            return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.OrderDt.Value.Date >= Convert.ToDateTime(startDt).Date
            && a.OrderDt.Value.Date <= Convert.ToDateTime(endDt).Date && (a.OrderStatusCd == "NEW" || a.OrderStatusCd == "RELEASED") && a.LocNo == locNo);
        }
        public async Task<IEnumerable<TlCustOrderHist>> GetClosedOrdersByInvoiceNo(long invoiceNo, string orderStatusCd)
        {
            return await _unitOfWork.Repository<TlCustOrderHist>().FindAllAsync(orderStatusCd == "ALLSTATUS" ?
                        (a => a.InvoiceNo == invoiceNo) :
                        (a => a.InvoiceNo == invoiceNo && a.OrderStatusCd == orderStatusCd));
        }
        public async Task<IEnumerable<TlCustOrderHist>> GetClosedReInvoiceOrdersByInvoiceNo(long invoiceNo, string orderStatusCd)
        {
            return await _unitOfWork.Repository<TlCustOrderHist>().FindAllAsync(orderStatusCd == "ALLSTATUS" ?
                        (a => a.InvoiceNo == invoiceNo && (a.OrderStatusCd == "SHIPPED" || a.OrderStatusCd == "INVOICED")) :
                        (a => a.InvoiceNo == invoiceNo && a.OrderStatusCd == orderStatusCd));
        }
        public async Task<IEnumerable<TlCustOrderHist>> GetClosedOrdersByOrderStatus(string orderStatus)
        {
            return await _unitOfWork.Repository<TlCustOrderHist>().FindAllAsync(a => a.OrderStatusCd == orderStatus);
        }
        public async Task<IEnumerable<ArgPartMaster>> GetPartNo(string partNo)
        {
            return await _unitOfWork.Repository<ArgPartMaster>().FindAllAsync(x => x.ArgPartNo.StartsWith(partNo.ToUpper()));
        }
        public async Task<IEnumerable<ArgPartMaster>> GetEnvelopPartFromMaster(List<string> partNo)
        {
            return await _unitOfWork.Repository<ArgPartMaster>().FindAllAsync(x => partNo.Contains(x.ArgPartNo.Replace(" ", "")) && x.PartGroupCd != "G");
        }
        public async Task<IEnumerable<ArgPartMaster>> GetActivePartNo(string partNo)
        {
            return await _unitOfWork.Repository<ArgPartMaster>().FindAllAsync(x => x.ArgPartNo.StartsWith(partNo.ToUpper()));
        }
        //public async Task<IEnumerable<TlCustOrderPartHist>> GetPartNo(string partNo)
        //{
        //    return await _unitOfWork.Repository<TlCustOrderPartHist>().FindAllAsync(a => a.PartNo.Contains(partNo.ToUpper()));
        //}
        public async Task<string> GetMaxOrderNo()
        {
            string maxCustId = await _unitOfWork.Repository<TlCustOrder>().GetMaxValue(x => x.OrderNo == x.OrderNo, x => x.OrderNo);
            return maxCustId;
        }
        public async Task<string> GetMaxCancelOrderNo()
        {
            string maxCustId = await _unitOfWork.Repository<TlCustOrderCancel>().GetMaxValue(x => x.OrderNo == x.OrderNo, x => x.OrderNo);
            return maxCustId;
        }

        public async Task<TlLoad> GetLoadDetailsByLoadNo(int? loadNo)
        {
            return await _unitOfWork.Repository<TlLoad>().GetByLoadIdAsync((int)loadNo);
        }
        public async Task<long?> GetInvoiceNo()
        {
            long? maxCustId = await _unitOfWork.Repository<TlCustOrder>().GetMaxValue(x => x.InvoiceNo == x.InvoiceNo, x => x.InvoiceNo);
            return maxCustId;
        }
        public async Task<bool> SaveOrderDetails(TlCustOrder model)
        {
            await _unitOfWork.Repository<TlCustOrder>().AddAsync(model);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<bool> SaveLoadDetails(TlLoad model)
        {
            await _unitOfWork.Repository<TlLoad>().AddAsync(model);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<bool> SaveCustOrderExportDetails(TlCustOrderExport model)
        {
            await _unitOfWork.Repository<TlCustOrderExport>().AddAsync(model);
            _unitOfWork.Complete();
            return true;
        }

        public async Task<bool> SaveCustOrderDetails(TlCustOrderProfile model)
        {
            await _unitOfWork.Repository<TlCustOrderProfile>().AddAsync(model);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<IEnumerable<ValidParm>> GetValidParmsList()
        {
            return await _validParmCache.GetAllAsync();
        }
        public async Task<IEnumerable<TlCustOrder>> GetAllOrders()
        {
            return await _unitOfWork.Repository<TlCustOrder>().GetAllAsync();
        }

        public async Task<IEnumerable<TlCustOrderHist>> GetAllClosedOrders()
        {
            return await _unitOfWork.Repository<TlCustOrderHist>().GetAllAsync();
        }
        public async Task<long> GetMaxOrderLineNo(string OrderNo)
        {
            var OrderLineNo = await _unitOfWork.Repository<TlCustOrderPart>().GetMaxValue(x => x.OrderNo == OrderNo, x => x.LineNo);
            return OrderLineNo;
        }
        public async Task<long> GetMaxLineNoInPartCancel(string OrderNo)
        {
            var OrderLineNo = await _unitOfWork.Repository<TlCustOrderPartCancel>().GetMaxValue(x => x.OrderNo == OrderNo, x => x.LineNo);
            return OrderLineNo;
        }
        public async Task<bool> SaveOrderLine(TlCustOrderPart orderLine)
        {
            await _unitOfWork.Repository<TlCustOrderPart>().AddAsync(orderLine);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<IEnumerable<TlCustOrderPart>> checkForDuplicateOrderLine(string orderNo, string partNo)
        {
            return await _unitOfWork.Repository<TlCustOrderPart>().FindAllAsync(a => a.OrderNo == orderNo && a.PartNo == partNo);
        }

        public async Task<IEnumerable<TlCustOrder>> GetCustOrderInfoToEdit(string orderNo)
        {
            return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.OrderNo == orderNo);
        }
        public async Task<bool> UpdateOrder(TlCustOrder custOrder)
        {
            await _unitOfWork.Repository<TlCustOrder>().UpdateAsync(custOrder);
            return true;
        }
        public async Task<bool> UpdateOrdersList(List<TlCustOrder> custOrder)
        {
            await _unitOfWork.Repository<TlCustOrder>().UpdateRangeAsync(custOrder);
            return true;
        }
        public async Task<bool> UpdateLoad(TlLoad load)
        {
            await _unitOfWork.Repository<TlLoad>().UpdateAsync(load);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<bool> UpdateOrderLine(TlCustOrderPart orderLines)
        {
            await _unitOfWork.Repository<TlCustOrderPart>().UpdateAsync(orderLines);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<bool> UpdateOrderLine(List<TlCustOrderPart> orderLines)
        {
            await _unitOfWork.Repository<TlCustOrderPart>().UpdateRangeAsync(orderLines);
            //_unitOfWork.Complete();
            return true;
        }
        public async Task<bool> DeleteOrderLine(TlCustOrderPart orderLines)
        {
            await _unitOfWork.Repository<TlCustOrderPart>().RemoveAsync(orderLines);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<bool> DeleteOpenOrder(TlCustOrder order)
        {
            await _unitOfWork.Repository<TlCustOrder>().RemoveAsync(order);
            _unitOfWork.Complete();
            return true;
        }
        public void TransactionBegin()
        {
            _unitOfWork.StartTransaction();
        }

        public void CommitTransaction()
        {
            _unitOfWork.EndTransaction();
            _unitOfWork.Complete();
        }

        public void RollBackTransaction()
        {
            _unitOfWork.RollBackTransaction();
        }

        public async Task<bool> UpdateLoadDetailsInLoadOrderForCombineOrder(List<TlLoadOrder> model)
        {
            await _unitOfWork.Repository<TlLoadOrder>().UpdateRangeAsync(model);
            //_unitOfWork.Complete();
            return true;
        }
        public async Task<bool> UpdateLoadDetailsForBreakOrders(TlLoadOrder model)
        {
            await _unitOfWork.Repository<TlLoadOrder>().UpdateAsync(model);
            //_unitOfWork.Complete();
            return true;
        }
        public async Task<bool> UpdateOrderNoForBreakOrders(List<TlCustOrderPallet> model)
        {
            await _unitOfWork.Repository<TlCustOrderPallet>().UpdateRangeAsync(model);
            //_unitOfWork.Complete();
            return true;
        }

        public async Task<bool> UpdateLoadDetailsForBuildLoad(List<TlLoad> model)
        {
            await _unitOfWork.Repository<TlLoad>().UpdateRangeAsync(model);
            //_unitOfWork.Complete();
            return true;
        }
        public async Task<bool> SaveLoadDetailsForCombineOrder(TlLoad model)
        {
            await _unitOfWork.Repository<TlLoad>().UpdateAsync(model);
            //_unitOfWork.Complete();
            return true;
        }
        public async Task<bool> SaveBuildLoadDetailsLoad(List<TlLoad> model)
        {
            await _unitOfWork.Repository<TlLoad>().AddRangeAsync(model);
            //_unitOfWork.Complete();
            return true;
        }
        public async Task<bool> SaveCombineOrderDetailsInCancel(List<TlCustOrderPartCancel> model)
        {
            await _unitOfWork.Repository<TlCustOrderPartCancel>().AddRangeAsync(model);
            //_unitOfWork.Complete();
            return true;
        }
        public async Task<bool> SaveOrderDetailsInCancel(List<TlCustOrderCancel> model)
        {
            await _unitOfWork.Repository<TlCustOrderCancel>().AddRangeAsync(model);
            //_unitOfWork.Complete();
            return true;
        }
        public async Task<bool> SaveOrderInCancel(TlCustOrderCancel model)
        {
            await _unitOfWork.Repository<TlCustOrderCancel>().AddAsync(model);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<bool> SaveOrderCmntDetailsInCancel(List<TlCustOrderCmntCancel> model)
        {
            await _unitOfWork.Repository<TlCustOrderCmntCancel>().AddRangeAsync(model);
            //_unitOfWork.Complete();
            return true;
        }
        public async Task<bool> DeleteOrderPart(List<TlCustOrderPart> orderParts)
        {
            await _unitOfWork.Repository<TlCustOrderPart>().DeleteRangeAsync(orderParts);
            //_unitOfWork.Complete();
            return true;
        }
        public async Task<bool> DeleteOrder(List<TlCustOrder> order)
        {
            await _unitOfWork.Repository<TlCustOrder>().DeleteRangeAsync(order);
            //_unitOfWork.Complete();
            return true;
        }
        public async Task<bool> DeleteCmntOrders(List<TlCustOrderCmnt> model)
        {
            await _unitOfWork.Repository<TlCustOrderCmnt>().DeleteRangeAsync(model);
            //_unitOfWork.Complete();
            return true;
        }

        public async Task<bool> SaveOrderComnts(IEnumerable<TlCustOrderCmnt> model)
        {
            await _unitOfWork.Repository<TlCustOrderCmnt>().AddRangeAsync(model);
            //_unitOfWork.Complete();
            return true;
        }
        public async Task<IEnumerable<TlPriceType>> GetPriceType()
        {
            return await _unitOfWork.Repository<TlPriceType>().FindAllAsync();
        }

        public async Task<bool> UpdateOrderExportProfile(TlCustOrder order)
        {
            try
            {
                await _unitOfWork.Repository<TlCustOrder>().UpdateAsync(order);
                _unitOfWork.Complete();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<bool> UpdateCustOrderExportProfile(TlCustOrderExport customer)
        {
            try
            {
                await _unitOfWork.Repository<TlCustOrderExport>().UpdateAsync(customer);
                _unitOfWork.Complete();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<bool> UpdateCustOrderProfile(TlCustOrderProfile customer)
        {
            try
            {
                await _unitOfWork.Repository<TlCustOrderProfile>().UpdateAsync(customer);
                _unitOfWork.Complete();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<TlCustOrderProfile> GetCustOrderProfileById(string orderNo)
        {
            return await _unitOfWork.Repository<TlCustOrderProfile>().GetByIdAsync(orderNo);
        }

        public async Task<TlCustOrderProfileHist> GetCustOrderProfileHistById(string orderNo)
        {
            return await _unitOfWork.Repository<TlCustOrderProfileHist>().GetByIdAsync(orderNo);
        }
        public async Task<TlCustOrder> GetOrderDetailsAsNoTrack(string orderNo)
        {
            return await _unitOfWork.Repository<TlCustOrder>().GetByTrackIdAsync(x => x.OrderNo == orderNo);
        }
        public async Task<IEnumerable<ArgPartMaster>> GetMasterPartById(string partNo)
        {
            return await _unitOfWork.Repository<ArgPartMaster>().FindAllAsync(x => x.ArgPartNo.Replace(" ", "") == partNo.Replace(" ", ""));
        }

        public async Task<bool> SaveOrder(TlCustOrder model)
        {
            await _unitOfWork.Repository<TlCustOrder>().AddAsync(model);
            _unitOfWork.Complete();
            return true;

        }
        public async Task<bool> SaveOrderPart(IEnumerable<TlCustOrderPart> model)
        {
            await _unitOfWork.Repository<TlCustOrderPart>().AddRangeAsync(model);
            //_unitOfWork.Complete();
            return true;
        }
        public async Task<bool> UpdateOrderBulk(IEnumerable<TlCustOrder> custOrderList)
        {
            await _unitOfWork.Repository<TlCustOrder>().UpdateRangeAsync(custOrderList);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<IEnumerable<TlPrice>> GetPriceList(int partUidNo)
        {
            return await _unitOfWork.Repository<TlPrice>().GetAllByTrackIdAsync(x => x.PartUidNo == partUidNo);
        }

        public async Task<IEnumerable<TlRestrictCatgry>> GetRestrictCatgryList(string restrictedCatgryCd)
        {
            return await _unitOfWork.Repository<TlRestrictCatgry>().FindAllAsync(x => x.ActiveInd == "Y" && x.RestrictCatgryCd == restrictedCatgryCd);
        }

        public async Task<IEnumerable<CustOpenToBuyView>> GetCustOpenToBuyPartList(long custNo, string restrictedCatgryCd)
        {
            return await _unitOfWork.Repository<CustOpenToBuyView>().FindAllAsync(x => x.CustNo == custNo && x.RestrictCatgryCd == restrictedCatgryCd);
        }

        public async Task<IEnumerable<NoCombineOrderShipto>> GetnoCombineOrderShiptoKeyword(string oldCust)
        {
            return await _unitOfWork.Repository<NoCombineOrderShipto>().FindAllAsync(x => x.OldShiptoNo.StartsWith(oldCust.ToUpper()));
        }
        public async Task<IEnumerable<NoCombineOrderShipto>> GetnoCombineOrderShiptoNo(long shipNo)
        {
            return await _unitOfWork.Repository<NoCombineOrderShipto>().FindAllAsync(x => x.ShipToNo == shipNo);
        }
        public async Task<IEnumerable<TLInvt>> GetPartInventoryByPartUidNo(int partUidNo, int? locNo)
        {
            return await _unitOfWork.Repository<TLInvt>().FindAllAsync(x => x.PartUidNo == partUidNo && x.LocNo == locNo);
        }
        public async Task<IEnumerable<TLInvt>> GetAllPartInventory(List<int> partUidNo)
        {
            return await _unitOfWork.Repository<TLInvt>().FindAllAsync(x => partUidNo.Contains(x.PartUidNo));
        }
        public async Task<IEnumerable<TlCustOrder>> GetOrderListBasedOnStatus(long shiptoNo, string firstStatus, string secondStatus, string releasedStatus, string route)
        {
            return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(x => x.ShipToNo == shiptoNo && (x.OrderStatusCd == firstStatus || x.OrderStatusCd == secondStatus || x.OrderStatusCd == releasedStatus) && x.RoutingDesc == route);
        }
        public async Task<IEnumerable<TlCustOrder>> GetOrderListBasedOnKeyword(string keyword, string firstStatus, string secondStatus, string releasedStatus, string route)
        {
            return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(x => x.OldShipToNo.StartsWith(keyword.ToUpper()) && (x.OrderStatusCd == firstStatus || x.OrderStatusCd == secondStatus || x.OrderStatusCd == releasedStatus) && x.RoutingDesc == route);
        }

        public async Task<IEnumerable<TlCustOrder>> GetOrderListBasedOnStatusForBuildLoad(string orderNo, string routeTruckload, string routeLTL)
        {
            if (orderNo == null)
                return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(x => x.RoutingDesc == routeTruckload || x.RoutingDesc == routeLTL);
            else
                return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(x => x.OrderNo == orderNo && (x.RoutingDesc == routeTruckload || x.RoutingDesc == routeLTL));
        }

        public async Task<IEnumerable<TlCustOrder>> GetOrderListForBuildLoadHistory(string orderNo, int? loadNo, string fromDt, string toDt, string status)
        {
            if (orderNo != null)
                return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(x => x.OrderNo == orderNo);
            else if (fromDt != null && toDt != null)
                return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.ScheduleDt >= Convert.ToDateTime(fromDt) && a.ScheduleDt <= Convert.ToDateTime(toDt));
            else
                return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(x => x.LoadNo == loadNo);
        }

        public async Task<bool> SaveOrderPartComnts(IEnumerable<TlCustOrderCmnt> model)
        {
            await _unitOfWork.Repository<TlCustOrderCmnt>().AddRangeAsync(model);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<bool> UpdatePartInventoryQuantity(List<TLInvt> partInventory)
        {
            await _unitOfWork.Repository<TLInvt>().UpdateRangeAsync(partInventory);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<int> GetMaxCustOrderCmntEtxtraLineNo(string OrderNo, int LineNo)
        {
            var MaxCmntExtraLineNo = await _unitOfWork.Repository<TlCustOrderCmnt>().GetMaxValue(x => x.OrderNo == OrderNo && x.LineNo == LineNo, x => x.ExtraLineNo);
            return MaxCmntExtraLineNo;
        }
        public async Task<bool> SaveCustOrderCmnt(TlCustOrderCmnt custOrderCmnt)
        {
            await _unitOfWork.Repository<TlCustOrderCmnt>().AddAsync(custOrderCmnt);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<bool> UpdateCustOrderCmnt(TlCustOrderCmnt custOrderCmnt)
        {
            await _unitOfWork.Repository<TlCustOrderCmnt>().UpdateAsync(custOrderCmnt);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<bool> DeleteCustOrderCmnt(TlCustOrderCmnt custOrderCmnt)
        {
            await _unitOfWork.Repository<TlCustOrderCmnt>().RemoveAsync(custOrderCmnt);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<IEnumerable<TlInterchg>> GetInterchgInfo()
        {
            return await _unitOfWork.Repository<TlInterchg>().FindAllAsync();
        }

        public async Task<IEnumerable<TlGlassPart>> GetGlassPartsByPartNo(string partNo)
        {
            return await _unitOfWork.Repository<TlGlassPart>().FindAllAsync(x => x.ArgPartNo.Replace(" ", "") == partNo.Replace(" ", ""));
        }

        public async Task<IEnumerable<TlSundryPart>> GetSundryPartByPartNo(string partNo)
        {
            return await _unitOfWork.Repository<TlSundryPart>().FindAllAsync(x => x.ArgPartNo.Replace(" ", "") == partNo.Replace(" ", ""));
        }
        public async Task<TlLoadOrder> GetLoadOrderDetailsByOrderNo(string orderNo)
        {
            return await _unitOfWork.Repository<TlLoadOrder>().GetByIdAsync(orderNo);
        }
        public async Task<bool> SendTransmitOrdersToWins(OracleParameter[] input)
        {
            return await _unitOfWork.ExecuteStoredProcedure("begin TRUCKLOAD.P_tl_get_TransmitOrder(:in_order_no); end;", input);
        }
        public async Task<bool> SendOrderDetailsTOAimbocs(OracleParameter[] input)
        {
            return await _unitOfWork.ExecuteStoredProcedure("begin TRUCKLOAD.P_tl_get_aimorder(:in_order_no); end;", input);
        }
        public async Task<bool> SendDeletedOrderDetailstoAimbocs(OracleParameter[] input)
        {
            return await _unitOfWork.ExecuteStoredProcedure("begin TRUCKLOAD.P_TL_DELETE_ORDER(:in_order_no); end;", input);
        }
        public async Task<bool> SendTransmitOrdersAddOnToWins(OracleParameter[] input)
        {
            return await _unitOfWork.ExecuteStoredProcedure("begin TRUCKLOAD.P_tl_get_TransOrder_ADDON(:in_order_no); end;", input);
        }
        public async Task<bool> GetScheduleCSV(OracleParameter[] input)
        {
            return await _unitOfWork.ExecuteStoredProcedure("begin TRUCKLOAD.P_TL_GET_SCHEDULE_CSV(:in_order_no); end;", input);
        }
        public async Task<bool> GetOptimizationCSV(OracleParameter[] input)
        {
            return await _unitOfWork.ExecuteStoredProcedure("begin TRUCKLOAD.P_TL_GET_OPTIMIZATION_CSV(:in_order_no); end;", input);
        }
        public async Task<IEnumerable<TlCustOrder>> GetTransmitOrders(int loadNo, string status, string scheduleDt)
        {
            if (loadNo > 0 && (status != null && status != string.Empty) && (scheduleDt != null && scheduleDt != string.Empty))
            {
                if (status.ToUpper() == "ALL")
                    return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.LoadNo == loadNo && (a.OrderStatusCd == "SCHEDULED" ||
                    a.OrderStatusCd == "ADD-ON") && a.ScheduleDt.ToString().Trim() == scheduleDt);
                else
                    return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.LoadNo == loadNo && a.OrderStatusCd == status.ToUpper() &&
                    a.ScheduleDt.ToString().Trim() == scheduleDt);
            }
            else if (loadNo > 0 && (status != null && status != string.Empty) && (scheduleDt == null || scheduleDt == string.Empty))
            {
                if (status.ToUpper() == "ALL")
                    return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.LoadNo == loadNo && (a.OrderStatusCd == "SCHEDULED" || a.OrderStatusCd == "ADD-ON"));
                else
                    return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.LoadNo == loadNo && a.OrderStatusCd == status.ToUpper());
            }
            else if (loadNo > 0 && (status == null || status == string.Empty) && (scheduleDt != null && scheduleDt != string.Empty))
            {
                return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.LoadNo == loadNo && a.ScheduleDt.ToString().Trim() == scheduleDt);
            }
            else if (loadNo == 0 && (status != null && status != string.Empty) && (scheduleDt != null && scheduleDt != string.Empty))
            {
                if (status.ToUpper() == "ALL")
                    return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => (a.OrderStatusCd == "SCHEDULED" || a.OrderStatusCd == "ADD-ON") &&
                    a.ScheduleDt.ToString().Trim() == scheduleDt);
                else
                    return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.OrderStatusCd == status.ToUpper() && a.ScheduleDt.ToString().Trim() == scheduleDt);
            }
            else if (loadNo > 0 && (status == null || status == string.Empty) && (scheduleDt == null || scheduleDt == string.Empty))
            {
                return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.LoadNo == loadNo);
            }
            else if (loadNo == 0 && (status != null && status != string.Empty) && (scheduleDt == null || scheduleDt == string.Empty))
            {
                if (status.ToUpper() == "ALL")
                    return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => (a.OrderStatusCd == "SCHEDULED" || a.OrderStatusCd == "ADD-ON"));
                else
                    return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.OrderStatusCd == status.ToUpper());
            }
            else if (loadNo == 0 && (status == null || status == string.Empty) && (scheduleDt != null && scheduleDt != string.Empty))
            {
                return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.ScheduleDt.ToString().Trim() == scheduleDt);
            }
            return null;
        }
        public async Task<IEnumerable<TlUsers>> GetUserDetailsByCSR(string csrName)
        {
            return await _unitOfWork.Repository<TlUsers>().FindAllAsync(x => x.CSR_Inits == csrName);
        }
        public async Task<bool> SaveBreakOrderRearrangedSeqDetails(List<TlBreakOrderSequence> breakOrderSequence)
        {
            await _unitOfWork.Repository<TlBreakOrderSequence>().AddRangeAsync(breakOrderSequence);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<IEnumerable<TlBreakOrderSequence>> GetBreakOrderDetails(string orderNo)
        {
            return await _unitOfWork.Repository<TlBreakOrderSequence>().FindAllAsync(x => x.OrderNo == orderNo);
        }

        public async Task<bool> DeleteBreakOrderSequence(List<TlBreakOrderSequence> breakOrderSequence)
        {
            await _unitOfWork.Repository<TlBreakOrderSequence>().DeleteRangeAsync(breakOrderSequence);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<bool> UpdateBreakOrderSeq(List<TlBreakOrderSequence> breakOrderSequence)
        {
            await _unitOfWork.Repository<TlBreakOrderSequence>().UpdateRangeAsync(breakOrderSequence);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<IEnumerable<TlCustOrderPallet>> GetPartPalletsByOrderNo(string orderNo)
        {
            return await _unitOfWork.Repository<TlCustOrderPallet>().FindAllAsync(x => x.OrderNo == orderNo);
        }
        public async Task<bool> DeletePartPalletsByOrderNo(IEnumerable<TlCustOrderPallet> palletLst)
        {
            await _unitOfWork.Repository<TlCustOrderPallet>().DeleteRangeAsync(palletLst);
            return true;
        }
        public async Task<IEnumerable<TlCustOrderPallet>> GetPartPalletsByOrderNo(string orderNo, string partNo)
        {
            return await _unitOfWork.Repository<TlCustOrderPallet>().FindAllAsync(x => x.OrderNo == orderNo && x.PartNo == partNo);
        }

        public async Task<IEnumerable<TlBreakOrderSequence>> GetBreakOrderSequence(string orderNo)
        {
            return await _unitOfWork.Repository<TlBreakOrderSequence>().FindAllAsync(x => x.OrderNo == orderNo);
        }
        public async Task<IEnumerable<TlCustOrder>> GetScheduleLTLOrders(string LTL, string oceanFreight, string customerPickup, string airFreight, string orderStatus)
        {
            return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(x => (x.RoutingDesc == LTL || x.RoutingDesc == oceanFreight || x.RoutingDesc == customerPickup || x.RoutingDesc == airFreight) && x.OrderStatusCd == orderStatus);
        }
        public async Task<bool> SaveLoadOrderDetails(List<TlLoadOrder> model)
        {
            await _unitOfWork.Repository<TlLoadOrder>().AddRangeAsync(model);
            _unitOfWork.Complete();
            return true;

        }

        public async Task<IEnumerable<TlPackersProjection>> GetAvailablePackersByDate(string shipDate, int locNo)
        {
            return await _unitOfWork.Repository<TlPackersProjection>().FindAllAsync(x => x.ProjectionDate == Convert.ToDateTime(shipDate) && x.LocNo == locNo);
        }

        public async Task<IEnumerable<TlCustOrder>> GetEstimatedSum(string orderDt, int locNo)
        {
            return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(x => x.ShipDt == Convert.ToDateTime(orderDt) && x.LocNo == locNo);
        }
        public async Task<bool> SaveOrderNotesRBC(IEnumerable<TlCustOrderCmnt> model)
        {
            await _unitOfWork.Repository<TlCustOrderCmnt>().AddRangeAsync(model);
            return true;
        }
        public async Task<IEnumerable<TlCustOrder>> GetLoadOrderByLoadNo(int loadNo)
        {
            return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(x => x.LoadNo == loadNo);
        }
        public async Task<bool> SaveOrderLineInCancel(TlCustOrderPartCancel orderLine)
        {
            await _unitOfWork.Repository<TlCustOrderPartCancel>().AddAsync(orderLine);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<bool> SaveMultipleOrderLineInCancel(IEnumerable<TlCustOrderPartCancel> orderLine)
        {
            await _unitOfWork.Repository<TlCustOrderPartCancel>().AddRangeAsync(orderLine);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<bool> SaveCustOrderCmntInCancel(TlCustOrderCmntCancel custOrderCmnt)
        {
            await _unitOfWork.Repository<TlCustOrderCmntCancel>().AddAsync(custOrderCmnt);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<long> GetPriceNextSequenceValue(OracleParameter outPut)
        {
            return await _unitOfWork.GetSequenceNextValue($"BEGIN :result := ARGMAINT.TL_PRICE_SEQ_NO.NEXTVAL; END;", outPut);
        }

        public async Task<string> GetOrderNextSequenceValue(OracleParameter outPut)
        {
            return await _unitOfWork.GetSequenceNextStringValue($"BEGIN :result := TRUCKLOAD.TL_ORDER_SEQ_NO.NEXTVAL; END;", outPut);
        }
        public async Task<long> GetInvoiceNextSequenceValue(OracleParameter outPut)
        {
            return await _unitOfWork.GetSequenceNextValue($"BEGIN :result := TRUCKLOAD.TL_INVOICE_SEQ_NO.NEXTVAL; END;", outPut);
        }
        public async Task<bool> SendOrdersforPricing(OracleParameter[] input)
        {
            return await _unitOfWork.ExecuteStoredProcedure("begin TRUCKLOAD.P_tl_get_apsprice(:in_order_no); end;", input);
        }
        public async Task<int> GetMaxLineNoInCustOrderCmntInCancel(string orderNo, int lineNo)
        {
            return await _unitOfWork.Repository<TlCustOrderCmntCancel>().GetMaxValue(x => x.OrderNo == orderNo && x.LineNo == lineNo, x => x.ExtraLineNo);
        }
        public async Task<IEnumerable<CustStockoutView>> ValidateCustforStockout(long shiptoNo)
        {
            return await _unitOfWork.Repository<CustStockoutView>().FindAllAsync(x => x.ShiptoNo == shiptoNo);
        }

        public async Task<IEnumerable<TlSpaPrice>> GetSPAPrice(int priceNo, int partUidNo)
        {
            return await _unitOfWork.Repository<TlSpaPrice>().FindAllAsync(x => x.Price_No == priceNo && x.PartUidNo == partUidNo);
        }
        public async Task<IEnumerable<TlCustOrderHist>> GetClosedOrdersByShipToNos(List<long> shipToNos)
        {
            return await _unitOfWork.Repository<TlCustOrderHist>().FindAllAsync(x => shipToNos.Contains(x.ShipToNo.GetValueOrDefault()));
        }
        public async Task<bool> DeleteOpenOrder(OracleParameter[] input)
        {
            return await _unitOfWork.ExecuteStoredProcedure("begin TRUCKLOAD.p_tl_delete_open_order(:in_order_no,:in_user_id); end;", input);
        }
        public async Task<bool> DeleteOrderPart(OracleParameter[] input)
        {
            return await _unitOfWork.ExecuteStoredProcedure("begin TRUCKLOAD.P_TL_DELETE_ORDER_PARTS(:in_order_no); end;", input);
        }
        public async Task<IEnumerable<VwTlCustomerAbvName>> GetCustomerAbvName()
        {
            return await _unitOfWork.Repository<VwTlCustomerAbvName>().GetAllAsync();
        }
        public async Task<IEnumerable<VwCreditMemoParts>> GetCreditMemoParts(string CreditMemoCd, string partNo)
        {
            return await _unitOfWork.Repository<VwCreditMemoParts>().FindAllAsync(x => x.MemoCd == CreditMemoCd && x.ArgPartNo.ToUpper().StartsWith(partNo.ToUpper()));
        }
        public async Task<IEnumerable<TlCustOrder>> GetOrdersByLoadNo(int loadNo)
        {
            return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(x => x.LoadNo == loadNo);
        }
        public async Task<IEnumerable<TlCustOrder>> GetOrderByOrigOrderNo(int orderNo)
        {
            return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(x => x.OrigOrderNo == orderNo);
        }

        public async Task<IEnumerable<TlCustOrder>> GetOpenOrderByOrderNo(List<string> lstOrderNos)
        {
            return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => lstOrderNos.Contains(a.OrderNo));

        }
        public async Task<IEnumerable<TlCustOrder>> GetOrdersByLoadNoLst(List<int> lstLoadNo)
        {
            return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(x => lstLoadNo.Contains((int)x.LoadNo));
        }
        public async Task<IEnumerable<VwCreditMemoParts>> GetCreditMemoPartbyPartNo(string partNo)
        {
            return await _unitOfWork.Repository<VwCreditMemoParts>().FindAllAsync(x => x.ArgPartNo.Replace(" ", "") == partNo.Replace(" ", ""));
        }
        public async Task<IEnumerable<TlInterchg>> GetInterchgbyPartNo(string partNo)
        {
            return await _unitOfWork.Repository<TlInterchg>().FindAllAsync(x => x.ArgPartNo.Replace(" ", "") == partNo.Replace(" ", ""));
        }
        public async Task<bool> SaveIlInvt(TLInvt tlInvt)
        {
            await _unitOfWork.Repository<TLInvt>().AddAsync(tlInvt);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<bool> SaveTlBuildLoadTemp(List<TlBuildLoadTemp> model)
        {
            await _unitOfWork.Repository<TlBuildLoadTemp>().AddRangeAsync(model);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<bool> BuildLoadUpdate(OracleParameter[] input)
        {
            return await _unitOfWork.ExecuteStoredProcedure("begin TRUCKLOAD.p_tl_update_buildload(:in_user_id, :in_loc_no); end;", input);
        }
        public async Task<IEnumerable<VwUsCanPartsXref>> GetUsCanPartsXref(int partUidNo)
        {
            return await _unitOfWork.Repository<VwUsCanPartsXref>().FindAllAsync(x => x.UsPartUidNo == partUidNo || x.CanPartUidNo == partUidNo);
        }
        //Get order list by Keyword
        public async Task<IEnumerable<TlCustOrder>> GetOpenordersByPo(string custPONO, string OrderStatusCd)
        {
            if (OrderStatusCd == "ALLSTATUS")
            {
                return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.CustPoNo.StartsWith(custPONO.ToUpper()));
            }
            else
                return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.CustPoNo.StartsWith(custPONO.ToUpper()) && a.OrderStatusCd == OrderStatusCd);
        }
        public async Task<bool> GetOrderDeatilsinCSV(OracleParameter[] input)
        {
            return await _unitOfWork.ExecuteStoredProcedure("begin TRUCKLOAD.P_TL_SEND_BRK_ORDER_RPT(:in_order_no,:in_user_id); end;", input);
        }
        public async Task<IEnumerable<VwLoadOrderCust>> GetOrderByLoadView(int loadNo)
        {
            return await _unitOfWork.Repository<VwLoadOrderCust>().FindAllAsync(x => x.LoadNo == loadNo);
        }
        public async Task<bool> UpdateBillingOnly(OracleParameter[] input)
        {
            return await _unitOfWork.ExecuteStoredProcedure("begin TRUCKLOAD.p_tl_billing_only_order(:in_order_no,:in_ship_dt,:in_user_id); end;", input);
        }
        public async Task<(string, string)> RestoreOrder(string orderNo, string userId, string invtUpdateInd, string connectionString, int locNo)
        {
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                await conn.OpenAsync().ConfigureAwait(false);

                using (OracleCommand cmd = new OracleCommand("Truckload.p_tl_restore_order", conn))
                {
                    var k = new
                    {
                        in_order_no = orderNo,
                        in_user_id = userId,
                        in_invt_update_ind = invtUpdateInd,
                        in_loc_no = locNo,
                        out_status_cd = ">>",
                        out_status_text = ">>"
                    };
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddObject(k);
                    cmd.ExecuteNonQuery();
                    var StatusCd = cmd.Parameters["out_status_cd"].Value.ToString() + string.Empty;
                    var StatusText = cmd.Parameters["out_status_text"].Value.ToString() + string.Empty;
                    return (StatusCd, StatusText);
                }
            }
        }
        public async Task<IEnumerable<VwOemParts>> GetOemParts(string partNo)
        {
            return await _unitOfWork.Repository<VwOemParts>().FindAllAsync(x => x.OemPartNumber.ToUpper().Replace(" ", "").StartsWith(partNo.ToUpper().Replace(" ", "")));
        }
        public async Task<IEnumerable<TlCustOrderPart>> GetOrdersbyPartUid(int partUidNo)
        {
            return await _unitOfWork.Repository<TlCustOrderPart>().FindAllAsync(a => a.PartUidNo == partUidNo);
        }
        public async Task<IEnumerable<TlCustOrderPartHist>> GetClosedOrdersbyPartUid(int partUidNo)
        {
            return await _unitOfWork.Repository<TlCustOrderPartHist>().FindAllAsync(a => a.PartUidNo == partUidNo && a.OrderQty > 0);
        }
        public async Task<IEnumerable<TlHeavytruckPartXref>> GetOemPartsbyPartUid(List<int> partUidNo)
        {
            return await _unitOfWork.Repository<TlHeavytruckPartXref>().FindAllAsync(x => partUidNo.Contains(x.PartUidNo));
        }
        public async Task<IEnumerable<TlHeavytruckPartXref>> GetHeavyTruckParts(string partNo)
        {
            return await _unitOfWork.Repository<TlHeavytruckPartXref>().FindAllAsync(x => x.OemPartNo.Replace(" ", "").StartsWith(partNo.Replace(" ", "").ToUpper()));
        }
        public async Task<IEnumerable<TlCustOrder>> GetOrdersbyLocNo(int locNo)
        {
            return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.LocNo == locNo);
        }
        public async Task<IEnumerable<TlCustOrderHist>> GetClosedOrdersbyLocNo(int locNo)
        {
            return await _unitOfWork.Repository<TlCustOrderHist>().FindAllAsync(a => a.LocNo == locNo);
        }
        public async Task<List<TlCustOrder>> GetOptimzeOrder(int locNo, string connString, string orderNo, long shipToNo, string custKeyword)
        {

            List<TlCustOrder> orderDtls = new List<TlCustOrder>();            
            using (OracleConnection conn = new OracleConnection(connString))
            {
                await conn.OpenAsync().ConfigureAwait(false);
                using (OracleCommand cmd = new OracleCommand("TRUCKLOAD.P_TL_GET_OPTIMIZE_ORDER", conn))
                {
                    var k = new
                    {
                        in_loc_no = locNo,
                        in_order_no = orderNo,
                        in_cust_no = shipToNo,
                        in_cust_keyword = custKeyword,
                        out_order_dtls = "[]"
                    };
                    var ds = cmd.ExecuteDataSet(k);
                    Func<string, int> I = d => d.Length > 0 ? int.Parse(d) : 0;
                    Func<string, decimal> F = d => d.Length > 0 ? decimal.Parse(d) : 0;
                    orderDtls = ds.Tables.Count == 0 ? new List<TlCustOrder>() : ds.Tables[0].AsEnumerable().Select(x => new TlCustOrder()
                    {
                        OrderNo = x["order_no"]?.ToString(),
                        ScheduleDt = x["schedule_dt"]?.ToString()==""? null : Convert.ToDateTime(x["schedule_dt"]?.ToString()),
                        RequestedDt = x["requested_dt"]?.ToString()==""? null :  Convert.ToDateTime(x["requested_dt"]?.ToString()),
                        DeliveryDt = x["delivery_dt"]?.ToString()==""? null : Convert.ToDateTime(x["delivery_dt"]?.ToString()),
                        OrderWgt = I(x["order_wgt"]?.ToString()),
                        OrderPalletQty = I(x["order_pallet"]?.ToString()),
                        AimbocsProcessing = x["aimbocs_processing"]?.ToString(),
                        EstimatedPackers = F(x["estimated_packers"]?.ToString()),
                        OrderStatusCd = x["order_status_cd"]?.ToString(),
                        ShipToCityNm = x["ship_to_city_nm"]?.ToString(),
                        ShipToCustNm = x["cust_abv_name"]?.ToString(),
                        OrderDt = Convert.ToDateTime(x["order_dt"]?.ToString()),
                        OrderInformation = x["order_information"]?.ToString(),
                        EosSourceFileName = x["tops_code"]?.ToString()
                    }).ToList();
                }
            }
            return orderDtls;

        }

        public async Task<(string, string)> CombineOrder(string masterOrder, string userId, string lstOrderNo, string connectionString, int locNo)
        {
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                await conn.OpenAsync().ConfigureAwait(false);

                using (OracleCommand cmd = new OracleCommand("Truckload.p_tl_save_combine_order", conn))
                {
                    var k = new
                    {
                        in_master_order_no = masterOrder,
                        in_order_nos = lstOrderNo,
                        in_user_id = userId,
                        in_loc_no = locNo,
                        out_status_cd = ">>",
                        out_status_txt = ">>"
                    };
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddObject(k);
                    cmd.ExecuteNonQuery();
                    var StatusCd = cmd.Parameters["out_status_cd"].Value.ToString() + string.Empty;
                    var StatusText = cmd.Parameters["out_status_txt"].Value.ToString() + string.Empty;
                    return (StatusCd, StatusText);
                }
            }
        }

    }
}
