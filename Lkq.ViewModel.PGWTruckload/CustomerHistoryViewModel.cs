using System.Text.Json.Serialization;

namespace Lkq.ViewModel.PGWTruckload
{
    public class CustomerHistoryViewModel
    {
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public bool? AllowSubstitutions { get; set; }
        private string _noPastDueCheck;
        public string NoPastDueCheck { get { return _noPastDueCheck?.ToUpper(); } set { _noPastDueCheck = value?.ToUpper(); } }
        public bool SLC { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public long? FaxNumber { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public bool? MandotoryNotes { get; set; }
        private string _keyword;
        public string Keyword { get { return _keyword?.ToUpper(); } set { _keyword = value?.ToUpper(); } }
    }
}
