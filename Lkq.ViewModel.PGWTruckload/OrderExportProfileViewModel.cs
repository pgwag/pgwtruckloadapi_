namespace Lkq.ViewModel.PGWTruckload
{
    public class OrderExportProfileViewModel
    {
        public string OrderNo { get; set; }
        public long? ShipToNo { get; set; }
        public long CustNo { get; set; }


        public string ExportShipToCityNm { get { return _ExportShipToCityNm?.ToUpper(); } set { _ExportShipToCityNm = value?.ToUpper(); } }
        public string ExportShipToStateCd { get { return _ExportShipToStateCd?.ToUpper(); } set { _ExportShipToStateCd = value?.ToUpper(); } }
        public string ExportShipToCountryCd { get { return _ExportShipToCountryCd?.ToUpper(); } set { _ExportShipToCountryCd = value?.ToUpper(); } }
        public string ExportShipToCountryNm { get { return _ExportShipToCountryNm?.ToUpper(); } set { _ExportShipToCountryNm = value?.ToUpper(); } }


        public string StateName { get { return _stateName?.ToUpper(); } set { _stateName = value?.ToUpper(); } }

        public string ContainerType { get { return _ContainerType?.ToUpper(); } set { _ContainerType = value?.ToUpper(); } }
        public string FreightPayment { get { return _FreightPayment?.ToUpper(); } set { _FreightPayment = value?.ToUpper(); } }
        public string IntIncoterm { get { return _IntIncoterm?.ToUpper(); } set { _IntIncoterm = value?.ToUpper(); } }
        public string IntIncotermDescription { get { return _IntIncotermDescription?.ToUpper(); } set { _IntIncotermDescription = value?.ToUpper(); } }
        public string FinalIncoterm { get { return _FinalIncoterm?.ToUpper(); } set { _FinalIncoterm = value?.ToUpper(); } }
        public string FinalIncotermDescription { get { return _FinalIncotermDescription?.ToUpper(); } set { _FinalIncotermDescription = value?.ToUpper(); } }
        public string SoldToCountry { get { return _SoldToCountry?.ToUpper(); } set { _SoldToCountry = value?.ToUpper(); } }
        public string SoldToState { get { return _SoldToState?.ToUpper(); } set { _SoldToState = value?.ToUpper(); } }
        public string SoldToCity { get { return _SoldToCity?.ToUpper(); } set { _SoldToCity = value?.ToUpper(); } }
        public string SoldToZip { get { return _SoldToZip?.ToUpper(); } set { _SoldToZip = value?.ToUpper(); } }
        public string SoldToTelephoneNumber { get { return _SoldToTelephoneNumber?.ToUpper(); } set { _SoldToTelephoneNumber = value?.ToUpper(); } }
        public string SoldToFaxNumber { get { return _SoldToFaxNumber?.ToUpper(); } set { _SoldToFaxNumber = value?.ToUpper(); } }
        public string SoldToEmail { get { return _SoldToEmail?.ToUpper(); } set { _SoldToEmail = value?.ToUpper(); } }
        public string SoldToAddress1 { get { return _SoldToAddress1?.ToUpper(); } set { _SoldToAddress1 = value?.ToUpper(); } }
        public string SoldToAddress2 { get { return _SoldToAddress2?.ToUpper(); } set { _SoldToAddress2 = value?.ToUpper(); } }
        public string ConsigneeCountry { get { return _ConsigneeCountry?.ToUpper(); } set { _ConsigneeCountry = value?.ToUpper(); } }
        public string ConsigneeState { get { return _ConsigneeState?.ToUpper(); } set { _ConsigneeState = value?.ToUpper(); } }
        public string ConsigneeCity { get { return _ConsigneeCity?.ToUpper(); } set { _ConsigneeCity = value?.ToUpper(); } }
        public string ConsigneeZip { get { return _ConsigneeZip?.ToUpper(); } set { _ConsigneeZip = value?.ToUpper(); } }
        public string ConsigneeTelephoneNumber { get { return _ConsigneeTelephoneNumber?.ToUpper(); } set { _ConsigneeTelephoneNumber = value?.ToUpper(); } }
        public string ConsigneeFaxNumber { get { return _ConsigneeFaxNumber?.ToUpper(); } set { _ConsigneeFaxNumber = value?.ToUpper(); } }
        public string ConsigneeEmail { get { return _ConsigneeEmail?.ToUpper(); } set { _ConsigneeEmail = value?.ToUpper(); } }
        public string ConsigneeAddress1 { get { return _ConsigneeAddress1?.ToUpper(); } set { _ConsigneeAddress1 = value?.ToUpper(); } }
        public string ConsigneeAddress2 { get { return _ConsigneeAddress2?.ToUpper(); } set { _ConsigneeAddress2 = value?.ToUpper(); } }
        public string NotifyFirstCountry { get { return _NotifyFirstCountry?.ToUpper(); } set { _NotifyFirstCountry = value?.ToUpper(); } }
        public string NotifyFirstState { get { return _NotifyFirstState?.ToUpper(); } set { _NotifyFirstState = value?.ToUpper(); } }
        public string NotifyFirstCity { get { return _NotifyFirstCity?.ToUpper(); } set { _NotifyFirstCity = value?.ToUpper(); } }
        public string NotifyFirstZip { get { return _NotifyFirstZip?.ToUpper(); } set { _NotifyFirstZip = value?.ToUpper(); } }
        public string NotifyFirstTelephoneNumber { get { return _NotifyFirstTelephoneNumber?.ToUpper(); } set { _NotifyFirstTelephoneNumber = value?.ToUpper(); } }
        public string NotifyFirstFaxNumber { get { return _NotifyFirstFaxNumber?.ToUpper(); } set { _NotifyFirstFaxNumber = value?.ToUpper(); } }
        public string NotifyFirstEmail { get { return _NotifyFirstEmail?.ToUpper(); } set { _NotifyFirstEmail = value?.ToUpper(); } }
        public string NotifyFirstAddress1 { get { return _NotifyFirstAddress1?.ToUpper(); } set { _NotifyFirstAddress1 = value?.ToUpper(); } }
        public string NotifyFirstAddress2 { get { return _NotifyFirstAddress2?.ToUpper(); } set { _NotifyFirstAddress2 = value?.ToUpper(); } }
        public string NotifySecondCountry { get { return _NotifySecondCountry?.ToUpper(); } set { _NotifySecondCountry = value?.ToUpper(); } }
        public string NotifySecondState { get { return _NotifySecondState?.ToUpper(); } set { _NotifySecondState = value?.ToUpper(); } }
        public string NotifySecondCity { get { return _NotifySecondCity?.ToUpper(); } set { _NotifySecondCity = value?.ToUpper(); } }
        public string NotifySecondZip { get { return _NotifySecondZip?.ToUpper(); } set { _NotifySecondZip = value?.ToUpper(); } }
        public string NotifySecondTelephoneNumber { get { return _NotifySecondTelephoneNumber?.ToUpper(); } set { _NotifySecondTelephoneNumber = value?.ToUpper(); } }
        public string NotifySecondFaxNumber { get { return _NotifySecondFaxNumber?.ToUpper(); } set { _NotifySecondFaxNumber = value?.ToUpper(); } }
        public string NotifySecondEmail { get { return _NotifySecondEmail?.ToUpper(); } set { _NotifySecondEmail = value?.ToUpper(); } }
        public string NotifySecondAddress1 { get { return _NotifySecondAddress1?.ToUpper(); } set { _NotifySecondAddress1 = value?.ToUpper(); } }
        public string NotifySecondAddress2 { get { return _NotifySecondAddress2?.ToUpper(); } set { _NotifySecondAddress2 = value?.ToUpper(); } }
        public string ShippingContainerMarking1 { get { return _ShippingContainerMarking1?.ToUpper(); } set { _ShippingContainerMarking1 = value?.ToUpper(); } }
        public string ShippingContainerMarking2 { get { return _ShippingContainerMarking2?.ToUpper(); } set { _ShippingContainerMarking2 = value?.ToUpper(); } }
        public string ShippingContainerMarking3 { get { return _ShippingContainerMarking3?.ToUpper(); } set { _ShippingContainerMarking3 = value?.ToUpper(); } }
        public string ShippingContainerMarking4 { get { return _ShippingContainerMarking4?.ToUpper(); } set { _ShippingContainerMarking4 = value?.ToUpper(); } }
        public string ShippingContainerMarking5 { get { return _ShippingContainerMarking5?.ToUpper(); } set { _ShippingContainerMarking5 = value?.ToUpper(); } }

        public string InvoiceSpclCmnts { get { return _invoiceSpclCmnts?.ToUpper(); } set { _invoiceSpclCmnts = value?.ToUpper(); } }

        private string _ExportShipToCityNm;
        private string _ExportShipToStateCd;
        private string _ExportShipToCountryCd;
        private string _ExportShipToCountryNm;
        private string _stateName;

        private string _ContainerType;
        private string _FreightPayment;
        private string _IntIncoterm;
        private string _IntIncotermDescription;
        private string _FinalIncoterm;
        private string _FinalIncotermDescription;
        private string _SoldToCountry;
        private string _SoldToState;
        private string _SoldToCity;
        private string _SoldToZip;
        private string _SoldToTelephoneNumber;
        private string _SoldToFaxNumber;
        private string _SoldToEmail;
        private string _SoldToAddress1;
        private string _SoldToAddress2;
        private string _ConsigneeCountry;
        private string _ConsigneeState;
        private string _ConsigneeCity;
        private string _ConsigneeZip;
        private string _ConsigneeTelephoneNumber;
        private string _ConsigneeFaxNumber;
        private string _ConsigneeEmail;
        private string _ConsigneeAddress1;
        private string _ConsigneeAddress2;
        private string _NotifyFirstCountry;
        private string _NotifyFirstState;
        private string _NotifyFirstCity;
        private string _NotifyFirstZip;
        private string _NotifyFirstTelephoneNumber;
        private string _NotifyFirstFaxNumber;
        private string _NotifyFirstEmail;
        private string _NotifyFirstAddress1;
        private string _NotifyFirstAddress2;
        private string _NotifySecondCountry;
        private string _NotifySecondState;
        private string _NotifySecondCity;
        private string _NotifySecondZip;
        private string _NotifySecondTelephoneNumber;
        private string _NotifySecondFaxNumber;
        private string _NotifySecondEmail;
        private string _NotifySecondAddress1;
        private string _NotifySecondAddress2;
        private string _ShippingContainerMarking1;
        private string _ShippingContainerMarking2;
        private string _ShippingContainerMarking3;
        private string _ShippingContainerMarking4;
        private string _ShippingContainerMarking5;
        private string _invoiceSpclCmnts;



    }
}
