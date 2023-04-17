namespace Lkq.ViewModel.PGWTruckload
{
    public class NagsPrefixViewModel
    {
        public string NagsPrefixCd { get { return _nagsPrefixCd?.ToUpper(); } set { _nagsPrefixCd = value?.ToUpper(); } }
        private string _nagsPrefixCd;
        /// <summary>
        /// 
        /// </summary>
        public string NagsPrefixDesc { get { return _nagsPrefixDesc?.ToUpper(); } set { _nagsPrefixDesc = value?.ToUpper(); } }
        private string _nagsPrefixDesc;

        public string ActiveInd { get { return _activeInd?.ToUpper(); } set { _activeInd = value?.ToUpper(); } }
        private string _activeInd;
    }
}
