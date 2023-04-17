using System.ComponentModel.DataAnnotations;

namespace Lkq.ViewModel.PGWTruckload
{
    public class OrderListFiltersViewModel
    {
        [StringLength(6)]
        public string order_No { get; set; }
        [MinLength(3)]
        public string orderStatus { get { return _orderStatus?.ToUpper(); } set { _orderStatus = value?.ToUpper(); } }
        private string _orderStatus;
        public string orderDt { get { return _orderDt?.ToUpper(); } set { _orderDt = value?.ToUpper(); } }
        private string _orderDt;
        [MinLength(3)]
        public string cust_PO_NO { get { return _custPoNo?.ToUpper(); } set { _custPoNo = value?.ToUpper(); } }
        private string _custPoNo;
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
        public int? OrderWgt { get; set; }
    }
}
