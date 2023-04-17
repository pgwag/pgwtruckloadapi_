using System;

namespace Lkq.ViewModel.PGWTruckload
{
    public class CustomerShiptoNoteViewModel
    {
        public decimal CustShiptoNotesId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long ShipToNo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime DateInsert { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal CustNotesTypeId { get; set; }
        private string _custNotes;
        /// <summary>
        /// 
        /// </summary>
        public string CustNotes { get { return _custNotes?.ToUpper(); } set { _custNotes = value?.ToUpper(); } }
        private string _custShiptoType;
        public string CustShiptoType { get { return _custShiptoType?.ToUpper(); } set { _custShiptoType = value?.ToUpper(); } }
    }
}
