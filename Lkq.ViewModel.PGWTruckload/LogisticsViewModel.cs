using System;

namespace Lkq.ViewModel.PGWTruckload
{
    public class LogisticsViewModel
    {
        public int? CustNo { get; set; }
        public string OrderNo { get; set; }
        public long? InvoiceNo { get; set; }
        public int? LoadNo { get; set; }
        public string ScheduleTime { get { return _scheduleTime?.ToUpper(); } set { _scheduleTime = value?.ToUpper(); } }
        private string _scheduleTime;
        public DateTime? DeliveryDt { get; set; }
        public DateTime? ScheduleDt { get; set; }
        public string LoadSequence { get { return _loadSequence?.ToUpper(); } set { _loadSequence = value?.ToUpper(); } }
        private string _loadSequence;
        public string CustAbvName { get { return _custAbvName?.ToUpper(); } set { _custAbvName = value?.ToUpper(); } }
        private string _custAbvName;
    }
}
