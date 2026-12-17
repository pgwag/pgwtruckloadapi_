using System;
using System.Collections.Generic;

namespace Lkq.ViewModel.PGWTruckload
{
    public class OrderViewModel
    {
        public string ORDERNO { get; set; }
        public int? CUSTNO { get; set; }
        public string ORDERSTATUSCD { get { return _orderstatusCd?.ToUpper(); } set { _orderstatusCd = value?.ToUpper(); } }
        private string _orderstatusCd;
        //public string ORDERDT { get { return _orderDt?.ToUpper(); } set { _orderDt = value?.ToUpper(); } }
        //private string _orderDt;
        public string CUSTPONO { get { return _custPoNo?.ToUpper(); } set { _custPoNo = value?.ToUpper(); } }
        private string _custPoNo;
        public string OLDSHIPTONO { get { return _oldShipTOno?.ToUpper(); } set { _oldShipTOno = value?.ToUpper(); } }
        private string _oldShipTOno;
        public string SHIPTOCUSTNM { get { return _shipTOCustNm?.ToUpper(); } set { _shipTOCustNm = value?.ToUpper(); } }
        private string _shipTOCustNm;
        public string SHIPTOCITYNM { get { return _shipTOCityNm?.ToUpper(); } set { _shipTOCityNm = value?.ToUpper(); } }
        private string _shipTOCityNm;
        public string ORDERTYPECD { get { return _orderTypeCd?.ToUpper(); } set { _orderTypeCd = value?.ToUpper(); } }
        private string _orderTypeCd;
        public int? SHIPTONO { get; set; }
        public int? ORDERPALLETQTY { get; set; }
        public List<string> ORDERINFO { get; set; }
        public string AimbocsProcessing { get { return _aimbocsProcess?.ToUpper(); } set { _aimbocsProcess = value?.ToUpper(); } }
        private string _aimbocsProcess;
        public bool ShowReport { get; set; }
        public bool CreditMemo { get; set; }
        public DateTime ORDERDT { get; set; }
        public int? ORDERQTY { get; set; }
        public int? ORIGORDERQTY { get; set; }
        public string PartNo { get { return _partNo?.ToUpper(); } set { _partNo = value?.ToUpper(); } }
        private string _partNo;
        public string AimIncompleteFlag { get { return _aimIncompleteFlag?.ToUpper(); } set { _aimIncompleteFlag = value?.ToUpper(); } }
        private string _aimIncompleteFlag;

        public int? PartUidNo { get; set; }
        public string WmsOrderStatusCd { get { return _wmsOrderStatusCd?.ToUpper(); } set { _wmsOrderStatusCd = value?.ToUpper(); } }
        private string _wmsOrderStatusCd;
        public bool SpecialOrderFlag { get; set; }


    }
}
