namespace Lkq.Models.PGWTruckload
{
    public class TlPartInventorySummary
    {
        public int PartIdNo { get; set; }
        public string PartNumber { get; set; }
        public string PartDescription { get; set; }
        public string RestrictedCode { get; set; }
        public int? OnHandQuantity { get; set; }
        public int? PurchaseOrderQuantity { get; set; }
        public int? Demand { get; set; }
        public int? Available { get; set; }
        public int? OpenOrders { get; set; }
        public int? ClosedOrders { get; set; }
        public int LocNo { get; set; }
    }
}