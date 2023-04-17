namespace Lkq.ViewModel.PGWTruckload
{
    public class BreakOrderSequenceViewModel
    {
        public int SequenceCD { get; set; }
        private string _sequenceDesc;
        public string SequenceDesc { get { return _sequenceDesc?.ToUpper(); } set { _sequenceDesc = value?.ToUpper(); } }
    }
}
