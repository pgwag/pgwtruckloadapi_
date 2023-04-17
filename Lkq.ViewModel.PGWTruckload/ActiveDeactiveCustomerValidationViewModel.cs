using System.Collections.Generic;

namespace Lkq.ViewModel.PGWTruckload
{
    public class ActiveDeactiveCustomerValidationViewModel
    {
        private string _masterCustomer;
        public string MasterCustomer { get { return _masterCustomer?.ToUpper(); } set { _masterCustomer = value?.ToUpper(); } }

        public List<ShiptoCustomers> ShiptoCustomer { get; set; }
        public List<GeneralCustomers> GeneralCustomer { get; set; }
        public List<OpenOrders> OpenOrder { get; set; }
    }
    public class ShiptoCustomers
    {
        public long ShiptoId { get; set; }
        private string _shipToName;
        public string ShiptoName { get { return _shipToName?.ToUpper(); } set { _shipToName = value?.ToUpper(); } }

    }
    public class GeneralCustomers
    {
        public long? CustomerId { get; set; }
        private string _customerName;
        public string CustomerName { get { return _customerName?.ToUpper(); } set { _customerName = value?.ToUpper(); } }

    }
    public class OpenOrders
    {
        public string OrderId { get; set; }
        private string _orderStatus;
        public string OrderStatus { get { return _orderStatus?.ToUpper(); } set { _orderStatus = value?.ToUpper(); } }
    }
}
