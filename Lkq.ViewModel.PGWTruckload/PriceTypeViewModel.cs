namespace Lkq.ViewModel.PGWTruckload
{
    public class PriceTypeViewModel
    {
        public string PriceTypeCd { get { return _priceTypeCd?.ToUpper(); } set { _priceTypeCd = value?.ToUpper(); } }
        private string _priceTypeCd;
        public string PriceTypeShortDesc { get { return _prictypeShortDesc?.ToUpper(); } set { _prictypeShortDesc = value?.ToUpper(); } }
        private string _prictypeShortDesc;
        public string PriceTypeDesc { get { return _priceTypeDesc?.ToUpper(); } set { _priceTypeDesc = value?.ToUpper(); } }
        private string _priceTypeDesc;
    }
}
