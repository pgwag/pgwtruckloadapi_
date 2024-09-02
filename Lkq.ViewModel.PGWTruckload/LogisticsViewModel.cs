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
        public string CarrierServiceLevel { get { return _carrierServiceLevel?.ToUpper(); } set { _carrierServiceLevel = value?.ToUpper(); } }
        private string _carrierServiceLevel;
        public string ProNumber { get { return _proNumber?.ToUpper(); } set { _proNumber = value?.ToUpper(); } }
        private string _proNumber;
        public string CarrierCode { get { return _carrierCode?.ToUpper(); } set { _carrierCode = value?.ToUpper(); } }
        private string _carrierCode;
        public string CarrierScac { get { return _carrierScac?.ToUpper(); } set { _carrierScac = value?.ToUpper(); } }
        private string _carrierScac;
        public string SealNumber { get { return _sealNumber?.ToUpper(); } set { _sealNumber = value?.ToUpper(); } }
        private string _sealNumber;
        public string OrderPriorityInd { get { return _orderPriorityInd?.ToUpper(); } set { _orderPriorityInd = value?.ToUpper(); } }
        private string _orderPriorityInd;
        public string ExactQtyInd { get { return _exactQtyInd?.ToUpper(); } set { _exactQtyInd = value?.ToUpper(); } }
        private string _exactQtyInd;
    }
}
