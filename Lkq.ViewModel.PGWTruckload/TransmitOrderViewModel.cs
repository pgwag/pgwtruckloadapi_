using System;
using System.Collections.Generic;

namespace Lkq.ViewModel.PGWTruckload
{
    public class TransmitOrderViewModel
    {
        public int LoadNo { get; set; }
        public List<TransmitLoadNo> TransmitLoadNos { get; set; }
    }
    public class TransmitLoadNo
    {
        public int LoadNo { get; set; }
        public string OrderNo { get; set; }
        public string CustNm { get { return _custNm?.ToUpper(); } set { _custNm = value?.ToUpper(); } }
        private string _custNm;
        public string CityNm { get { return _cityNm?.ToUpper(); } set { _cityNm = value?.ToUpper(); } }
        private string _cityNm;
        public DateTime? ScheduleDt { get; set; }
        public DateTime? ScheduleTime { get; set; }
        public string ScheduleTimeSpan { get; set; }
        public string OrderStatusCd { get { return _orderStatusCd?.ToUpper(); } set { _orderStatusCd = value?.ToUpper(); } }
        private string _orderStatusCd;
        public string Pad { get { return _pad?.ToUpper(); } set { _pad = value?.ToUpper(); } }
        private string _pad;
        public decimal? EstimatedPackers { get; set; }
        public List<string> OrderInfo { get; set; }
        public string AimbocsProcessing { get { return _aimbocsProcessing?.ToUpper(); } set { _aimbocsProcessing = value?.ToUpper(); } }
        private string _aimbocsProcessing;
        public string AimIncompleteFlag { get { return _aimIncompleteFlag?.ToUpper(); } set { _aimIncompleteFlag = value?.ToUpper(); } }
        private string _aimIncompleteFlag;

    }
}
