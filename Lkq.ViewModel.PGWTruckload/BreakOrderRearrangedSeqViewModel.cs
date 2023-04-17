namespace Lkq.ViewModel.PGWTruckload
{
    public class BreakOrderRearrangedSeqViewModel
    {
        public int SequenceId { get; set; }
        public string OrderNo { get; set; }
        private string _category;
        public string Category { get { return _category?.ToUpper(); } set { _category = value?.ToUpper(); } }
        public int? BreakOrderSequence { get; set; }
    }
}
