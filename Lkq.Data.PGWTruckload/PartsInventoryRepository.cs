using Lkq.Data.PGWTruckload.Interfaces;
using Lkq.Models.PGWTruckload;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Lkq.Data.PGWTruckload
{
    public class PartsInventoryRepository : IPartsInventoryRepository
    {
        private readonly IUnitOfWork _unitOfWork;

        public PartsInventoryRepository(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<TlCustOrderPartHist>> GetClosedOrderDataTable(List<int> partUIDs)
        {
            return await _unitOfWork.Repository<TlCustOrderPartHist>().FindAllAsync(x => partUIDs.Contains(x.PartUidNo.GetValueOrDefault()));
        }

        public async Task<IEnumerable<TlCustOrderPart>> GetDemandFromOrderParts(List<int> partUIDs)
        {
            
            return await _unitOfWork.Repository<TlCustOrderPart>().FindAllAsync( x=>  partUIDs.Contains(x.PartUidNo.GetValueOrDefault()) );
        }

        public async Task<IEnumerable<TlInvtAudit>> GetInventoryLedger(string locNo,int partID, DateTime startDate, DateTime endDate)
        {
            return await _unitOfWork.Repository<TlInvtAudit>().FindAllAsync(x => x.PartUid == partID && Convert.ToString(x.LocNo) == locNo && x.InsertDt >= startDate.AddHours(24) && x.InsertDt <= endDate.AddHours(24));
        }

        public async Task<IEnumerable<TLInvt>> GetOnHandDataTable(List<int> partUIDs)
        {
            return await _unitOfWork.Repository<TLInvt>().FindAllAsync(x => partUIDs.Contains(x.PartUidNo));
        }      

        public async Task<IEnumerable<ArgPartMaster>> GetPartIdByPartNumber(string PartNumberkeyword)
        {
            return await _unitOfWork.Repository<ArgPartMaster>().FindAllAsync(x => x.ArgPartNo.Replace(" ", "").ToUpper().Trim().Contains(PartNumberkeyword.Replace(" ", "").ToUpper().Trim()));
        }

        public async Task<IEnumerable<TlInvtAudit>> GetPurchaseOrderDataTable(List<int> partUIDs)
        {
            return await _unitOfWork.Repository<TlInvtAudit>().FindAllAsync(x => partUIDs.Contains(x.PartUid.GetValueOrDefault()));
        }

        public async Task<IEnumerable<TlPrice>> GetRestrictCatCodeDataTable(List<int> partUIDs)
        {
            return await _unitOfWork.Repository<TlPrice>().FindAllAsync(x => partUIDs.Contains(x.PartUidNo));
        }
        public async Task<IEnumerable<VwPartInventory>> GetPartInventorySummary(string PartNumberkeyword, string locNo)
        {
            return await _unitOfWork.Repository<VwPartInventory>().FindAllAsync(x => x.PartNumber.Replace(" ", "").ToUpper().Trim().Contains(PartNumberkeyword.Replace(" ", "").ToUpper().Trim()) && x.LocNo == locNo);
        }
        public async Task<IEnumerable<VwOemPartInventory>> GetOemPartInventory(string PartNumberkeyword, string locNo)
        {
            return await _unitOfWork.Repository<VwOemPartInventory>().FindAllAsync(x => x.OemPartNumber.Replace(" ", "").ToUpper().Trim().Contains(PartNumberkeyword.Replace(" ", "").ToUpper().Trim()) && x.LocNo==locNo);
        }

    }
}