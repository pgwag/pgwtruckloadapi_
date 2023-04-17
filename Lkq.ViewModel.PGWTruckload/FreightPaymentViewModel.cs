namespace Lkq.ViewModel.PGWTruckload
{
    public class FreightPaymentViewModel
    {
        public int FreightPaymentId { get; set; }
        public string FreightPaymentType { get { return _freightPaymentType?.ToUpper(); } set { _freightPaymentType = value?.ToUpper(); } }
        private string _freightPaymentType;
    }
}