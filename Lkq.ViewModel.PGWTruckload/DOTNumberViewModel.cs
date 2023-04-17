namespace Lkq.ViewModel.PGWTruckload
{
    public class DOTNumberViewModel
    {
        /// <summary>
        /// Dot_No
        /// </summary>
        public string Dot_No { get { return _dot_No?.ToUpper(); } set { _dot_No = value?.ToUpper(); } }
        private string _dot_No;
        /// <summary>
        /// VendorId
        /// </summary>
        public string VendorId { get { return _vendorId?.ToUpper(); } set { _vendorId = value?.ToUpper(); } }
        private string _vendorId;
        /// <summary>
        /// VendorDesc
        /// </summary>
        public string VendorDesc { get { return _vendorDesc?.ToUpper(); } set { _vendorDesc = value?.ToUpper(); } }
        private string _vendorDesc;
    }
}
