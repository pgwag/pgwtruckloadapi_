using System;

namespace Lkq.Models.PGWTruckload
{
    public partial class OrderHeaderHistory
    {
        public string OrderId { get; set; }
        public string ShipToId { get; set; }
        public string BolId { get; set; }
        public string ArgTlId { get; set; }
        public string CustomerOrderId { get; set; }
        public DateTime? OrderDate { get; set; }
        public string OrderTypeCode { get; set; }
        public string LoadPosition { get; set; }
        public DateTime? SchedShipDate { get; set; }
        public string ArgBolId { get; set; }
        public byte? BocsLamiPallets { get; set; }
        public byte? BocsTempPallets { get; set; }
        public byte? TopStackCount { get; set; }
        public byte? FullPalletCount { get; set; }
        public byte? SundryPallets { get; set; }
        public int? OrderWeight { get; set; }
        public short? LamiRepack { get; set; }
        public short? TempRepack { get; set; }
        public short? FpPieces { get; set; }
        public short? PackingMaterialPallets { get; set; }
        public string LamiPackDown { get; set; }
        public string TempPackDown { get; set; }
        public string ParentOrderId { get; set; }
        public string PalletOverfill { get; set; }
        public string WeightOverfill { get; set; }
        public short? EnvelopeCount { get; set; }
        public short? CcPieces { get; set; }
        public short? EnPieces { get; set; }
        public short? SundRepack { get; set; }
        public byte? YellowBoxCount { get; set; }
        public string ProgramDestCode { get; set; }
        public string ProgramFinalDestCode { get; set; }
        public string ProgramId { get; set; }
        public string ProgramOrderId { get; set; }
    }
}
