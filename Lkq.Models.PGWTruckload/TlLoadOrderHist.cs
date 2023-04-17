using System;

namespace Lkq.Models.PGWTruckload
{
    public partial class TlLoadOrderHist
    {
        public string OrderNo { get; set; }
        public int? FullPalletPieces { get; set; }
        public int? FullPalletPallets { get; set; }
        public short? LamiRepackPieces { get; set; }
        public short? LamiRepackPallets { get; set; }
        public short? TempRepackPieces { get; set; }
        public short? TempRepackPallets { get; set; }
        public short? SundryRepackPieces { get; set; }
        public short? SundryRepackPallets { get; set; }
        public short? CcPieces { get; set; }
        public short? CcPallets { get; set; }
        public short? EnvelopePieces { get; set; }
        public int EnvelopePallets { get; set; }
        public byte? YellowPallets { get; set; }
        public byte? TopStackCount { get; set; }
        public string ActiveInd { get; set; }
       // public string ModifiedBy { get; set; }
      //  public DateTime? ModifiedDt { get; set; }
       // public string InsertedBy { get; set; }
       // public DateTime? InstertedDt { get; set; }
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
