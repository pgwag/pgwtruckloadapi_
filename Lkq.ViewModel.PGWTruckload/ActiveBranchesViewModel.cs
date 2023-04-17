namespace Lkq.ViewModel.PGWTruckload
{
    public class ActiveBranchesViewModel
    {
        public long? LocNo { get; set; }
        private string _locName;
        public string LocName { get { return _locName?.ToUpper(); } set { _locName = value?.ToUpper(); } }
    }
}
