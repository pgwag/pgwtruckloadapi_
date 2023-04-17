namespace Lkq.ViewModel.PGWTruckload
{
    public class SICCodeViewModel
    {
        public string SICName { get { return _sicName?.ToUpper(); } set { _sicName = value?.ToUpper(); } }
        private string _sicName;
        public int Id { get; set; }
    }
}
