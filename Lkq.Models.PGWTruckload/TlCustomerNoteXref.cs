using System;


namespace Lkq.Models.PGWTruckload
{
    /// <summary>
    /// 
    /// </summary>
    public partial class TlCustomerNoteXref
    {
        /// <summary>
        /// 
        /// </summary>
        public long CustNoteXrefId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int CustNoteId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long? CustNo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long? ShipToNo { get; set; }
        /// <summary>
        /// Record Insert user id
        /// </summary>
        public string UserId { get; set; }
        /// <summary>
        /// Record update user Id
        /// </summary>
        public string UpdateUserId { get; set; }
        /// <summary>
        /// Record insert date
        /// </summary>
        public DateTime? InsertDate { get; set; }
        /// <summary>
        /// Record updated date
        /// </summary>
        public DateTime? UpdateDate { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual TlCustomerNotes CustNote { get; set; }
    }
}
