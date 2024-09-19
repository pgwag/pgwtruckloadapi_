using Lkq.Models.PGWTruckload;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Lkq.Data.PGWTruckload.Interfaces
{
    public interface IPartsInventoryRepository
    {
        Task<IEnumerable<ArgPartMaster>> GetPartIdByPartNumber(string PartNumberkeyword);

        Task<IEnumerable<TlPrice>> GetRestrictCatCodeDataTable(List<int> partUIDs);

        Task<IEnumerable<TLInvt>> GetOnHandDataTable(List<int> partUIDs);

        Task<IEnumerable<TlInvtAudit>> GetPurchaseOrderDataTable(List<int> partUIDs);

        Task<IEnumerable<TlCustOrderPart>> GetDemandFromOrderParts(List<int> partUIDs);        

        Task<IEnumerable<TlCustOrderPartHist>> GetClosedOrderDataTable(List<int> partUIDs);

        Task<IEnumerable<TlInvtAudit>> GetInventoryLedger(string locNo, int partID, DateTime StarDate, DateTime EndDate);
       Task<IEnumerable<VwPartInventory>> GetPartInventorySummary(string PartNumberkeyword, string locNo);
        Task<IEnumerable<VwOemPartInventory>> GetOemPartInventory(string PartNumberkeyword, string locNo);
    }
}