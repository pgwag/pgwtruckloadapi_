using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Lkq.ViewModel.PGWTruckload
{
    public class OrderLinesViewModel
    {
        public string PARTNO { get { return _partno?.ToUpper(); } set { _partno = value?.ToUpper(); } }
        private string _partno;
        public int? ORDERQTY { get; set; }
        public int? ORIGORDERQTY { get; set; }
        public int? ORDERPALLETQTY { get; set; }
        public int? BACKORDERQTY { get; set; }
        public int LINENO { get; set; }
        public string UOMCD { get { return _UomCd?.ToUpper(); } set { _UomCd = value?.ToUpper(); } }
        private string _UomCd;
        public decimal? PRISMPRICE { get; set; }
        public decimal? TLPRICE { get; set; }
        public decimal? SELLINGPRICE { get; set; }
        public decimal? TOTALPRICE { get; set; }
        public string TRADEMARKCD { get { return _trademarkCd?.ToUpper(); } set { _trademarkCd = value?.ToUpper(); } }
        private string _trademarkCd;
        //public string CMNTTEXT { get; set; }
        public string PROGRAMORDERID { get { return _programOrderId?.ToUpper(); } set { _programOrderId = value?.ToUpper(); } }
        private string _programOrderId;
        public string ITEMPONO { get { return _ItemPoNo?.ToUpper(); } set { _ItemPoNo = value?.ToUpper(); } }
        private string _ItemPoNo;
        public string PARTDESC { get { return _partDesc?.ToUpper(); } set { _partDesc = value?.ToUpper(); } }
        private string _partDesc;
        public string PartFailedDueto { get { return _partFailedDueTo?.ToUpper(); } set { _partFailedDueTo = value?.ToUpper(); } }
        private string _partFailedDueTo;
        [JsonPropertyName("Notes")]
        public virtual IEnumerable<string> CMNTTEXT { get; set; }
        public bool ShowClosedOrderPopup { get; set; }
        public bool SelectClosedOrder { get; set; }
        public int? SHIPQTY { get; set; }
        private string _oemPartNo;
        public string OEMPARTNO { get { return _oemPartNo?.ToUpper(); } set { _oemPartNo = value?.ToUpper(); } }
        
    }
}
