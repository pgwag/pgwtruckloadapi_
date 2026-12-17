using System.Collections.Generic;

namespace Lkq.ViewModel.PGWTruckload
{
    public class PartMasterResultSetViewModel
    {
        public string ArgPartNo { get { return _argPartNo?.ToUpper(); } set { _argPartNo = value?.ToUpper(); } }
        private string _argPartNo;
        public string PartDesc { get { return _PartDesc?.ToUpper(); } set { _PartDesc = value?.ToUpper(); } }
        private string _PartDesc;
        public string PriceRequired { get { return _priceRequired?.ToUpper(); } set { _priceRequired = value?.ToUpper(); } }
        private string _priceRequired;
        public int? OnhandQty { get; set; }
        public long? AvailableQty { get; set; }
        public List<string> OemParts { get; set; }
        public string OemPartNo { get; set; }
        public List<string> ArgParts { get; set; }
    }
}
