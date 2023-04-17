namespace Lkq.ViewModel.PGWTruckload
{
    public class SalesPersonViewModel
    {
        public string salesPersonName { get { return _salesPersonName?.ToUpper(); } set { _salesPersonName = value?.ToUpper(); } }
        private string _salesPersonName;
        public int salesPersonCd { get; set; }
    }
}
