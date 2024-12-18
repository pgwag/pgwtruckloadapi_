namespace Lkq.ViewModel.PGWTruckload
{
    public class CreateOrderLineViewModel
    {
        public string OrderNo { get; set; }
        private string _partNo;
        public string PartNo { get { return _partNo?.ToUpper(); } set { _partNo = value?.ToUpper(); } }
        private string _partDesc;
        public string PartDesc { get { return _partDesc?.ToUpper(); } set { _partDesc = value?.ToUpper(); } }
        public short? OrderQty { get; set; }
        private string _uomCd;
        public string UomCd { get { return _uomCd?.ToUpper(); } set { _uomCd = value?.ToUpper(); } }
        private string _itemProgramOrderId;
        public string ItemProgramOrderId { get { return _itemProgramOrderId?.ToUpper(); } set { _itemProgramOrderId = value?.ToUpper(); } }
        private string _itemPoNo;
        public string ItemPoNo { get { return _itemPoNo?.ToUpper(); } set { _itemPoNo = value?.ToUpper(); } }
        public short LineNo { get; set; }
        private string _argPartNo;
        public string ArgPartNo { get { return _argPartNo?.ToUpper(); } set { _argPartNo = value?.ToUpper(); } }
        private string _origpartNo;
        public string OrigPartNo { get { return _origpartNo?.ToUpper(); } set { _origpartNo = value?.ToUpper(); } }
        public int? OrigOrderQty { get; set; }
        private string _origInterchangePartNo;
        public string OrigInterchgPartNo { get { return _origInterchangePartNo?.ToUpper(); } set { _origInterchangePartNo = value?.ToUpper(); } }
        public decimal? PrismPrice { get; set; }
        public string ClosedOrderNo { get; set; }
        public int? ClosedLineNo { get; set; }
        public string CustPartNo { get { return _custPartNo?.ToUpper(); } set { _custPartNo = value?.ToUpper(); } }
        private string _custPartNo;
        

    }
}
