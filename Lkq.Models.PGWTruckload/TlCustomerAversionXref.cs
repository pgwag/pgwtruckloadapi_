using System;


namespace Lkq.Models.PGWTruckload
{
    /// <summary>
    /// 
    /// </summary>
    public partial class TlCustomerAversionXref
    {
        /// <summary>
        /// 
        /// </summary>
        public int CustAversionXrefId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long CustAversionId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long? CustNo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long? ShipToNo { get; set; }
        public string UserId { get; set; }
        public string UpdateUserId { get; set; }
        public DateTime? InsertDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual TlCustomerAversion CustAversion { get; set; }
    }
}
