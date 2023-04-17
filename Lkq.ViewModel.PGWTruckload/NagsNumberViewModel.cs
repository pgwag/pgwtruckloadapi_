namespace Lkq.ViewModel.PGWTruckload
{
    public class NagsNumberViewModel
    {
        public string NagsNumber { get { return _nagsNumber?.ToUpper(); } set { _nagsNumber = value?.ToUpper(); } }
        private string _nagsNumber;
    }
}
