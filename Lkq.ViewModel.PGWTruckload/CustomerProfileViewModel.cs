namespace Lkq.ViewModel.PGWTruckload
{
    public class CustomerProfileViewModel
    {

        public int? ArNo { get; set; }
        private string _csrinits;
        public string CsrInits { get { return _csrinits?.ToUpper(); } set { _csrinits = value?.ToUpper(); } }


        private string _countrynm;
        public string CountryNm { get { return _countrynm?.ToUpper(); } set { _countrynm = value?.ToUpper(); } }
        private string _countrycd;
        public string CountryCd { get { return _countrycd?.ToUpper(); } set { _countrycd = value?.ToUpper(); } }
        private string _cityNm;
        public string CityNm { get { return _cityNm?.ToUpper(); } set { _cityNm = value?.ToUpper(); } }
        private string _stateCd;
        public string StateCd { get { return _stateCd?.ToUpper(); } set { _stateCd = value?.ToUpper(); } }
        private string _stateName;
        public string StateName { get { return _stateName?.ToUpper(); } set { _stateName = value?.ToUpper(); } }
        private string _zipCd;
        public string ZipCd { get { return _zipCd?.ToUpper(); } set { _zipCd = value?.ToUpper(); } }
        private string _addr1;

        public string Addr1 { get { return _addr1?.ToUpper(); } set { _addr1 = value?.ToUpper(); } }
        private string _addr2;

        public string Addr2 { get { return _addr2?.ToUpper(); } set { _addr2 = value?.ToUpper(); } }
        private string _addr3;

        public string Addr3 { get { return _addr3?.ToUpper(); } set { _addr3 = value?.ToUpper(); } }
        private string _contact;

        public string Contact { get { return _contact?.ToUpper(); } set { _contact = value?.ToUpper(); } }
        private string _contactType;
        public string ContactType { get { return _contactType?.ToUpper(); } set { _contactType = value?.ToUpper(); } }

        public long? PhoneNo { get; set; }

        //Primary Contact Details  
        private string _primaryContact;
        public string primaryContact { get { return _primaryContact?.ToUpper(); } set { _primaryContact = value?.ToUpper(); } }  // This refers to Phone no in the UI

        private string _inforBpNo;
        public string InforBpNo { get { return _inforBpNo?.ToUpper(); } set { _inforBpNo = value?.ToUpper(); } }  // This refers to Phone no in the UI

        private string _inforAddrNo;
        public string InforAddrNo { get { return _inforAddrNo?.ToUpper(); } set { _inforAddrNo = value?.ToUpper(); } }

        public long? FaxPhoneNo { get; set; }

        public long? IntlPhoneNo { get; set; }
        private string _emailAddr;
        public string EmailAddr { get { return _emailAddr?.ToUpper(); } set { _emailAddr = value?.ToUpper(); } }
        public long? IntlFax { get; set; }

        // Alternate Contact Details 
        //Primary Contact Details  
        private string _alternateContact;
        public string alternateContact { get { return _alternateContact?.ToUpper(); } set { _alternateContact = value?.ToUpper(); } }  // This refers to Phone no in the UI
        private string _additionalInforBPno;

        public string AddtionalInforBpNo { get { return _additionalInforBPno?.ToUpper(); } set { _additionalInforBPno = value?.ToUpper(); } }  // This refers to Phone no in the UI

        public long? AddtionalFaxPhoneNo { get; set; }

        public long? AddtionalIntlPhoneNo { get; set; }
        public long? AddtionalPhoneNo { get; set; }
        private string _additionalEmailAddr;
        public string AddtionalEmailAddr { get { return _additionalEmailAddr?.ToUpper(); } set { _additionalEmailAddr = value?.ToUpper(); } }

        public long? AddtionalIntlFax { get; set; }
        public long? AddtionalFax { get; set; }
        private string _areaCd;
        public string AreaCd { get { return _areaCd?.ToUpper(); } set { _areaCd = value?.ToUpper(); } }
        private string _regionCd;
        public string RegionCd { get { return _regionCd?.ToUpper(); } set { _regionCd = value?.ToUpper(); } }
        private string _invoiceCd;
        public string InvoiceCd { get { return _invoiceCd?.ToUpper(); } set { _invoiceCd = value?.ToUpper(); } }
        private string _locNo;
        public string LocNo { get { return _locNo?.ToUpper(); } set { _locNo = value?.ToUpper(); } }
        private string _argGeoZone;
        public string ArgGeoZone { get { return _argGeoZone?.ToUpper(); } set { _argGeoZone = value?.ToUpper(); } }
        private string _argGeoArea;
        public string ArgGeoArea { get { return _argGeoArea?.ToUpper(); } set { _argGeoArea = value?.ToUpper(); } }
        private string _invoiceFormatCd;
        public string InvoiceFormatCd { get { return _invoiceFormatCd?.ToUpper(); } set { _invoiceFormatCd = value?.ToUpper(); } }
        private string _branchgeoArea;
        public string BranchGeoArea { get { return _branchgeoArea?.ToUpper(); } set { _branchgeoArea = value?.ToUpper(); } }
        private string _creditRatingCd;
        public string CreditRatingCd { get { return _creditRatingCd?.ToUpper(); } set { _creditRatingCd = value?.ToUpper(); } }
        private string _creditMgrName;
        public string CreditMgrNm { get { return _creditMgrName?.ToUpper(); } set { _creditMgrName = value?.ToUpper(); } }
        private string _billingTerms;
        public string BillingTerms { get { return _billingTerms?.ToUpper(); } set { _billingTerms = value?.ToUpper(); } }
        public decimal?  CreditLimit { get; set; }
        private string _topsCode;
        public string TopsCodes { get { return _topsCode?.ToUpper(); } set { _topsCode = value?.ToUpper(); } }

        //Export Details
        private string _containerType;
        public string ContainerType { get { return _containerType?.ToUpper(); } set { _containerType = value?.ToUpper(); } }
        private string _freightPayment;
        public string FreightPayment { get { return _freightPayment?.ToUpper(); } set { _freightPayment = value?.ToUpper(); } }
        private string _intIncoTerm;
        public string IntIncoterm { get { return _intIncoTerm?.ToUpper(); } set { _intIncoTerm = value?.ToUpper(); } }
        private string _intIncotermDesc;
        public string IntIncotermDescription { get { return _intIncotermDesc?.ToUpper(); } set { _intIncotermDesc = value?.ToUpper(); } }
        private string _finalIncoTerm;
        public string FinalIncoterm { get { return _finalIncoTerm?.ToUpper(); } set { _finalIncoTerm = value?.ToUpper(); } }
        private string _finalIncotermDesc;
        public string FinalIncotermDescription { get { return _finalIncotermDesc?.ToUpper(); } set { _finalIncotermDesc = value?.ToUpper(); } }
        private string _soldToCountry;
        public string SoldToCountry { get { return _soldToCountry?.ToUpper(); } set { _soldToCountry = value?.ToUpper(); } }
        private string _soldToState;
        public string SoldToState { get { return _soldToState?.ToUpper(); } set { _soldToState = value?.ToUpper(); } }
        private string _soldToCity;
        public string SoldToCity { get { return _soldToCity?.ToUpper(); } set { _soldToCity = value?.ToUpper(); } }
        private string _soldToZip;
        public string SoldToZip { get { return _soldToZip?.ToUpper(); } set { _soldToZip = value?.ToUpper(); } }
        private string _soldTOTelephoneNumber;
        public string SoldToTelephoneNumber { get { return _soldTOTelephoneNumber?.ToUpper(); } set { _soldTOTelephoneNumber = value?.ToUpper(); } }
        private string _soldToFaxNo;
        public string SoldToFaxNumber { get { return _soldToFaxNo?.ToUpper(); } set { _soldToFaxNo = value?.ToUpper(); } }
        private string _soldTOEmail;
        public string SoldToEmail { get { return _soldTOEmail?.ToUpper(); } set { _soldTOEmail = value?.ToUpper(); } }
        private string _consigneeCountryl;
        public string ConsigneeCountry { get { return _consigneeCountryl?.ToUpper(); } set { _consigneeCountryl = value?.ToUpper(); } }
        private string _consigneestate;
        public string ConsigneeState { get { return _consigneestate?.ToUpper(); } set { _consigneestate = value?.ToUpper(); } }
        private string _consigneecity;
        public string ConsigneeCity { get { return _consigneecity?.ToUpper(); } set { _consigneecity = value?.ToUpper(); } }
        private string _consigneezip;
        public string ConsigneeZip { get { return _consigneezip?.ToUpper(); } set { _consigneezip = value?.ToUpper(); } }
        private string _consigneetelephonenumber;
        public string ConsigneeTelephoneNumber { get { return _consigneetelephonenumber?.ToUpper(); } set { _consigneetelephonenumber = value?.ToUpper(); } }
        private string _consigneefaxnumber;
        public string ConsigneeFaxNumber { get { return _consigneefaxnumber?.ToUpper(); } set { _consigneefaxnumber = value?.ToUpper(); } }
        private string _consigneeemail;
        public string ConsigneeEmail { get { return _consigneeemail?.ToUpper(); } set { _consigneeemail = value?.ToUpper(); } }
        private string _notifyfirstcountry;
        public string NotifyFirstCountry { get { return _notifyfirstcountry?.ToUpper(); } set { _notifyfirstcountry = value?.ToUpper(); } }
        private string _notifyfirststate;
        public string NotifyFirstState { get { return _notifyfirststate?.ToUpper(); } set { _notifyfirststate = value?.ToUpper(); } }
        private string _notifyfirstcity;
        public string NotifyFirstCity { get { return _notifyfirstcity?.ToUpper(); } set { _notifyfirstcity = value?.ToUpper(); } }
        private string _notifyfirstzip;
        public string NotifyFirstZip { get { return _notifyfirstzip?.ToUpper(); } set { _notifyfirstzip = value?.ToUpper(); } }
        private string _notifyfirsttelephonenumber;
        public string NotifyFirstTelephoneNumber { get { return _notifyfirsttelephonenumber?.ToUpper(); } set { _notifyfirsttelephonenumber = value?.ToUpper(); } }
        private string _notifyfirstfaxnumber;
        public string NotifyFirstFaxNumber { get { return _notifyfirstfaxnumber?.ToUpper(); } set { _notifyfirstfaxnumber = value?.ToUpper(); } }
        private string _notifyfirstemail;
        public string NotifyFirstEmail { get { return _notifyfirstemail?.ToUpper(); } set { _notifyfirstemail = value?.ToUpper(); } }
        private string _notifysecondcountry;
        public string NotifySecondCountry { get { return _notifysecondcountry?.ToUpper(); } set { _notifysecondcountry = value?.ToUpper(); } }
        private string _notifysecondstate;
        public string NotifySecondState { get { return _notifysecondstate?.ToUpper(); } set { _notifysecondstate = value?.ToUpper(); } }
        private string _notifysecondcity;
        public string NotifySecondCity { get { return _notifysecondcity?.ToUpper(); } set { _notifysecondcity = value?.ToUpper(); } }
        private string _notifysecondzip;
        public string NotifySecondZip { get { return _notifysecondzip?.ToUpper(); } set { _notifysecondzip = value?.ToUpper(); } }
        private string _notifysecondtelephonenumber;
        public string NotifySecondTelephoneNumber { get { return _notifysecondtelephonenumber?.ToUpper(); } set { _notifysecondtelephonenumber = value?.ToUpper(); } }
        private string _notifysecondfaxnumber;
        public string NotifySecondFaxNumber { get { return _notifysecondfaxnumber?.ToUpper(); } set { _notifysecondfaxnumber = value?.ToUpper(); } }
        private string _notifysecondemail;
        public string NotifySecondEmail { get { return _notifysecondemail?.ToUpper(); } set { _notifysecondemail = value?.ToUpper(); } }
        private string _shippingcontainermarking1;
        public string ShippingContainerMarking1 { get { return _shippingcontainermarking1?.ToUpper(); } set { _shippingcontainermarking1 = value?.ToUpper(); } }
        private string _shippingcontainermarking2;
        public string ShippingContainerMarking2 { get { return _shippingcontainermarking2?.ToUpper(); } set { _shippingcontainermarking2 = value?.ToUpper(); } }
        private string _shippingcontainermarking3;
        public string ShippingContainerMarking3 { get { return _shippingcontainermarking3?.ToUpper(); } set { _shippingcontainermarking3 = value?.ToUpper(); } }
        private string _shippingcontainermarking4;
        public string ShippingContainerMarking4 { get { return _shippingcontainermarking4?.ToUpper(); } set { _shippingcontainermarking4 = value?.ToUpper(); } }
        private string _shippingcontainermarking5;
        public string ShippingContainerMarking5 { get { return _shippingcontainermarking5?.ToUpper(); } set { _shippingcontainermarking5 = value?.ToUpper(); } }
        private string _consigneeaddress1;
        public string ConsigneeAddress1 { get { return _consigneeaddress1?.ToUpper(); } set { _consigneeaddress1 = value?.ToUpper(); } }
        private string _consigneeAddress2;
        public string ConsigneeAddress2 { get { return _consigneeAddress2?.ToUpper(); } set { _consigneeAddress2 = value?.ToUpper(); } }
        private string _notifyFirstAddress1;
        public string NotifyFirstAddress1 { get { return _notifyFirstAddress1?.ToUpper(); } set { _notifyFirstAddress1 = value?.ToUpper(); } }
        private string _notifyFirstAddress2;
        public string NotifyFirstAddress2 { get { return _notifyFirstAddress2?.ToUpper(); } set { _notifyFirstAddress2 = value?.ToUpper(); } }
        private string _notifySecondAddress1;
        public string NotifySecondAddress1 { get { return _notifySecondAddress1?.ToUpper(); } set { _notifySecondAddress1 = value?.ToUpper(); } }
        private string _notifySecondAddress2;
        public string NotifySecondAddress2 { get { return _notifySecondAddress2?.ToUpper(); } set { _notifySecondAddress2 = value?.ToUpper(); } }
        private string _soldToAddress1;
        public string SoldToAddress1 { get { return _soldToAddress1?.ToUpper(); } set { _soldToAddress1 = value?.ToUpper(); } }
        private string _soldToAddress2;
        public string SoldToAddress2 { get { return _soldToAddress2?.ToUpper(); } set { _soldToAddress2 = value?.ToUpper(); } }
        public int? AddressType { get; set; }
        //public string Country { get; set; }    
        private string _expCountry;
        public string ExpCountry { get { return _expCountry?.ToUpper(); } set { _expCountry = value?.ToUpper(); } }
        public int? PrimaryLocNo { get; set; }
        //public string State { get; set; }        
        //public string City { get; set; }        
        //public string Zip { get; set; }
        //public string TelephoneNumber { get; set; }
        //public string FaxNumber { get; set; }


    }
}
