namespace Lkq.ViewModel.PGWTruckload
{
    public class SundryMarketViewModel
    {
        public int Part_UID_No { get; set; }
        public string Sundry_Part_No { get { return _sundryMarketBrand?.ToUpper(); } set { _sundryMarketBrand = value?.ToUpper(); } }
        private string _sundryMarketBrand;
        public string Arg_Part_No { get { return _argPartNo?.ToUpper(); } set { _argPartNo = value?.ToUpper(); } }
        private string _argPartNo;
    }
}
