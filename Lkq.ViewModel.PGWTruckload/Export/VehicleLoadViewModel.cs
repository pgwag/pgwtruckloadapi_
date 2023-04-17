using System;

namespace Lkq.ViewModel.PGWTruckload.Export
{
    public class VehicleLoadViewModel
    {
        public string OrderNo { get; set; }
        public int? LocNo { get; set; }
        public String ArriveDate { get; set; }
        public string BranchNo { get; set; }
        public int? destStatus { get; set; }
        public String ShipDt { get; set; }
        public int? sourceStatus { get; set; }
        public string transMode { get; set; }
        public string Status { get; set; }
    }
}
