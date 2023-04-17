namespace Lkq.Utilities.PGWTruckload.Paging
{
    public class PagingMetadata
    {
        /// <summary>
        /// Total record count
        /// </summary>
        public int TotalCount { get; set; }
        /// <summary>
        /// Size of the page
        /// </summary>
        public int PageSize { get; set; }
        /// <summary>
        /// Current page to be taken
        /// </summary>
        public int CurrentPage { get; set; }
        /// <summary>
        /// Total no of pages
        /// </summary>
        public int TotalPages { get; set; }
        /// <summary>
        /// Has next page 
        /// </summary>
        public bool HasNext { get; set; }
        /// <summary>
        /// Has previous page
        /// </summary>
        public bool HasPrevious { get; set; }
    }
}
