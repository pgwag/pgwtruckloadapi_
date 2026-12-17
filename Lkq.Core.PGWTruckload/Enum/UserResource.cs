namespace Lkq.Core.PGWTruckload.Enum
{
    public enum ResourceName
    {
        Orders,
        Customers,
        Packers,
        OpenOrders,
        ClosedOrders,
        TransmitOrders,
        Reinvoice,
        BuildLoad,
        OptimizeOrders,
        ProductivitySettings,
        PartNumberInventory,
        Inventory,
        PartsInventoryLedger,
        BreakOrder,
        CSR,
        CombineOrders,
        RestoreOrders,
        ValidParmas
    }

    public enum ResourceType
    {
        Create,
        View,
        Delete,
        Edit
    }

    public enum ResourceAtrribute
    {
        New,
        Released,
        Optimized,
        Transmitted,
        Scheduled,
        Shipped,
        AddOn,
        Closed,
        Null,
        OrderStatusCd
    }

    public class Resources
    {
        public ResourceName resourceName { get; set; }
        public ResourceType resourceType { get; set; }
        public ResourceAtrribute atrribute { get; set; }
    }
}
