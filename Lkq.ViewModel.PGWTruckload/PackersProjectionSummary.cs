using Lkq.Utilities.PGWTruckload.Paging;

namespace Lkq.ViewModel.PGWTruckload
{
    public class PackersProjectionSummary
    {
        public PagedList<PackersProjectionViewModel> packersCalendardatalist { get; set; }
        public PagingMetadata pagingMetaData { get; set; }
    }
}