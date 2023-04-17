using System;
using System.ComponentModel.DataAnnotations;

namespace Lkq.ViewModel.PGWTruckload
{
    class CreateNewOrderViewModel
    {
        public string OrderNo { get; set; }
        public DateTime? OrderDt { get; set; }
        private string _shipToCityNm;
        [Required]
        public string ShipToCityNm { get { return _shipToCityNm?.ToUpper(); } set { _shipToCityNm = value?.ToUpper(); } }
        private string _shipToStateCd;
        [Required]
        public string ShipToStateCd { get { return _shipToStateCd?.ToUpper(); } set { _shipToStateCd = value?.ToUpper(); } }
        private string _shipToCountryCd;
        [Required]
        public string ShipToCountryCd { get { return _shipToCountryCd?.ToUpper(); } set { _shipToCountryCd = value?.ToUpper(); } }
        private string _shipToZipCd;
        [Required]
        public string ShipToZipCd { get { return _shipToZipCd?.ToUpper(); } set { _shipToZipCd = value?.ToUpper(); } }
        private string _routingDesc;
        [Required]
        public string RoutingDesc { get { return _routingDesc?.ToUpper(); } set { _routingDesc = value?.ToUpper(); } }
        private string _orderStatusCd;
        [Required]
        public string OrderStatusCd { get { return _orderStatusCd?.ToUpper(); } set { _orderStatusCd = value?.ToUpper(); } }
        private string _custPoNo;
        [Required]
        public string CustPoNo { get { return _custPoNo?.ToUpper(); } set { _custPoNo = value?.ToUpper(); } }
        private string _priceTypeCd;
        [Required]
        public string PriceTypeCd { get { return _priceTypeCd?.ToUpper(); } set { _priceTypeCd = value?.ToUpper(); } }
        [Required]
        public decimal? TermsDiscPct { get; set; }
        public byte? AddOn1Cd { get; set; }
        public byte? AddOn2Cd { get; set; }
        public byte? AddOn3Cd { get; set; }
    }
}
