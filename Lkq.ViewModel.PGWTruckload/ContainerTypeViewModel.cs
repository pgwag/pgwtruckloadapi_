namespace Lkq.ViewModel.PGWTruckload
{
    public class ContainerTypeViewModel
    {
        public int ContainerId { get; set; }
        private string _containerName;
        public string ContainerName { get { return _containerName?.ToUpper(); } set { _containerName = value?.ToUpper(); } }
    }
}