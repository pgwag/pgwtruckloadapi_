namespace Lkq.Models.PGWTruckload
{
    public class TlPartInventory
    {
        public int PartId { get; set; }
        public string PartNumber { get; set; }
        public int? PartsInventory { get; set; }
        public int? OnHand { get; set; }
        public int? OnOrder { get; set; }
        public int? Available { get; set; }

    }
}
