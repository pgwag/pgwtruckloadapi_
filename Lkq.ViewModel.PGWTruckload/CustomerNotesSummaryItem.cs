using System;

namespace Lkq.ViewModel.PGWTruckload
{
    public class CustomerNotesSummaryItem
    {
        private string _note;
        public string? Note { get { return _note?.ToUpper(); } set { _note = value?.ToUpper(); } }
        private string _noteType;
        public string? NoteType { get { return _noteType?.ToUpper(); } set { _noteType = value?.ToUpper(); } }
        public DateTime? DateInsert { get; set; }

        /// <summary>
    }
}
