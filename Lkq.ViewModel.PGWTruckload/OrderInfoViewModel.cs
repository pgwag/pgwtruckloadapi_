namespace Lkq.ViewModel.PGWTruckload
{
    public class OrderInfoViewModel
    {
        public string OrderSourceCd { get { return _ordersourceCd?.ToUpper(); } set { _ordersourceCd = value?.ToUpper(); } }
        private string _ordersourceCd;
        public string TopsCode { get { return _topsCode?.ToUpper(); } set { _topsCode = value?.ToUpper(); } }
        private string _topsCode;
        public string CmntTypeCd { get { return _CmntTypeCd?.ToUpper(); } set { _CmntTypeCd = value?.ToUpper(); } }
        private string _CmntTypeCd;
        public string CmntText { get { return _cmntText?.ToUpper(); } set { _cmntText = value?.ToUpper(); } }
        private string _cmntText;
        private string _SoldToCustNm;
        public string SoldToCustNm { get { return _SoldToCustNm?.ToUpper(); } set { _SoldToCustNm = value?.ToUpper(); } }
        public string ShipToCustNm { get { return _shipTOCustName?.ToUpper(); } set { _shipTOCustName = value?.ToUpper(); } }
        private string _shipTOCustName;
    }
}
