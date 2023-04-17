namespace Lkq.ViewModel.PGWTruckload
{
    public class AddOnViewModel
    {
        public int AddOnCD { get; set; }
        private string _addOnDesc;
        public string AddOnDesc { get { return _addOnDesc?.ToUpper(); } set { _addOnDesc = value?.ToUpper(); } }
    }
}
