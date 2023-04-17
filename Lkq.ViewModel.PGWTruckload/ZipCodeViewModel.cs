namespace Lkq.ViewModel.PGWTruckload
{
    public class ZipCodeViewModel
    {
        /// <summary>
        /// 
        /// </summary>
        public string CountryCd { get { return _countryCd?.ToUpper(); } set { _countryCd = value?.ToUpper(); } }
        private string _countryCd;
        /// <summary>
        /// 
        /// </summary>
        public string ZipCd { get { return _zipCd?.ToUpper(); } set { _zipCd = value?.ToUpper(); } }
        private string _zipCd;
        /// <summary>
        /// 
        /// </summary>
        public string CityCd { get { return _cityCd?.ToUpper(); } set { _cityCd = value?.ToUpper(); } }
        private string _cityCd;
        /// <summary>
        /// 
        /// </summary>
        public string StateCd { get { return _stateCd?.ToUpper(); } set { _stateCd = value?.ToUpper(); } }
        private string _stateCd;
        /// <summary>
        /// 
        /// </summary>
        public string CityNm { get { return _cityNm?.ToUpper(); } set { _cityNm = value?.ToUpper(); } }
        private string _cityNm;
        /// <summary>
        /// 
        /// </summary>
        public string StateName { get { return _stateName?.ToUpper(); } set { _stateName = value?.ToUpper(); } }
        private string _stateName;
    }
}
