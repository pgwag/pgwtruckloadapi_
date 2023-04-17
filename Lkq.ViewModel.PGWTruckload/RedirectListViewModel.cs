namespace Lkq.ViewModel.PGWTruckload
{
    public class RedirectListViewModel
    {
        /// <summary>
        /// /
        /// </summary>
        public int CustRedirectId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string RedirectName { get { return _redirectName?.ToUpper(); } set { _redirectName = value?.ToUpper(); } }
        private string _redirectName;
        /// <summary>
        /// 
        /// </summary>
        public string TopsCode { get { return _topsCode?.ToUpper(); } set { _topsCode = value?.ToUpper(); } }
        private string _topsCode;
        /// <summary>
        /// 
        /// </summary>
        public long ShipToNo { get; set; }

        //public decimal ShipRedirectId { get; set; }
        //public string RedirectName { get; set; }
        //public string TopsCode { get; set; }
        //public int ShipToNo { get; set; }
    }
}
