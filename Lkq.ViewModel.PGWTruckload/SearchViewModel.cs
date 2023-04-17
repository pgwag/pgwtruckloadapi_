using System.ComponentModel.DataAnnotations;

namespace Lkq.ViewModel.PGWTruckload
{
    public class SearchViewModel
    {
        [MinLength(6)]
        public string orderNo { get; set; }
        [MinLength(3)]
        public string keyword { get { return _keyword?.ToUpper(); } set { _keyword = value?.ToUpper(); } }
        private string _keyword;
        public long invoiceNo { get; set; }
        [MinLength(3)]
        public string partNo { get { return _partNo?.ToUpper(); } set { _partNo = value?.ToUpper(); } }
        private string _partNo;
        public long custNo { get; set; }
        public string startInvoiceDate { get { return _startInvoiceDate?.ToUpper(); } set { _startInvoiceDate = value?.ToUpper(); } }
        private string _startInvoiceDate;
        public string endInvoiceDate { get { return _endInvoiceDate?.ToUpper(); } set { _endInvoiceDate = value?.ToUpper(); } }
        private string _endInvoiceDate;
    }
}
