using Lkq.Utilities.PGWTruckload.Paging;

namespace Lkq.ViewModel.PGWTruckload
{
    public class CustomerNoteSummary
    {
        public PagedList<CustomerNoteViewModel> NoteList { get; set; }
        public PagingMetadata pagingMetaData { get; set; }
    }


}
