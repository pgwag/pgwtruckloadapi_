using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Lkq.ViewModel.PGWTruckload
{
    public class TransmitOrderFilterViewModel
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
        public string City { get { return _cityNm?.ToUpper(); } set { _cityNm = value?.ToUpper(); } }
        private string _cityNm;
        [JsonPropertyName("ScheduleTime")]
        public string Schedule_Time { get { return _ScheduleTime?.ToUpper(); } set { _ScheduleTime = value?.ToUpper(); } }
        private string _ScheduleTime;
        [JsonPropertyName("ScheduleDate")]
        public string Schedule_Dt { get { return _ScheduleDt?.ToUpper(); } set { _ScheduleDt = value?.ToUpper(); } }
        private string _ScheduleDt;
        [JsonPropertyName("LoadNumber")]
        public int? Load_No { get; set; }
        public string OrderStatus { get { return _orderStatusCd?.ToUpper(); } set { _orderStatusCd = value?.ToUpper(); } }
        private string _orderStatusCd;
        [MaxLength(5)]
        [JsonPropertyName("PadId")]
        public string Pad_Id { get { return _padId?.ToUpper(); } set { _padId = value?.ToUpper(); } }
        private string _padId;
        [JsonPropertyName("EstimatedPackers")]
        public decimal? Estimated_Packers { get; set; }
    }
}
