using Lkq.Utilities.PGWTruckload.Paging;
using System;

namespace Lkq.ViewModel.PGWTruckload
{
    public class CustOrderPartViewModel
    {
        public string ORDERNO { get; set; }
        private string _partNo;
        public string PARTNO { get { return _partNo?.ToUpper(); } set { _partNo = value?.ToUpper(); } }
        private string _partDesc;
        public string PARTDESC { get { return _partDesc?.ToUpper(); } set { _partDesc = value?.ToUpper(); } }
        private string _custPartNo;
        public string CUSTPARTNO { get { return _custPartNo?.ToUpper(); } set { _custPartNo = value?.ToUpper(); } }
        private string _itemPoNo;
        public string ITEMPONO { get { return _itemPoNo?.ToUpper(); } set { _itemPoNo = value?.ToUpper(); } }
        public short? ORDERQTY { get; set; }
        public int? ORIGORDERQTY { get; set; }
        public short? TOTSHIPQTY { get; set; }
        public decimal? SELLINGPRICE { get; set; }
        public int? PRICENO { get; set; }
        public int? CUSTNO { get; set; }
        private string _orderStatusCd;
        public string ORDERSTATUSCD { get { return _orderStatusCd?.ToUpper(); } set { _orderStatusCd = value?.ToUpper(); } }
        public DateTime? ORDERDT { get; set; }
        private string _custPoNo;
        public string CUSTPONO { get { return _custPoNo?.ToUpper(); } set { _custPoNo = value?.ToUpper(); } }
        private string _oldCustNo;
        public string OLDCUSTNO { get { return _oldCustNo?.ToUpper(); } set { _oldCustNo = value?.ToUpper(); } }
        private string _soldToCustNm;
        public string SOLDTOCUSTNM { get { return _soldToCustNm?.ToUpper(); } set { _soldToCustNm = value?.ToUpper(); } }
        private string _shipToCityNm;
        public string SHIPTOCITYNM { get { return _shipToCityNm?.ToUpper(); } set { _shipToCityNm = value?.ToUpper(); } }
        private string _orderTypeCd;
        public string ORDERTYPECD { get { return _orderTypeCd?.ToUpper(); } set { _orderTypeCd = value?.ToUpper(); } }
        public int? SHIPTONO { get; set; }
        public int? ORDERPALLETQTY { get; set; }
        private string _wmsOrderStatusCd;
        public string WmsOrderStatusCd { get { return _wmsOrderStatusCd?.ToUpper(); } set { _wmsOrderStatusCd = value?.ToUpper(); } }
        public PagedList<CustOrderPartViewModel> orderList { get; set; }
        public PagingMetadata pagingMetaData { get; set; }

    }

    public class PartQtyViewModel
    {
        public int? OnHandQty { get; set; }
        public int? AvailableQty { get; set; }
    }
}
