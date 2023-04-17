using System;
using System.Collections.Generic;
using System.Text;

namespace Lkq.Models.PGWTruckload
{
    public partial class TlCustOrderExportHist
    {

        public int ShipToNo { get; set; }
        public string OrderNo { get; set; }
        public string SoldToLine1 { get; set; }
        public string SoldToLine2 { get; set; }
        public string SoldToLine3 { get; set; }
        public string SoldToLine4 { get; set; }
        public string SoldToLine5 { get; set; }
        public string SoldToLine6 { get; set; }
        public string SoldToLine7 { get; set; }
        public string ConsigneeLine1 { get; set; }
        public string ConsigneeLine2 { get; set; }
        public string ConsigneeLine3 { get; set; }
        public string ConsigneeLine4 { get; set; }
        public string ConsigneeLine5 { get; set; }
        public string ConsigneeLine6 { get; set; }
        public string ConsigneeLine7 { get; set; }
        public string NotifyFirstLine1 { get; set; }
        public string NotifyFirstLine2 { get; set; }
        public string NotifyFirstLine3 { get; set; }
        public string NotifyFirstLine4 { get; set; }
        public string NotifyFirstLine5 { get; set; }
        public string NotifyFirstLine6 { get; set; }
        public string NotifyFirstLine7 { get; set; }
        public string NotifySecondLine1 { get; set; }
        public string NotifySecondLine2 { get; set; }
        public string NotifySecondLine3 { get; set; }
        public string NotifySecondLine4 { get; set; }
        public string NotifySecondLine5 { get; set; }
        public string NotifySecondLine6 { get; set; }
        public string NotifySecondLine7 { get; set; }
        public string ShippingContainer1 { get; set; }
        public string ShippingContainer2 { get; set; }
        public string ShippingContainer3 { get; set; }
        public string ShippingContainer4 { get; set; }
        public string ShippingContainer5 { get; set; }
        public string ExportShipToCityNm { get; set; }
        public string ExportShipToStateCd { get; set; }
        public string ExportShipToCountryCd { get; set; }
        public string ContainerType { get; set; }
        public string FreightPayment { get; set; }
        public string IntIncoterm { get; set; }
        public string IntIncotermDesc { get; set; }
        public string FinalIncoterm { get; set; }
        public string FinalIncotermDesc { get; set; }
        public string ConsigneeAddress1 { get; set; }
        public string ConsigneeAddress2 { get; set; }
        public string NotifyFirstAddress1 { get; set; }
        public string NotifyFirstAddress2 { get; set; }
        public string NotifySecondAddress1 { get; set; }
        public string NotifySecondAddress2 { get; set; }
        public string SoldToAddress1 { get; set; }
        public string SoldToAddress2 { get; set; }
        public string ActiveInd { get; set; }
        public string UserId { get; set; }
        public string UpdateUserId { get; set; }
        public DateTime? InsertDate { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
