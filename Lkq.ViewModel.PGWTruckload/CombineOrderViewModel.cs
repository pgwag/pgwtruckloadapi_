using System;
using System.Collections.Generic;

namespace Lkq.ViewModel.PGWTruckload
{
    public class CombineOrderViewModel
    {
        public List<OrderList> orderList { get; set; }
        public List<MasterOrderList> masterOrderList { get; set; }
    }

    public class OrderList
    {
        public string OrderNo { get; set; }
        private string _cityName;
        public string CityNm { get { return _cityName?.ToUpper(); } set { _cityName = value?.ToUpper(); } }
        private string _keyword;
        public string Keyword { get { return _keyword?.ToUpper(); } set { _keyword = value?.ToUpper(); } }
        public DateTime? OrderdDt { get; set; }
        private string _custPoNo;
        public string CustPONo { get { return _custPoNo?.ToUpper(); } set { _custPoNo = value?.ToUpper(); } }
        public byte? OrderPalletQty { get; set; }
        public int? OrderWeight { get; set; }
        private string _orderStatusCd;
        public string OrderStatusCd { get { return _orderStatusCd?.ToUpper(); } set { _orderStatusCd = value?.ToUpper(); } }
        private string _aimbocsProcessing;
        public string AimbocsProcessing { get { return _aimbocsProcessing?.ToUpper(); } set { _aimbocsProcessing = value?.ToUpper(); } }

    }
    public class MasterOrderList
    {
        public string OrderNo { get; set; }
        private string _cityNm;
        public string CityNm { get { return _cityNm?.ToUpper(); } set { _cityNm = value?.ToUpper(); } }
        private string _keyword;
        public string Keyword { get { return _keyword?.ToUpper(); } set { _keyword = value?.ToUpper(); } }
        private string _custPoNo;
        public string CustPONo { get { return _custPoNo?.ToUpper(); } set { _custPoNo = value?.ToUpper(); } }
        public DateTime? OrderdDt { get; set; }
        public byte? OrderPalletQty { get; set; }
        public int? OrderWeight { get; set; }
        private string _orderstatusCd;
        public string OrderStatusCd { get { return _orderstatusCd?.ToUpper(); } set { _orderstatusCd = value?.ToUpper(); } }
    }

    public class NoCombineCustomersAndOrders
    {
        public long ShiptoCustomer { get; set; }
        private string _keyword;
        public string Keyword { get { return _keyword?.ToUpper(); } set { _keyword = value?.ToUpper(); } }

    }
}
