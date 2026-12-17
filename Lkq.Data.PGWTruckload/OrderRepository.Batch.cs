using Lkq.Models.PGWTruckload;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Lkq.Data.PGWTruckload
{
    // Batched lookups used by the order list screens (build load, build load preview, transmit orders).
    // Each method runs one query per chunk of keys instead of one query per order.
    // Keys are chunked because Oracle allows at most 1000 items in an IN list.
    public partial class OrderRepository
    {
        private const int InListChunkSize = 500;

        private static IEnumerable<List<T>> Chunk<T>(IEnumerable<T> keys)
        {
            return keys.Distinct().Chunk(InListChunkSize).Select(c => c.ToList());
        }

        // Orders that have at least one part line with OrderQty > 0.
        public async Task<HashSet<string>> GetOrderNosWithOrderedParts(IEnumerable<string> orderNos)
        {
            var result = new HashSet<string>();
            foreach (var chunk in Chunk(orderNos.Where(o => o != null)))
            {
                var found = await _unitOfWork.Repository<TlCustOrderPart>()
                    .FindAllAsync(p => chunk.Contains(p.OrderNo) && p.OrderQty > 0, p => p.OrderNo);
                result.UnionWith(found);
            }
            return result;
        }

        // Load numbers that exist in TL_LOAD.
        public async Task<HashSet<int>> GetExistingLoadNos(IEnumerable<int> loadNos)
        {
            var result = new HashSet<int>();
            foreach (var chunk in Chunk(loadNos))
            {
                var found = await _unitOfWork.Repository<TlLoad>()
                    .FindAllAsync(l => chunk.Contains(l.LoadNo), l => l.LoadNo);
                result.UnionWith(found);
            }
            return result;
        }

        // Orders that have a row in TL_LOAD_ORDER.
        public async Task<HashSet<string>> GetOrderNosInLoadOrder(IEnumerable<string> orderNos)
        {
            var result = new HashSet<string>();
            foreach (var chunk in Chunk(orderNos.Where(o => o != null)))
            {
                var found = await _unitOfWork.Repository<TlLoadOrder>()
                    .FindAllAsync(l => chunk.Contains(l.OrderNo), l => l.OrderNo);
                result.UnionWith(found);
            }
            return result;
        }

        // Ship-to rows keyed by ShipToNo (the table's primary key).
        public async Task<Dictionary<long, TlCustomerShipto>> GetShipTosByShipToNos(IEnumerable<long> shipToNos)
        {
            var result = new Dictionary<long, TlCustomerShipto>();
            foreach (var chunk in Chunk(shipToNos))
            {
                var found = await _unitOfWork.Repository<TlCustomerShipto>()
                    .FindAllAsync(s => chunk.Contains(s.ShipToNo));
                foreach (var s in found)
                    result.TryAdd(s.ShipToNo, s);
            }
            return result;
        }

        // Customer abbreviated name per order, from VW_TL_CUSTOMER_ABV_NAME, for the given orders only
        // (instead of loading the whole view).
        public async Task<Dictionary<string, string>> GetCustomerAbvNamesByOrderNos(IEnumerable<string> orderNos)
        {
            var result = new Dictionary<string, string>();
            foreach (var chunk in Chunk(orderNos.Where(o => o != null)))
            {
                var found = await _unitOfWork.Repository<VwTlCustomerAbvName>()
                    .FindAllAsync(v => chunk.Contains(v.OrderNo), v => new { v.OrderNo, v.CustAbvName });
                foreach (var v in found)
                    result.TryAdd(v.OrderNo, v.CustAbvName);
            }
            return result;
        }
    }
}
