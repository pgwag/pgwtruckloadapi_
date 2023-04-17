namespace Lkq.ViewModel.PGWTruckload
{
    public class StateViewModel
    {
        public int StateId { get; set; }
        public string StateNm { get { return _stateName?.ToUpper(); } set { _stateName = value?.ToUpper(); } }
        private string _stateName;
        public string StateCode { get { return _stateCode?.ToUpper(); } set { _stateCode = value?.ToUpper(); } }
        private string _stateCode;
        public string CountryId { get { return _country?.ToUpper(); } set { _country = value?.ToUpper(); } }
        private string _country;
    }
}
