namespace Lkq.ViewModel.PGWTruckload
{
    public class OrderCommentsViewModel
    {
        /// <summary>
        /// 
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? LineNo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? ExtraLineNo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string CmntTypeCd { get { return _cmntTypeCd?.ToUpper(); } set { _cmntTypeCd = value?.ToUpper(); } }
        private string _cmntTypeCd;
        /// <summary>
        /// 
        /// </summary>
        public string CmntText { get { return _cmntText?.ToUpper(); } set { _cmntText = value?.ToUpper(); } }
        private string _cmntText;
        public string PartNo { get { return _partNo?.ToUpper(); } set { _partNo = value?.ToUpper(); } }
        private string _partNo;
        public bool isAdded { get; set; }
    }
}
