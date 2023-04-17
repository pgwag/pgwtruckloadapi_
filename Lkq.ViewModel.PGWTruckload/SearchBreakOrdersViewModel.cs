using System.Text.Json.Serialization;

namespace Lkq.ViewModel.PGWTruckload
{
    public class SearchBreakOrdersViewModel
    {
        public string orderNo { get; set; }
        [JsonPropertyName("startDt")]
        public string startDt { get { return _startDt?.ToUpper(); } set { _startDt = value?.ToUpper(); } }
        private string _startDt;
        [JsonPropertyName("endDt")]
        public string endDt { get { return _endDt?.ToUpper(); } set { _endDt = value?.ToUpper(); } }
        private string _endDt;
    }
}
