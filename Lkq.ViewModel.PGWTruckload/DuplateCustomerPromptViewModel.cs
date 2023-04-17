namespace Lkq.ViewModel.PGWTruckload
{
    public class DuplateCustomerPromptViewModel
    {
        private string _suggestedKeyword;
        public string SuggestedKeyword { get { return _suggestedKeyword?.ToUpper(); } set { _suggestedKeyword = value?.ToUpper(); } }
        public bool isValidKeyword { get; set; }
    }
}
