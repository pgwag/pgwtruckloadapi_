using System.Text.Json.Serialization;

namespace Lkq.ViewModel.PGWTruckload
{
    public class CustOrderProfileViewModel
    {
        [JsonPropertyName("ARNumber")]
        public int? ArNo { get; set; }
        [JsonPropertyName("CSR")]
        private string _csrinits;
        public string CsrInits { get { return _csrinits?.ToUpper(); } set { _csrinits = value?.ToUpper(); } }
        private string _contact;
        public string Contact { get { return _contact?.ToUpper(); } set { _contact = value?.ToUpper(); } }
        private string _emailAddr;
        public string EmailAddr { get { return _emailAddr?.ToUpper(); } set { _emailAddr = value?.ToUpper(); } }

        [JsonPropertyName("primaryPhone")]
        public long? InforBpNo { get; set; }  // This refers to Phone no in the UI
        [JsonPropertyName("primaryFax")]
        public long? FaxPhoneNo { get; set; }
        [JsonPropertyName("primaryIntlPhone")]
        public long? IntlPhone { get; set; }
        [JsonPropertyName("primaryIntlFax")]
        public long? IntlFax { get; set; }
        private string _argGeoZone;
        public string ArgGeoZone { get { return _argGeoZone?.ToUpper(); } set { _argGeoZone = value?.ToUpper(); } }
        private string _argGeoArea;
        public string ArgGeoArea { get { return _argGeoArea?.ToUpper(); } set { _argGeoArea = value?.ToUpper(); } }
        private string _branchGeoZone;
        public string BranchGeoZone { get { return _branchGeoZone?.ToUpper(); } set { _branchGeoZone = value?.ToUpper(); } }
        private string _branchGeoArea;
        public string BranchGeoArea { get { return _branchGeoArea?.ToUpper(); } set { _branchGeoArea = value?.ToUpper(); } }
        private string _invoiceFormatCd;
        public string InvoiceFormatCd { get { return _invoiceFormatCd?.ToUpper(); } set { _invoiceFormatCd = value?.ToUpper(); } }
        private string _creditRatingCd;
        public string CreditRatingCd { get { return _creditRatingCd?.ToUpper(); } set { _creditRatingCd = value?.ToUpper(); } }
        private string _creditMgrName;
        public string CreditMgrNm { get { return _creditMgrName?.ToUpper(); } set { _creditMgrName = value?.ToUpper(); } }
        private string _billingTerms;
        public string BillingTerms { get { return _billingTerms?.ToUpper(); } set { _billingTerms = value?.ToUpper(); } }
        private string _topsCode;
        public string TOPSCodes { get { return _topsCode?.ToUpper(); } set { _topsCode = value?.ToUpper(); } }
        // Alt contact details
        private string _altContact;
        public string AltContact { get { return _altContact?.ToUpper(); } set { _altContact = value?.ToUpper(); } }
        private string _altEmailAddr;
        public string AltEmailAddr { get { return _altEmailAddr?.ToUpper(); } set { _altEmailAddr = value?.ToUpper(); } }
        private string _altFax;
        public string AltFax { get { return _altFax?.ToUpper(); } set { _altFax = value?.ToUpper(); } }
        private string _altIntFax;
        public string AltIntlFax { get { return _altIntFax?.ToUpper(); } set { _altIntFax = value?.ToUpper(); } }
        private string _altIntPhone;
        public string AltIntlPhone { get { return _altIntPhone?.ToUpper(); } set { _altIntPhone = value?.ToUpper(); } }
        private string _altPhoneNo;
        public string AltPhoneNo { get { return _altPhoneNo?.ToUpper(); } set { _altPhoneNo = value?.ToUpper(); } }

    }
}
