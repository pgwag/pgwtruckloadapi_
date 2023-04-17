using System;

namespace Lkq.Models.PGWTruckload
{
    public partial class TlCustomerShiptoNote
    {
        /// <summary>
        /// 
        /// </summary>
        public decimal CustShiptoNotesId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal ShipToNo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime DateInsert { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal CustNotesTypeId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string CustNotes { get; set; }
        /// <summary>
        /// 
        /// </summary>

        public virtual TlCustomerNoteType CustNotesType { get; set; }
    }
}
