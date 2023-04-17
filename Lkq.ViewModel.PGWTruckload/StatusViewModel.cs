namespace Lkq.ViewModel.PGWTruckload
{
    public class StatusViewModel
    {
        public int StatusCD { get; set; }
        public string StatusDesc { get { return _statusDesc?.ToUpper(); } set { _statusDesc = value?.ToUpper(); } }
        private string _statusDesc;
    }
}
