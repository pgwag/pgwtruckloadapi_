using Lkq.Models.PGWTruckload;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Lkq.Core.PGWTruckload
{
    public partial class OrderEngine
    {
        // Everything the order list screens used to look up one order at a time,
        // loaded once for the whole list (about 5 queries in total, whatever the list size).
        private sealed class OrderListLookups
        {
            public HashSet<string> OrdersWithOrderedParts { get; init; } = new();
            public HashSet<int> ExistingLoadNos { get; init; } = new();
            public HashSet<string> OrdersInLoadOrder { get; init; } = new();
            public Dictionary<long, TlCustomerShipto> ShipTos { get; init; } = new();
            public Dictionary<string, string> CustAbvNames { get; init; } = new();

            // Same rule as before: the order has a part with qty > 0, its load exists in TL_LOAD,
            // and it has a TL_LOAD_ORDER row.
            public bool IsLoadable(TlCustOrder order) =>
                OrdersWithOrderedParts.Contains(order.OrderNo)
                && order.LoadNo.HasValue && ExistingLoadNos.Contains(order.LoadNo.Value)
                && OrdersInLoadOrder.Contains(order.OrderNo);

            public bool HasOrderedParts(TlCustOrder order) => OrdersWithOrderedParts.Contains(order.OrderNo);

            public TlCustomerShipto ShipTo(TlCustOrder order) =>
                order.ShipToNo.HasValue && ShipTos.TryGetValue(order.ShipToNo.Value, out var s) ? s : null;

            public string CustAbvName(TlCustOrder order) =>
                order.OrderNo != null && CustAbvNames.TryGetValue(order.OrderNo, out var n) ? n : null;
        }

        private async Task<OrderListLookups> LoadOrderListLookupsAsync(
            IReadOnlyCollection<TlCustOrder> orders, bool includeShipTos, bool includeCustAbvNames)
        {
            if (orders.Count == 0)
                return new OrderListLookups();

            var orderNos = orders.Select(o => o.OrderNo).ToList();
            var loadNos = orders.Where(o => o.LoadNo.HasValue).Select(o => o.LoadNo.Value).ToList();
            var shipToNos = orders.Where(o => o.ShipToNo.HasValue).Select(o => o.ShipToNo.Value).ToList();

            // Sequential on purpose: one DbContext per request does not allow parallel queries.
            return new OrderListLookups
            {
                OrdersWithOrderedParts = await _orderRepository.GetOrderNosWithOrderedParts(orderNos),
                ExistingLoadNos = await _orderRepository.GetExistingLoadNos(loadNos),
                OrdersInLoadOrder = await _orderRepository.GetOrderNosInLoadOrder(orderNos),
                ShipTos = includeShipTos ? await _orderRepository.GetShipTosByShipToNos(shipToNos) : new(),
                CustAbvNames = includeCustAbvNames ? await _orderRepository.GetCustomerAbvNamesByOrderNos(orderNos) : new(),
            };
        }
    }
}
