using System;

namespace Lkq.ViewModel.PGWTruckload
{
    public class ScheduleLTLOrderViewModel
    {
        public string OrderNo { get; set; }
        public int? CS { get; set; }
        public int? STKLT { get; set; }
        public short? LamiRepack { get; set; }
        public short? TempRepack { get; set; }
        public string ShipToCustNm { get { return _shipTOCustNm?.ToUpper(); } set { _shipTOCustNm = value?.ToUpper(); } }
        private string _shipTOCustNm;
        public string ShipToCityNm { get { return _shipToCityNm?.ToUpper(); } set { _shipToCityNm = value?.ToUpper(); } }
        private string _shipToCityNm;
        public DateTime? ScheduleDt { get; set; }
        public int? LoadSequence { get; set; }
        public string OrderStatusCd { get { return _orderstatusCd?.ToUpper(); } set { _orderstatusCd = value?.ToUpper(); } }
        private string _orderstatusCd;
        public int HAZMATWgt { get; set; }
        public int ESTPCK { get; set; }
    }
}
