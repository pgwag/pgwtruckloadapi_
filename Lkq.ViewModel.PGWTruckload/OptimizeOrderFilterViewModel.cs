using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Lkq.ViewModel.PGWTruckload
{
    public class OptimizeOrderFilterViewModel
    {
        [StringLength(6)]
        [JsonPropertyName("OrderNumber")]
        public string Order_No { get; set; }
        [MinLength(3)]
        [JsonPropertyName("CustomerName")]
        public string CustName { get { return _custName?.ToUpper(); } set { _custName = value?.ToUpper(); } }
        private string _custName;
        [MinLength(3)]
        [JsonPropertyName("City")]
        public string City { get { return _city?.ToUpper(); } set { _city = value?.ToUpper(); } }
        private string _city;
        [JsonPropertyName("DeliveryDate")]
        public string Delivery_Dt { get { return _deliveryDt?.ToUpper(); } set { _deliveryDt = value?.ToUpper(); } }
        private string _deliveryDt;
        [JsonPropertyName("ScheduleDate")]
        public string Schedule_Dt { get { return _scheduleDt?.ToUpper(); } set { _scheduleDt = value?.ToUpper(); } }
        private string _scheduleDt;
        [JsonPropertyName("Pallet")]
        public short? Pallet { get; set; }
        [JsonPropertyName("Weight")]
        public int? Weight { get; set; }
        [JsonPropertyName("Packers")]
        public decimal? Packers { get; set; }
        public string OrderStatus { get { return _orderStatus?.ToUpper(); } set { _orderStatus = value?.ToUpper(); } }
        private string _orderStatus;
        public string DueDt { get { return _dueDt?.ToUpper(); } set { _dueDt = value?.ToUpper(); } }
        private string _dueDt;
    }
}
