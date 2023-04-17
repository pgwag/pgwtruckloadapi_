namespace Lkq.ViewModel.PGWTruckload
{
    public class BreakOrderPartPalletViewModel
    {

        /// <summary>
        /// 
        /// </summary>
        public string OrderNo { get; set; }
        private string _partNo;
        /// <summary>
        /// 
        /// </summary>
        public string PartNo { get { return _partNo?.ToUpper(); } set { _partNo = value?.ToUpper(); } }
        /// <summary>
        /// 
        /// </summary>
        public int? OrderQty { get; set; }
        private string _containerNo;
        /// <summary>
        /// 
        /// </summary>
        public string ContainerNo { get { return _containerNo?.ToUpper(); } set { _containerNo = value?.ToUpper(); } }
        /// <summary>
        /// 
        /// </summary>
        public int? PartWgt { get; set; }
    }
}
