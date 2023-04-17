namespace Lkq.ViewModel.PGWTruckload
{
    public class AIMBOCSViewModel
    {

        public string OrderNo { get; set; }
        public long? InvoiceNo { get; set; }
        public int? OrderPalletQty { get; set; }
        public long CustNo { get; set; }
        public int? OrderWeight { get; set; }

        public int? FullPalletCnt { get; set; }
        public int? FullPalletPieces { get; set; }
        public int? FullPalletPallets { get; set; }

        public short? LAMIREPACK { get; set; }

        public short? LAMIPallets { get; set; }

        public short? TEMPREPACK { get; set; }
        //Added new
        public short? TEMPREPACKPALLETS { get; set; }

        public short? SundryRepack { get; set; }

        public short? SundryPallet { get; set; }

        public short? CC_Pieces { get; set; }

        public short? CC_Pallets { get; set; }

        public short? EN_Pieces { get; set; }

        public int? EN_Pallets { get; set; }

        public byte? Yellow_Box_Count { get; set; }

        public byte? Top_Stack_Count { get; set; }
        //Added new
        public int LoadNo { get; set; }
        public int? LoadMaxWgt { get; set; }
        public int? LoadMaxPallets { get; set; }
        public int? LoadWt { get; set; }
        public int? LoadPallets { get; set; }
        public decimal? LoadFullPalletPallets { get; set; }
        public decimal? LoadLamiRepackPieces { get; set; }
        public decimal? LoadLamiRepackPallets { get; set; }
        public decimal? LoadTempRepackPallets { get; set; }
        public decimal? LoadTempRepackPieces { get; set; }
        public decimal? LoadSundryRepackPieces { get; set; }
        public decimal? LoadSundryRepackPallets { get; set; }
        public decimal? LoadCcartonPieces { get; set; }
        public decimal? LoadCcartonPallets { get; set; }
        public decimal? LoadEnvelopPieces { get; set; }
        public decimal? LoadEnvelopPallets { get; set; }
        public decimal? LoadYellowPallets { get; set; }
        public decimal? LoadTopStockCnt { get; set; }
        public decimal? LoadFullPalletPieces { get; set; }
        private string _argBolId;
        public string ARGBolId { get { return _argBolId?.ToUpper(); } set { _argBolId = value?.ToUpper(); } }
        private string _aimbocsProcessing;
        public string AimbocsProcessing { get { return _aimbocsProcessing?.ToUpper(); } set { _aimbocsProcessing = value?.ToUpper(); } }
        private string _message;
        public string Message { get { return _message?.ToUpper(); } set { _message = value?.ToUpper(); } }
        public int? TotalPallets { get; set; }
        public int? TotalWgt { get; set; }

    }
}
