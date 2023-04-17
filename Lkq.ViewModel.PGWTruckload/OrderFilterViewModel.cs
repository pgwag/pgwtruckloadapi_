using System.ComponentModel.DataAnnotations;

namespace Lkq.ViewModel.PGWTruckload
{
    public class OrderFilterViewModel
    {
        [MinLength(6)]
        public string order_No { get; set; }
        [MinLength(3)]
        public string orderStatus { get { return _orderstatus?.ToUpper(); } set { _orderstatus = value?.ToUpper(); } }
        private string _orderstatus;
        public string orderDt { get { return _orderDt?.ToUpper(); } set { _orderDt = value?.ToUpper(); } }
        private string _orderDt;
        [MinLength(3)]
        public string cust_PO_NO { get { return _cust_Po_no?.ToUpper(); } set { _cust_Po_no = value?.ToUpper(); } }
        private string _cust_Po_no;
        [MinLength(3)]
        public string keyword { get { return _keyword?.ToUpper(); } set { _keyword = value?.ToUpper(); } }
        private string _keyword;
        [MinLength(3)]
        public string custName { get { return _custName?.ToUpper(); } set { _custName = value?.ToUpper(); } }
        private string _custName;
        [MinLength(3)]
        public string city { get { return _city?.ToUpper(); } set { _city = value?.ToUpper(); } }
        private string _city;
        public int? pallets { get; set; }
        public int? orderQty { get; set; }
        public int? origOrderQty { get; set; }

    }
}
