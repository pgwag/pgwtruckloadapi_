using System.Text.Json.Serialization;

namespace Lkq.ViewModel.PGWTruckload
{
    public class CustomerSummaryItem
    {
        private string _name;
        public string Name { get { return _name?.ToUpper(); } set { _name = value?.ToUpper(); } }
        private string _city;
        public string City { get { return _city?.ToUpper(); } set { _city = value?.ToUpper(); } }
        private string _address;
        public string Address { get { return _address?.ToUpper(); } set { _address = value?.ToUpper(); } }
        public long Number { get; set; }
        private string _customerType;
        public string CustomerType { get { return _customerType?.ToUpper(); } set { _customerType = value?.ToUpper(); } }
        private string _sicCode;
        public string SICCode { get { return _sicCode?.ToUpper(); } set { _sicCode = value?.ToUpper(); } }
        public int? OpenOrderCount { get; set; }
        public int? ClosedOrderCount { get; set; }
        private string _keyword;
        public string Keyword { get { return _keyword?.ToUpper(); } set { _keyword = value?.ToUpper(); } }
        private string _abbr;
        public string Abbr { get { return _abbr?.ToUpper(); } set { _abbr = value?.ToUpper(); } }
        private string _activeInd;
        [JsonPropertyName("isActive")]
        public string ActiveInd { get { return _activeInd?.ToUpper(); } set { _activeInd = value?.ToUpper(); } }

        public CustomerSummaryItem()
        {
            Name = null;
            City = null;
            Address = null;
            Number = 0;
            CustomerType = null;
            SICCode = null;
            OpenOrderCount = null;
            ClosedOrderCount = null;
            Keyword = null;
        }
    }
}
