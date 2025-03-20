namespace Lkq.ViewModel.PGWTruckload
{
    public class OrderLineViewModel
    {
        public string OrderNo { get; set; }
        public string PartNo { get { return _partNo?.ToUpper(); } set { _partNo = value?.ToUpper(); } }
        private string _partNo;
        public string PartDesc { get { return _partDesc?.ToUpper(); } set { _partDesc = value?.ToUpper(); } }
        private string _partDesc;
        public int? OrderQty { get; set; }
        public string UomCd { get { return _uomCd?.ToUpper(); } set { _uomCd = value?.ToUpper(); } }
        private string _uomCd;
        public string ItemProgramOrderId { get { return _itemProgramOrderId?.ToUpper(); } set { _itemProgramOrderId = value?.ToUpper(); } }
        private string _itemProgramOrderId;
        public string ItemPoNo { get { return _itemPono?.ToUpper(); } set { _itemPono = value?.ToUpper(); } }
        private string _itemPono;
        public short LineNo { get; set; }
        public string ArgPartNo { get { return _argpartNo?.ToUpper(); } set { _argpartNo = value?.ToUpper(); } }
        private string _argpartNo;
        public string OrigPartNo { get { return _origPartNo?.ToUpper(); } set { _origPartNo = value?.ToUpper(); } }
        private string _origPartNo;
        public int? OrigOrderQty { get; set; }
        public decimal? PrismPrice { get; set; }
        public string CancelUserIdNo { get { return _cancelUserIdNo?.ToUpper(); } set { _cancelUserIdNo = value?.ToUpper(); } }
        private string _cancelUserIdNo;
        public string OEMPartNo { get { return _oemPartNo?.ToUpper(); } set { _oemPartNo = value?.ToUpper(); } }
        private string _oemPartNo;
    }
}
