using System.Collections.Generic;

namespace Lkq.ViewModel.PGWTruckload
{
    public class BreakOrderEditViewModel
    {
        public string OrderNo { get; set; }
        public int? FullPalletPallets { get; set; }
        public int? LamiPallets { get; set; }
        public int? TempRepackKPallets { get; set; }
        public int? SundryPallet { get; set; }
        public int? CC_Pallets { get; set; }
        public int EN_Pallets { get; set; }
        public int AGBULK { get; set; }
        public int? TotalPallets { get; set; }
        public int TotalWgt { get; set; }
        public List<PartDetails> PartDetails { get; set; }
    }
    public class PartDetails
    {
        public string PartNo { get; set; }
        public int? Quantity { get; set; }
    }
}
