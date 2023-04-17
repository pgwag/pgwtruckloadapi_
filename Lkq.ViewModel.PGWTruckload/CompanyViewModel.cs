namespace Lkq.ViewModel.PGWTruckload
{
    public class CompanyViewModel
    {
        public int CompanyId { get; set; }
        private string _companyName;
        public string CompanyName { get { return _companyName?.ToUpper(); } set { _companyName = value?.ToUpper(); } }
    }
}
