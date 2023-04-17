using System;

namespace Lkq.Models.PGWTruckload
{
    public partial class TlCustPriceProtect
    {
        public long CustNo { get; set; }
        public string TlBulletinNo { get; set; }
        public DateTime EffDt { get; set; }
        public DateTime? ProtectThruDt { get; set; }
        public DateTime? InsertDt { get; set; }
        public string UserIdNo { get; set; }
        public DateTime? UpdateDt { get; set; }
        public string UpdateUserIdNo { get; set; }

        public virtual TlCustomer CustNoNavigation { get; set; }
        //public virtual TlBulletin TlBulletinNoNavigation { get; set; }
    }
}
