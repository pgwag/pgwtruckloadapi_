namespace Lkq.ViewModel.PGWTruckload
{
    public class HardWareViewModel
    {
        private string _hardwareCd;
        public string HardwareCd { get { return _hardwareCd?.ToUpper(); } set { _hardwareCd = value?.ToUpper(); } }
        /// <summary>
        /// 
        /// </summary>
        public string Hardware { get { return _hardware?.ToUpper(); } set { _hardware = value?.ToUpper(); } }
        private string _hardware;
    }
}
