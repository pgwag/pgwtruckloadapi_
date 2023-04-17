namespace Lkq.ViewModel.PGWTruckload
{
    public class BuildLoadViewModel
    {
        public int? LoadNumber { get; set; }
        public long? ShipToNo { get; set; }
        public string OrderNo { get; set; }
        private string _date;
        public string Date { get { return _date?.ToUpper(); } set { _date = value?.ToUpper(); } }
        private string _createdBy;
        public string CreatedBy { get { return _createdBy?.ToUpper(); } set { _createdBy = value?.ToUpper(); } }
        public decimal? PackersEstimated { get; set; }
        public int? Sequence { get; set; }
        public string OldShipToNo { get { return _oldShipToNo?.ToUpper(); } set { _oldShipToNo = value?.ToUpper(); } }
        private string _oldShipToNo;
        public string CustAbvName { get { return _custAbvName?.ToUpper(); } set { _custAbvName = value?.ToUpper(); } }
        private string _custAbvName;

    }
}
