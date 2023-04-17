namespace Lkq.ViewModel.PGWTruckload
{
    public class CustomerTypeViewModel
    {
        public int CustomerTypeId { get; set; }
        private string _customerType;
        public string CustomerType { get { return _customerType?.ToUpper(); } set { _customerType = value?.ToUpper(); } }
    }
}
