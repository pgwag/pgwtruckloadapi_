using System;


namespace Lkq.Models.PGWTruckload
{
    public partial class TlLoad
    {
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
        public decimal? LoadYellowPallets { get; set; }
        public decimal? LoadTopStockCnt { get; set; }
        public decimal? LoadFullPalletPieces { get; set; }
        public string ActiveInd { get; set; }
        public decimal? LoadEnvelopPallets { get; set; }        
        public int? RouteNumber { get; set; }
        //public int? LoadSeq { get; set; }
        public DateTime? ArrivalTime { get; set; }
        public string Carrier { get; set; }
        public string BookingNo { get; set; }
        /// <summary>
        /// Record Insert user id
        /// </summary>
        public string UserId { get; set; }
        /// <summary>
        /// Record update user Id
        /// </summary>
        public string UpdateUserId { get; set; }
        /// <summary>
        /// Record insert date
        /// </summary>
        public DateTime? InsertDate { get; set; }
        /// <summary>
        /// Record updated date
        /// </summary>
        public DateTime? UpdateDate { get; set; }

    }
}
