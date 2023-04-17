namespace Lkq.ViewModel.PGWTruckload
{
    public class VendorViewModel
    {

        /// <summary>
        /// 
        /// </summary>
        public string VendorCd { get { return _vendorCd?.ToUpper(); } set { _vendorCd = value?.ToUpper(); } }
        private string _vendorCd;
    }
}
