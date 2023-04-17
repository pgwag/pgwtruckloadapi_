using System.ComponentModel.DataAnnotations.Schema;

namespace Lkq.ViewModel.PGWTruckload
{
    public class AltHeaderViewModel
    {
        private string _orderTypeCd;
        public string OrderTypeCd { get { return _orderTypeCd?.ToUpper(); } set { _orderTypeCd = value?.ToUpper(); } }
        private string _orderSourCd;
        public string OrderSourceCd { get { return _orderSourCd?.ToUpper(); } set { _orderSourCd = value?.ToUpper(); } }
        private string _programId;
        public string ProgramId { get { return _programId?.ToUpper(); } set { _programId = value?.ToUpper(); } }
        private string _programOrderId;
        public string ProgramOrderId { get { return _programOrderId?.ToUpper(); } set { _programOrderId = value?.ToUpper(); } }
        public int? LeadTimeCd { get; set; }
        private string _leadTimeDesc;
        public string LeadTimeDsc { get { return _leadTimeDesc?.ToUpper(); } set { _leadTimeDesc = value?.ToUpper(); } }
        [NotMapped]
        public long? OtherARNo { get; set; }
        private string _customerType;
        public string CustomerType { get { return _customerType?.ToUpper(); } set { _customerType = value?.ToUpper(); } }
        private string _fullSteelRackInd;
        public string FullSteelRackInd { get { return _fullSteelRackInd?.ToUpper(); } set { _fullSteelRackInd = value?.ToUpper(); } }
    }
}
