using System;
using System.Collections.Generic;

namespace Lkq.ViewModel.PGWTruckload
{
    public class OptimizeOrderViewModel
    {
        public string ORDERNO { get; set; }
        public string CUSTNM { get { return _custNm?.ToUpper(); } set { _custNm = value?.ToUpper(); } }
        private string _custNm;
        public string CITYNM { get { return _cityNm?.ToUpper(); } set { _cityNm = value?.ToUpper(); } }
        private string _cityNm;
        public string TOPSCODE { get { return _topsCode?.ToUpper(); } set { _topsCode = value?.ToUpper(); } }
        private string _topsCode;
        public DateTime? DELIVERYDT { get; set; }
        public DateTime? SCHEDULEDT { get; set; }
        public short? ORDERPALLETQTY { get; set; }
        public string ORDERSTATUSCD { get { return _OrderStatusCd?.ToUpper(); } set { _OrderStatusCd = value?.ToUpper(); } }
        private string _OrderStatusCd;
        public int? ORDERWGT { get; set; }
        public decimal? ESTIMATEDPACKERS { get; set; }
        public List<string> ORDERINFO { get; set; }
        public string AimbocsProcessing { get { return _aimbocsProcessing?.ToUpper(); } set { _aimbocsProcessing = value?.ToUpper(); } }
        private string _aimbocsProcessing;
        public DateTime? DUEDATE { get; set; }
    }
}
