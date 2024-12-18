using System;

namespace Lkq.ViewModel.PGWTruckload
{
    public class PackersSettingViewModel
    {
        public string PalletCategory { get { return _palletCategory?.ToUpper(); } set { _palletCategory = value?.ToUpper(); } }
        private string _palletCategory;
        public string ProductivityFactor { get { return _productivityFactor?.ToUpper(); } set { _productivityFactor = value?.ToUpper(); } }
        private string _productivityFactor;
        public DateTime? RevisedFactor { get; set; }
        public int? LocNo { get; set; } 
    }
}