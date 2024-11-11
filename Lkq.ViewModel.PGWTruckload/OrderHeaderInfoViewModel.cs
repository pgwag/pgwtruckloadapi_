using System;

namespace Lkq.ViewModel.PGWTruckload
{
    public class OrderHeaderInfoViewModel
    {
        public string ORDERTYPECD { get { return _orderTypeCd?.ToUpper(); } set { _orderTypeCd = value?.ToUpper(); } }
        private string _orderTypeCd;
        public string ORDERSTATUSCD { get { return _orderstatusCd?.ToUpper(); } set { _orderstatusCd = value?.ToUpper(); } }
        private string _orderstatusCd;
        public DateTime? ORDERDT { get; set; }
        public long? SHIPTONO { get; set; } //need to look public string OldShipToNo { get; set; }
        public int? ORDERPALLETQTY { get; set; }
        public int? WEIGHT { get; set; }
        public decimal? TOTALPRICE { get; set; }
        public string AimbocsProcessing { get { return _aimbocsProcess?.ToUpper(); } set { _aimbocsProcess = value?.ToUpper(); } }
        private string _aimbocsProcess;
        public string CustName { get { return _custName?.ToUpper(); } set { _custName = value?.ToUpper(); } }
        private string _custName;
        public DateTime? ShipDt { get; set; }
        public bool CreditMemoInd { get; set; }
        public string WmsOrderStatusCd { get { return _wmsOrderStatusCd?.ToUpper(); } set { _wmsOrderStatusCd = value?.ToUpper(); } }
        private string _wmsOrderStatusCd;

    }
}
