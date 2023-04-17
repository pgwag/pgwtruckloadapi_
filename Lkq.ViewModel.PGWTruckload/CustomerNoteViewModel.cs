using System;

namespace Lkq.ViewModel.PGWTruckload
{
    public class CustomerNoteViewModel
    {
        public decimal CustNoteId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long? CustNo { get; set; }

        public long? ShiptoNo { get; set; }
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
        private string _note;
        public string Note { get { return _note?.ToUpper(); } set { _note = value?.ToUpper(); } }

        /// <summary>
        /// 
        /// </summary>
        private string _dateInsertView;
        public string DateInsertView { get { return _dateInsertView?.ToUpper(); } set { _dateInsertView = value?.ToUpper(); } }
        private string? _noteType;
        public string? NoteType { get { return _noteType?.ToUpper(); } set { _noteType = value?.ToUpper(); } }

    }


}
