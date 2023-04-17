namespace Lkq.ViewModel.PGWTruckload
{
    public class CountryViewModel
    {
        public int CountryId { get; set; }
        private string _countryNm;
        public string CountryNm { get { return _countryNm?.ToUpper(); } set { _countryNm = value?.ToUpper(); } }
        private string _countryCd;
        public string CountryCd { get { return _countryCd?.ToUpper(); } set { _countryCd = value?.ToUpper(); } }
    }
}
