namespace Lkq.ViewModel.PGWTruckload
{
    public class ReDirectTOPSCodeViewModel
    {
        public decimal TOPSCodeId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string TOPSCodeName { get { return _topsCodeName?.ToUpper(); } set { _topsCodeName = value?.ToUpper(); } }
        private string _topsCodeName;
    }
}
