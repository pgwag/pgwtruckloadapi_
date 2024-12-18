using AutoMapper;
using Lkq.Core.PGWTruckload.Interfaces;
using Lkq.Data.PGWTruckload.Interfaces;
using Lkq.Utilities.PGWTruckload;
using Lkq.Utilities.PGWTruckload.Paging;
using Lkq.ViewModel.PGWTruckload;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Lkq.Core.PGWTruckload
{
    public class PartsInventoryEngine : IPartsInventoryEngine
    {
        private readonly IPartsInventoryRepository _partsinventoryRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<PartsInventoryEngine> _logger;

        /// <summary>
        /// CTOR
        /// </summary>
        /// <param name="mapper"></param>
        /// <param name="partsInventoryRepository"></param>
        /// <param name="logger"></param>
        public PartsInventoryEngine(IMapper mapper, IPartsInventoryRepository partsInventoryRepository, ILogger<PartsInventoryEngine> logger)
        {
            this._partsinventoryRepository = partsInventoryRepository;
            this._mapper = mapper;
            this._logger = logger;
        }

        /// <summary>
        /// Get Parts Inventory Summary for Viewing Data on the Grid , by Parts
        /// </summary>
        /// <param name="partNameKeyword"></param>
        /// <param name="filters"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageNumber"></param>
        /// <param name="sortOrder"></param>
        /// <param name="sortColumn"></param>
        /// <returns></returns>
        public async Task<PartsInventorySummary> GetInventorySummaryByParts(string locNo, string partType,string partNameKeyword, PartsInventoryViewDetails filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            PartsInventorySummary objpartsInventory = new();
            List<PartsInventoryViewDetails> lstPartsInventory = new List<PartsInventoryViewDetails> ();

            // List<PartsInventoryViewDetails> lstPartsInventory = new();
            if (partType?.ToUpper() == "ARG")
            {
                var result = await _partsinventoryRepository.GetPartInventorySummary(partNameKeyword, locNo);
                lstPartsInventory = _mapper.Map<List<PartsInventoryViewDetails>>(result);
            }
            else
            {
                var result = await _partsinventoryRepository.GetOemPartInventory(partNameKeyword, locNo);
                lstPartsInventory = _mapper.Map<List<PartsInventoryViewDetails>>(result);
            }

            lstPartsInventory = lstPartsInventory.Where(x => (x.Available == filters.Available) || filters.Available == null)
                                           .Where(x => (x.ClosedOrders == filters.ClosedOrders) || filters.ClosedOrders == null)
                                           .Where(x => (x.Demand == filters.Demand) || filters.Demand == null)
                                           .Where(x => (x.OnHandQuantity == filters.OnHandQuantity) || filters.OnHandQuantity == null)
                                           .Where(x => (x.OpenOrders == filters.OpenOrders) || filters.OpenOrders == null)
                                           .Where(x => (x.PurchaseOrderQuantity == filters.PurchaseOrderQuantity) || filters.PurchaseOrderQuantity == null)
                                           .Where(x => (x.PartNumber != null && filters.PartNumber != null && x.PartNumber.Replace(" ", "").ToUpper().Trim().Contains(filters.PartNumber.Replace(" ", "").ToUpper().Trim())) || filters.PartNumber == null)
                                           .Where(x => (x.PartDescription != null && filters.PartDescription != null && x.PartDescription.ToUpper().Contains(filters.PartDescription.ToUpper())) || filters.PartDescription == null)
                                           .Where(x => (x.RestrictedCode != null && filters.RestrictedCode != null && x.RestrictedCode.ToUpper().Contains(filters.RestrictedCode.ToUpper())) || filters.RestrictedCode == null)
                                           .Where(x => (x.OemPartNumber != null && filters.OemPartNumber != null && x.PartNumber.Replace(" ", "").ToUpper().Trim().Contains(filters.OemPartNumber.Replace(" ", "").ToUpper().Trim())) || filters.OemPartNumber == null)
                                           .ToList();

            var orderByProperty = typeof(PartsInventoryViewDetails).GetProperty(sortColumn);
            var pagedData = PagedList<PartsInventoryViewDetails>.ToPagedList(lstPartsInventory, pageNumber,
                pageSize, sortOrder, x => orderByProperty.GetValue(x));

            if (pagedData.Count > 0)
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
                objpartsInventory.partsinventoryList = pagedData;
                objpartsInventory.pagingMetaData = pagingMetadata;
                return objpartsInventory;
            }

            return null;
        }

        /// <summary>
        /// Get Parts Inventory Ledger Summary for Viewing Data on the Grid , by Parts
        /// </summary>
        /// <param name="partID"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageNumber"></param>
        /// <returns></returns>
        public async Task<PartsInventoryLedgerSummary> GetInventorySummaryLedger(string locNo, int partID, DateTime startDate, DateTime endDate, int pageSize, int pageNumber)
        {
            PartsInventoryLedgerSummary objpartsInventoryLedger = new();

            PartsInventoryLedgerViewDetails PartsInventoryLedger = null;

            List<PartsInventoryLedgerViewDetails> lstPartsInventoryLedger = new();

            string strtDt = startDate.ToUniversalTime().ToString("MM-dd-yy 01:01:01");
            string endDt = endDate.ToUniversalTime().ToString("MM-dd-yy 11:59:59");
            var partsInventoryLedger = await _partsinventoryRepository.GetInventoryLedger(locNo, partID, DateTime.Parse(strtDt), DateTime.Parse(endDt));

            if (partsInventoryLedger.Count() > 0)
            {
                partsInventoryLedger = partsInventoryLedger.OrderBy(x => x.InvtAuditId);

                int firstRecord = 0;

                foreach (var partInfo in partsInventoryLedger)
                {
                    PartsInventoryLedger = new PartsInventoryLedgerViewDetails();

                    if (firstRecord == 0) // Every first record should contain begining balance data
                    {
                        if (partInfo.TransactionCode == TransactionCode.TC03.ToString() || partInfo.TransactionCode == TransactionCode.TC05.ToString() || partInfo.TransactionCode == TransactionCode.TC06.ToString() || partInfo.TransactionCode == TransactionCode.TC07.ToString() || partInfo.TransactionCode == TransactionCode.TC13.ToString())
                        {
                            //To Capture BeginingBalance

                            PartsInventoryLedger.TransactionDate = partInfo.TransactionDt;
                            PartsInventoryLedger.InserttDate = partInfo.InsertDt?.ToString("MM-dd-yy hh:mm:ss:fffffff tt");
                            PartsInventoryLedger.Reference = GetTransReference.GetRef(partInfo);
                            PartsInventoryLedger.TransactionTime = partInfo.InsertDt.Value.ToShortTimeString();

                            PartsInventoryLedger.BeginingBalance = partInfo.PrevOnhandQty;
                            PartsInventoryLedger.Balance = partInfo.UpdatedOnhandQty;

                            // IN , Out, Adj Values

                            if (partInfo.TransactionCode == TransactionCode.TC13.ToString())
                            {
                                PartsInventoryLedger.In = GetTransReference.GetLedgerValue(partInfo);
                            }
                            else if (partInfo.TransactionCode == TransactionCode.TC07.ToString())
                            {
                                PartsInventoryLedger.Out = GetTransReference.GetLedgerValue(partInfo);
                            }
                            else if (partInfo.TransactionCode == TransactionCode.TC06.ToString() || partInfo.TransactionCode == TransactionCode.TC03.ToString() || partInfo.TransactionCode == TransactionCode.TC05.ToString())
                            {
                                PartsInventoryLedger.Adjustment = GetTransReference.GetLedgerValue(partInfo);
                            }

                            firstRecord++;
                        }
                    }
                    else
                    {
                        if (partInfo.TransactionCode == TransactionCode.TC13.ToString())
                        {
                            PartsInventoryLedger.TransactionDate = partInfo.TransactionDt;
                            PartsInventoryLedger.InserttDate = partInfo.InsertDt?.ToString("MM-dd-yy hh:mm:ss:ff tt");
                            PartsInventoryLedger.Reference = GetTransReference.GetRef(partInfo);
                            PartsInventoryLedger.TransactionTime = partInfo.InsertDt.Value.ToShortTimeString();

                            PartsInventoryLedger.In = partInfo.Quantity;
                            PartsInventoryLedger.Balance = partInfo.UpdatedOnhandQty;

                            //in +ve
                        }
                        else if (partInfo.TransactionCode == TransactionCode.TC07.ToString())
                        {
                            PartsInventoryLedger.TransactionDate = partInfo.TransactionDt;
                            PartsInventoryLedger.InserttDate = partInfo.InsertDt?.ToString("MM-dd-yy hh:mm:ss:ff tt");
                            PartsInventoryLedger.Reference = GetTransReference.GetRef(partInfo);
                            PartsInventoryLedger.TransactionTime = partInfo.InsertDt.Value.ToShortTimeString();

                            PartsInventoryLedger.Out = partInfo.Quantity != 0 ? -(partInfo.Quantity) : partInfo.Quantity;
                            PartsInventoryLedger.Balance = partInfo.UpdatedOnhandQty;

                            //out -ve
                        }
                        else if (partInfo.TransactionCode == TransactionCode.TC03.ToString() || partInfo.TransactionCode == TransactionCode.TC05.ToString())
                        {
                            PartsInventoryLedger.TransactionDate = partInfo.TransactionDt;
                            PartsInventoryLedger.InserttDate = partInfo.InsertDt?.ToString("MM-dd-yy hh:mm:ss:ff tt");
                            PartsInventoryLedger.Reference = GetTransReference.GetRef(partInfo);
                            PartsInventoryLedger.TransactionTime = partInfo.InsertDt.Value.ToShortTimeString();

                            PartsInventoryLedger.Adjustment = partInfo.Quantity != 0 ? -(partInfo.Quantity) : partInfo.Quantity;
                            PartsInventoryLedger.Balance = partInfo.UpdatedOnhandQty;

                            //Adj -ve
                        }
                        else if (partInfo.TransactionCode == TransactionCode.TC06.ToString())
                        {
                            PartsInventoryLedger.TransactionDate = partInfo.TransactionDt;
                            PartsInventoryLedger.InserttDate = partInfo.InsertDt?.ToString("MM-dd-yy hh:mm:ss:ff tt");
                            PartsInventoryLedger.Reference = GetTransReference.GetRef(partInfo);
                            PartsInventoryLedger.TransactionTime = partInfo.InsertDt.Value.ToShortTimeString();

                            PartsInventoryLedger.Adjustment = partInfo.Quantity;
                            PartsInventoryLedger.Balance = partInfo.UpdatedOnhandQty;

                            //Adj +ve
                        }
                    }

                    if (partInfo.UpdatedOnhandQty == 0)  // Check to initiate the begining balance for the next record
                    {
                        firstRecord = 0;
                    }

                    lstPartsInventoryLedger.Add(PartsInventoryLedger);
                }
            }

            //var orderByProperty = typeof(PartsInventoryLedgerViewDetails).GetProperty(sortColumn);
            var pagedData = PagedList<PartsInventoryLedgerViewDetails>.ToPagedList(lstPartsInventoryLedger, pageNumber,
                pageSize);

            if (pagedData.Count > 0)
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
                objpartsInventoryLedger.partsinventoryLedgerList = pagedData;
                objpartsInventoryLedger.pagingMetaData = pagingMetadata;
                return objpartsInventoryLedger;
            }

            return null;
        }
    }
}