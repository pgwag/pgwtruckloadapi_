namespace Lkq.ViewModel.PGWTruckload
{
    public class RoutingViewModel
    {
        public int RoutingCD { get; set; }
        public string RoutingDesc { get { return _routingDesc?.ToUpper(); } set { _routingDesc = value?.ToUpper(); } }
        private string _routingDesc;
    }
}
