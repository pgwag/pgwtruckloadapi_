namespace Lkq.ViewModel.PGWTruckload
{
    public class PartsInventoryViewDetails
    {
        public int PartIdNo { get; set; }
        public string PartNumber { get { return _partNumber?.ToUpper(); } set { _partNumber = value?.ToUpper(); } }
        private string _partNumber;
        public string PartDescription { get { return _partDesc?.ToUpper(); } set { _partDesc = value?.ToUpper(); } }
        private string _partDesc;
        public string RestrictedCode { get { return _restrictedCode?.ToUpper(); } set { _restrictedCode = value?.ToUpper(); } }
        private string _restrictedCode;
        public int? OnHandQuantity { get; set; }
        public int? PurchaseOrderQuantity { get; set; }
        public int? Demand { get; set; }
        public int? Available { get; set; }
        public int? OpenOrders { get; set; }
        public int? ClosedOrders { get; set; }
        public string OemPartNumber { get { return _oemPartNumber?.ToUpper(); } set { _oemPartNumber = value?.ToUpper(); } }
        private string _oemPartNumber;
        public string PartType { get { return _partType?.ToUpper(); } set { _partType = value?.ToUpper(); } }
        private string _partType;
        public int LocNo { get; set; }
    }
}