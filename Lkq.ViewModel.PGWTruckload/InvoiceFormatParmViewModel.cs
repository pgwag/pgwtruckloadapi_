namespace Lkq.ViewModel.PGWTruckload
{
    public class InvoiceFormatParmViewModel
    {
        private string _invoiceCd;
        public string InvoiceCd { get { return _invoiceCd?.ToUpper(); } set { _invoiceCd = value?.ToUpper(); } }
        public string InvoiceDesc { get { return _invoiceDesc?.ToUpper(); } set { _invoiceDesc = value?.ToUpper(); } }
        private string _invoiceDesc;
    }
}
