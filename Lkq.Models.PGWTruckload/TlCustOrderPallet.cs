using System;


namespace Lkq.Models.PGWTruckload
{
    public partial class TlCustOrderPallet
    {
        public string OrderNo { get; set; }
        public string PartNo { get; set; }
        public int? OrderQty { get; set; }
        public string ContainerNo { get; set; }
        public int? PartWgt { get; set; }
        public DateTime? InsertDt { get; set; }
    }
}
