namespace Lkq.ViewModel.PGWTruckload
{
    public class CustAversionViewModel
    {
        /// <summary>
        /// 
        /// </summary>
        public long CustAversionId { get; set; }
        public long CustNo { get; set; }
        public long ShiptoNo { get; set; }
        private string _nagsPrefix;
        /// <summary>
        /// 
        /// </summary>
        public string NagsPrefix { get { return _nagsPrefix?.ToUpper(); } set { _nagsPrefix = value?.ToUpper(); } }
        private string _nagsNo;
        /// <summary>
        /// 
        /// </summary>
        public string NagsNo { get { return _nagsNo?.ToUpper(); } set { _nagsNo = value?.ToUpper(); } }
        private string _color;
        /// <summary>
        /// 
        /// </summary>
        public string Color { get { return _color?.ToUpper(); } set { _color = value?.ToUpper(); } }
        private string _hardware;
        /// <summary>
        /// 
        /// </summary>
        public string Hardware { get { return _hardware?.ToUpper(); } set { _hardware = value?.ToUpper(); } }
        private string _activeStatus;
        /// <summary>
        /// 
        /// </summary>
        public string ActiveStatus { get { return _activeStatus?.ToUpper(); } set { _activeStatus = value?.ToUpper(); } }
        private string _vendor;
        /// <summary>
        /// 
        /// </summary>
        public string Vendor { get { return _vendor?.ToUpper(); } set { _vendor = value?.ToUpper(); } }
        private string _dotNumber;
        /// <summary>
        /// 
        /// </summary>
        public string DotNumber { get { return _dotNumber?.ToUpper(); } set { _dotNumber = value?.ToUpper(); } }
        private string _sunryMarket;
        /// <summary>
        /// 
        /// </summary>
        public string SundryMarket { get { return _sunryMarket?.ToUpper(); } set { _sunryMarket = value?.ToUpper(); } }
        private string _notes;
        /// <summary>
        /// 
        /// </summary>
        public string Notes { get { return _notes?.ToUpper(); } set { _notes = value?.ToUpper(); } }
        private string _marketingBrand;
        /// <summary>
        /// 
        /// </summary>

        public string MarketingBrand { get { return _marketingBrand?.ToUpper(); } set { _marketingBrand = value?.ToUpper(); } }
        private string _partType;
        public string PartType { get { return _partType?.ToUpper(); } set { _partType = value?.ToUpper(); } }
    }

}
