using System;

namespace Lkq.ViewModel.PGWTruckload
{
    public class PackersProjectionViewModel
    {
        public int PackersProjId { get; set; }
        public DateTime? ProjectionDate { get; set; }
        public string ProjectionDay { get { return _projectionDay?.ToUpper(); } set { _projectionDay = value?.ToUpper(); } }
        private string _projectionDay;
        public string Serviciblity { get { return _servicibility?.ToUpper(); } set { _servicibility = value?.ToUpper(); } }
        private string _servicibility;
        public decimal? AvailablePackers { get; set; }
        public decimal? EstimatedPackers { get; set; }
        public int? LocNo { get; set; }
    }
}