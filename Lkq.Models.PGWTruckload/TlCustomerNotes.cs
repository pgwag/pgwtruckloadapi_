using System;
using System.Collections.Generic;

namespace Lkq.Models.PGWTruckload
{
    /// <summary>
    /// 
    /// </summary>
    public partial class TlCustomerNotes
    {
        /// <summary>
        /// 
        /// </summary>
        public TlCustomerNotes()
        {
            TlCustomerNoteXrefs = new HashSet<TlCustomerNoteXref>();
        }
        /// <summary>
        /// 
        /// </summary>
        public int CustNoteId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime? DateInsert { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? NoteTypeId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Note { get; set; }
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
        public virtual TlCustomerNoteType NoteType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual ICollection<TlCustomerNoteXref> TlCustomerNoteXrefs { get; set; }

        ///// <summary>
        ///// 
        ///// </summary>
        //public decimal CustNotesId { get; set; }
        ///// <summary>
        ///// 
        ///// </summary>
        //public decimal CustNo { get; set; }
        ///// <summary>
        ///// 
        ///// </summary>
        //public DateTime DateInsert { get; set; }
        ///// <summary>
        ///// 
        ///// </summary>
        //public decimal CustNotesTypeId { get; set; }
        ///// <summary>
        ///// 
        ///// </summary>
        //public string CustNotes { get; set; }

        ///// <summary>
        ///// 
        ///// </summary>
        //public virtual TlCustomerNoteType CustNotesType { get; set; }
    }
}
