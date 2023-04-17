namespace Lkq.ViewModel.PGWTruckload
{
    public class LoadViewModel
    {
        public string Order_no { get; set; }
        public string CustNameAndCity { get { return _custNameAndCity?.ToUpper(); } set { _custNameAndCity = value?.ToUpper(); } }
        private string _custNameAndCity;
        public int? LoadSequence { get; set; }
    }
}
