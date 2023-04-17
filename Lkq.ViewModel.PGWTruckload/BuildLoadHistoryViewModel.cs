using System;

namespace Lkq.ViewModel.PGWTruckload
{
    public class BuildLoadHistoryViewModel
    {
        public string OrderNo { get; set; }
        public decimal? PackersEstimated { get; set; }
        public DateTime? ShedulePackDt { get; set; }
        public int? LoadSequence { get; set; }
        private string _scheduleTime;
        public string SheduleTime { get { return _scheduleTime?.ToUpper(); } set { _scheduleTime = value?.ToUpper(); } }
        private string _customerName;
        public string CustomerName { get { return _customerName?.ToUpper(); } set { _customerName = value?.ToUpper(); } }
        private string _city;
        public string City { get { return _city?.ToUpper(); } set { _city = value?.ToUpper(); } }
        private string _status;
        public string Status { get { return _status?.ToUpper(); } set { _status = value?.ToUpper(); } }
    }
}
