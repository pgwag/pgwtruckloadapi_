namespace Lkq.ViewModel.PGWTruckload
{
    public class MarketingBrandViewModel
    {
        public string MarketingBrandCd { get { return _marketingBrandCd?.ToUpper(); } set { _marketingBrandCd = value?.ToUpper(); } }
        private string _marketingBrandCd;
        /// <summary>
        /// 
        /// </summary>
        public string MarketingBrandName { get { return _marketingBrandName?.ToUpper(); } set { _marketingBrandName = value?.ToUpper(); } }
        private string _marketingBrandName;
    }
}
