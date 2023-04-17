using System;
using System.Collections.Generic;



namespace Lkq.Models.PGWTruckload
{
    /// <summary>
    /// 
    /// </summary>
    public partial class TlCustomerAversion
    {
        /// <summary>
        /// 
        /// </summary>
        public TlCustomerAversion()
        {
            TlCustomerAversionXrefs = new HashSet<TlCustomerAversionXref>();
        }
        /// <summary>
        /// 
        /// </summary>
        public long CustAversionId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        //public int? CustNo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string NagsPrefix { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string NagsNo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Color { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Hardware { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Trademark { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ActiveStatus { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Vendor { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string DotNumber { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string SundryMarket { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Notes { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MarketingBrand { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string PartType { get; set; }
        public string UserId { get; set; }
        public string UpdateUserId { get; set; }
        public DateTime? InsertDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public virtual ICollection<TlCustomerAversionXref> TlCustomerAversionXrefs { get; set; }
    }
}
