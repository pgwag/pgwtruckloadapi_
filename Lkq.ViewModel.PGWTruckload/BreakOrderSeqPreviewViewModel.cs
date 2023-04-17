using System.Collections.Generic;

namespace Lkq.ViewModel.PGWTruckload
{
    public class PalletList
    {
        public int weight { get; set; }
        private string _containerName;
        public string ContainerName { get { return _containerName?.ToUpper(); } set { _containerName = value?.ToUpper(); } }
        private string _partNo;
        public string PartNo { get { return _partNo?.ToUpper(); } set { _partNo = value?.ToUpper(); } }
        private string _seqDesc;
        public string SeqDesc { get { return _seqDesc?.ToUpper(); } set { _seqDesc = value?.ToUpper(); } }
        public int? OrderQty { get; set; }
    }
    public class BreakOrderSeqPreviewViewModel
    {
        public string OrderNo { get; set; }
        private string _orderStatus;
        public string OrderStatus { get { return _orderStatus?.ToUpper(); } set { _orderStatus = value?.ToUpper(); } }
        public int FullPalletPallets { get; set; }
        public int LamiPallets { get; set; }
        public int TempRepackKPallets { get; set; }
        public int SundryPallet { get; set; }
        public int CC_Pallets { get; set; }
        public int EN_Pallets { get; set; }
        public int AGBULK { get; set; }
        public int TotalFullPalletPallets { get; set; }
        public int TotalLamiPallets { get; set; }
        public int TotalTempRepackKPallets { get; set; }
        public int TotalSundryPallet { get; set; }
        public int TotalCC_Pallets { get; set; }
        public int TotalEN_Pallets { get; set; }
        public int TotalAGBULK { get; set; }
        public int? TotalPallets { get; set; }
        public int TotalWgt { get; set; }
        public int MaxPallet { get; set; }
        public int MaxWgt { get; set; }
        public List<string> Containers = new List<string>(); 
        public List<string> PartNo { get; set; }       
    }
}
