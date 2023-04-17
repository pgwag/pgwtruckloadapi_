using System;

namespace Lkq.ViewModel.PGWTruckload
{
    public class TransmitOrderScheduleDataViewModel
    {
        public int LoadNo { get; set; }
        public DateTime? ScheduleTime { get; set; }
        public DateTime? ScheduleDt { get; set; }
        public string Pad { get { return _pad?.ToUpper(); } set { _pad = value?.ToUpper(); } }
        private string _pad;
        public string Operation { get { return _operation?.ToUpper(); } set { _operation = value?.ToUpper(); } }
        private string _operation;
    }
}
