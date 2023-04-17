using System;
using System.Collections.Generic;


namespace Lkq.Models.PGWTruckload
{
    public partial class TlVendor
    {
        public TlVendor()
        {
            //            TlPoHeaders = new HashSet<TlPoHeader>();
            TlVendorParts = new HashSet<TlVendorPart>();
        }

        public string VendorCd { get; set; }
        public string ActiveInd { get; set; }
        public string VendorNm { get; set; }
        public string VendorTypeCd { get; set; }
        public long? OracleVendorCd { get; set; }
        public int? SdiXrefNo { get; set; }
        public string PoPrefixCd { get; set; }
        public string VendorCntryCd { get; set; }
        public string TempObsAllowInd { get; set; }
        public string LamRejAllowInd { get; set; }
        public string CashDiscInd { get; set; }
        public string ChainDiscInd { get; set; }
        public string OrdTypeCd { get; set; }
        public string SalesRepNm { get; set; }
        public string SalesRepPhoneNo { get; set; }
        public string SalesRepCellPhoneNo { get; set; }
        public string CmntCd { get; set; }
        public string VendDiscPctInd { get; set; }
        public string VendCurrencyCd { get; set; }
        public int? LastGeneratedPoNo { get; set; }
        public DateTime? LastGeneratedPoDt { get; set; }
        public int? LastManualPoNo { get; set; }
        public DateTime? LastManualPoDt { get; set; }
        public string CaVendorDirectInd { get; set; }
        public string MasterVendorCd { get; set; }
        public string SupplyGlassInd { get; set; }
        public string SupplySundryInd { get; set; }
        public string SupplyOemInd { get; set; }
        public long? DirectShipOracleVendorCd { get; set; }
        public DateTime? InsertDt { get; set; }
        public string UserIdNo { get; set; }
        public DateTime? UpdateDt { get; set; }
        public string UpdateUserIdNo { get; set; }
        public string EncapInd { get; set; }
        public string Addr1 { get; set; }
        public string Addr2 { get; set; }
        public string CityNm { get; set; }
        public string StateCd { get; set; }
        public string ProvinceCd { get; set; }
        public string ZipCd { get; set; }
        public long? PhoneNo { get; set; }
        public long? FaxPhoneNo { get; set; }
        public DateTime? InactiveDt { get; set; }
        public string InforBpNo { get; set; }
        public string DirectShipInforBpNo { get; set; }
        public string InforAddrNo { get; set; }
        public decimal? PurchasePriceMarkupPct { get; set; }
        public long? SupplierSiteId { get; set; }
        public string OldInforBpNo { get; set; }

        //public virtual ICollection<TlPoHeader> TlPoHeaders { get; set; }
        public virtual ICollection<TlVendorPart> TlVendorParts { get; set; }
    }
}
