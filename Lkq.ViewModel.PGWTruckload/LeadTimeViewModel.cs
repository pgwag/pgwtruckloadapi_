namespace Lkq.ViewModel.PGWTruckload
{
    public class LeadTimeViewModel
    {
        public int LeadTimeCd { get; set; }
        public string LeadTime { get { return _leadTime?.ToUpper(); } set { _leadTime = value?.ToUpper(); } }
        private string _leadTime;
    }
}
