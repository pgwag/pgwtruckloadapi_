namespace Lkq.ViewModel.PGWTruckload
{
    public class CustomerNotesTypeListViewModel
    {

        public int NoteTypeId { get; set; }
        private string _noteType;
        /// <summary>
        /// 
        /// </summary>
        public string NoteType { get { return _noteType?.ToUpper(); } set { _noteType = value?.ToUpper(); } }
        private string _noteTypeDesc;
        /// <summary>
        /// 
        /// </summary>
        public string NoteTypeDesc { get { return _noteTypeDesc?.ToUpper(); } set { _noteTypeDesc = value?.ToUpper(); } }

    }
}
