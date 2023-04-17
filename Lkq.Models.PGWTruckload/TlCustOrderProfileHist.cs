using System;

namespace Lkq.Models.PGWTruckload
{
    public partial class TlCustOrderProfileHist
    {
        public int? CustNo { get; set; }
        public string OrderNo { get; set; }
        public int? ArNo { get; set; }
        public string CsrInits { get; set; }
        public string Contact { get; set; }
        public long? PhoneNo { get; set; }
        public long? FaxPhoneNo { get; set; }
        public long? IntlPhone { get; set; }
        public long? IntlFax { get; set; }
        public string ArgGeoZone { get; set; }
        public string ArgGeoArea { get; set; }
        public string BranchGeoZone { get; set; }
        public string BranchGeoArea { get; set; }
        public string InvoicingFormat { get; set; }
        public string EmailAddr { get; set; }
        public string CreditMgrNm { get; set; }
        public string CreditRatingCd { get; set; }
        public string TopsCode { get; set; }
        public string AltContact { get; set; }
        public string AltEmailAddr { get; set; }
        public string AltFax { get; set; }
        public string AltIntlFax { get; set; }
        public string AltIntlPhone { get; set; }
        public string AltPhoneNo { get; set; }
        public string ActiveInd { get; set; }
        public string UserId { get; set; }
        public string UpdateUserId { get; set; }
        public DateTime? InsertDate { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
