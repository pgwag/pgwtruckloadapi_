using System;
using System.Collections.Generic;


namespace Lkq.Models.PGWTruckload
{
    /// <summary>
    /// 
    /// </summary>
    public partial class TlCustomerNoteType
    {

        /// <summary>
        /// 
        /// </summary>
        public TlCustomerNoteType()
        {
            TlCustomerNotes = new HashSet<TlCustomerNotes>();
        }

        /// <summary>
        /// 
        /// </summary>
        public int NoteTypeId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string NoteType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string NoteTypeDesc { get; set; }

        public string UserId { get; set; }
        public string UpdateUserId { get; set; }
        public DateTime? InsertDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual ICollection<TlCustomerNotes> TlCustomerNotes { get; set; }


        ///// <summary>
        ///// /
        ///// </summary>
        //public TlCustomerNoteType()
        //{
        //    TlCustomerNotes = new HashSet<TlCustomerNote>();
        //    TlCustomerShiptoNotes = new HashSet<TlCustomerShiptoNote>();
        //}
        ///// <summary>
        ///// 
        ///// </summary>
        //public decimal CustNotesTypeId { get; set; }
        ///// <summary>
        ///// 
        ///// </summary>
        //public string NoteType { get; set; }
        ///// <summary>
        ///// 
        ///// </summary>
        //public string Description { get; set; }

        ///// <summary>
        ///// 
        ///// </summary>
        //public virtual ICollection<TlCustomerNote> TlCustomerNotes { get; set; }
        ///// <summary>
        ///// 
        ///// </summary>
        //public virtual ICollection<TlCustomerShiptoNote> TlCustomerShiptoNotes { get; set; }
    }
}
