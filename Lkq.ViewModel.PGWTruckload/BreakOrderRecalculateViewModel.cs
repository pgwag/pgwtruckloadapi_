using System.Collections.Generic;

namespace Lkq.ViewModel.PGWTruckload
{
    public class BreakOrderRecalculateViewModel
    {
        public List<BreakOrderEditViewModel> breakOrders { get; set; }
        public BreakOrderSeqPreviewViewModel objBreakOrderSeqPreviewViewModel { get; set; }
        public int maxCountToIterate { get; set; }
        private string _message;
        public string message { get { return _message?.ToUpper(); } set { _message = value?.ToUpper(); } }
    }
}
