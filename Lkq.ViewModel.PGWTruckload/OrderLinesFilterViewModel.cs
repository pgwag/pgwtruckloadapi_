using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Lkq.ViewModel.PGWTruckload
{
    public class OrderLinesFilterViewModel
    {
        //[MinLength(3)]
        public string part_No { get { return _partNo?.ToUpper(); } set { _partNo = value?.ToUpper(); } }
        private string _partNo;
        public int? order_Qty { get; set; }
        public int? orig_Order_Qty { get; set; }
        public int? back_Order_Qty { get; set; }
        public string uom { get { return _uom?.ToUpper(); } set { _uom = value?.ToUpper(); } }
        private string _uom;
        public decimal? price { get; set; }
        public decimal? selling_price { get; set; }
        public string tradeMark { get { return _trademark?.ToUpper(); } set { _trademark = value?.ToUpper(); } }
        private string _trademark;
        [JsonPropertyName("Notes")]
        public string notes { get { return _notes?.ToUpper(); } set { _notes = value?.ToUpper(); } }
        private string _notes;
        //[MinLength(3)]
        public string program_Order_Id { get { return _programOrderId?.ToUpper(); } set { _programOrderId = value?.ToUpper(); } }
        private string _programOrderId;
        //[MinLength(3)]
        public string item_PO_NO { get { return _itemPoNo?.ToUpper(); } set { _itemPoNo = value?.ToUpper(); } }
        private string _itemPoNo;
        public short? ship_qty { get; set; }
        public string oem_Part_No { get { return _oem_Part_No?.ToUpper(); } set { _oem_Part_No = value?.ToUpper(); } }
        private string _oem_Part_No;
    }
}
