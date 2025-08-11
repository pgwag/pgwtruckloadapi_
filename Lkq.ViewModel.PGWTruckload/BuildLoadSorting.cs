using System;

namespace Lkq.ViewModel.PGWTruckload
{
    public class BuildLoadSorting
    {
        public string OrderNo { get; set; }
        private string _mode;
        public string Mode { get { return _mode?.ToUpper(); } set { _mode = value?.ToUpper(); } }
        private string _shipTOAddress;
        public string ShiptoAddress { get { return _shipTOAddress?.ToUpper(); } set { _shipTOAddress = value?.ToUpper(); } }
        public int? OrderPalletQty { get; set; }
        public int? OrderWeight { get; set; }
        public decimal? PackersEstimated { get; set; }
        public int Sequence { get; set; }
        private string _carrier;
        public string Carrier { get { return _carrier?.ToUpper(); } set { _carrier = value?.ToUpper(); } }
        public DateTime? ShedulePackDt { get; set; }
        private string _bookingNumber;
        public string BookingNumber { get { return _bookingNumber?.ToUpper(); } set { _bookingNumber = value?.ToUpper(); } }
        public DateTime? ArrivalTime { get; set; }
        public int RouteNumber { get; set; }
        private string _aimbocsProcesing;
        public string AimbocsProcessing { get { return _aimbocsProcesing?.ToUpper(); } set { _aimbocsProcesing = value?.ToUpper(); } }
        private string _custKeyword;
        public string CustKeyword { get { return _custKeyword?.ToUpper(); } set { _custKeyword = value?.ToUpper(); } }
        public int? LoadNo { get; set; }
        public string CustNm { get { return _custNm?.ToUpper(); } set { _custNm = value?.ToUpper(); } }
        private string _custNm;

        public string OrderInformation { get; set; }
    }
}
