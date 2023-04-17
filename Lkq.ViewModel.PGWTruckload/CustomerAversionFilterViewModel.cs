namespace Lkq.ViewModel.PGWTruckload
{
    public class CustomerAversionFilterViewModel
    {
        private string _nagsPrefix;
        public string NagsPrefix { get { return _nagsPrefix?.ToUpper(); } set { _nagsPrefix = value?.ToUpper(); } }
        private string _nagsNumber;
        public string NagsNumber { get { return _nagsNumber?.ToUpper(); } set { _nagsNumber = value?.ToUpper(); } }
        private string _color;
        public string Color { get { return _color?.ToUpper(); } set { _color = value?.ToUpper(); } }
        private string _hardware;
        public string Hardware { get { return _hardware?.ToUpper(); } set { _hardware = value?.ToUpper(); } }
        private string _marketingBrand;
        public string MarketingBrand { get { return _marketingBrand?.ToUpper(); } set { _marketingBrand = value?.ToUpper(); } }
        private string _vendor;
        public string Vendor { get { return _vendor?.ToUpper(); } set { _vendor = value?.ToUpper(); } }
        private string _dotNumber;
        public string DotNumber { get { return _dotNumber?.ToUpper(); } set { _dotNumber = value?.ToUpper(); } }
        private string _sundryMarketBrand;
        public string SundryMarketBrand { get { return _sundryMarketBrand?.ToUpper(); } set { _sundryMarketBrand = value?.ToUpper(); } }
    }
}
