using AutoMapper;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using Lkq.Models.PGWTruckload;
using Lkq.ViewModel.PGWTruckload;
using Lkq.ViewModel.PGWTruckload.Export;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Lkq.Core.PGWTruckload.MappingProfiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<TlCustomer, CustomerViewModel>()
                .ForMember(dest => dest.ServiceCharge, opt => opt.MapFrom(src => ReturnOneZero(src.ServiceCharge)))
                 .ForMember(dest => dest.InterchgInd, opt => opt.MapFrom(src => ReturnTrueFalse(src.InterchgInd)))
               .ForMember(dest => dest.AllowSubstitutions, opt => opt.MapFrom(src => ReturnTrueFalse(src.AllowSubstitutions)))
                .ForMember(dest => dest.AllowBackOrders, opt => opt.MapFrom(src => ReturnTrueFalse(src.AllowBackOrders)))
                 .ForMember(dest => dest.MandatoryNotes, opt => opt.MapFrom(src => ReturnOneZero(src.MandatoryNotes)))
                 .ForMember(dest => dest.PalletRounding, opt => opt.MapFrom(src => ReturnTrueFalse(src.PalletRounding)))
                  .ForMember(dest => dest.MandatoryPoNo, opt => opt.MapFrom(src => ReturnOneZero(src.MandatoryPoNo)))
                  .ForMember(dest => dest.Slc, opt => opt.MapFrom(src => ReturnTrueFalse(src.Slc)))
                   .ForMember(dest => dest.StatementFlag, opt => opt.MapFrom(src => ReturnOneZero(src.StatementFlag)))
                  .ForMember(dest => dest.PrintPriceAcknowledge, opt => opt.MapFrom(src => ReturnOneZero(src.PrintPriceAcknowledge)));

            CreateMap<TlAuditLogs, UserAuditViewModel>();
            CreateMap<UserAuditViewModel, TlAuditLogs>();
            CreateMap<TlRoles, RoleViewModel>();
            CreateMap<RoleViewModel, TlRoles>();

            CreateMap<TlUsers, UserDetailsViewModel>()
                .ForMember(dest => dest.csrInit, opt => opt.MapFrom(src => src.CSR_Inits));

            CreateMap<UserDetailsViewModel, TlUsers>()
                .ForMember(dest => dest.CSR_Inits, opt => opt.MapFrom(src => src.csrInit));
            CreateMap<TlPermission, PermissionViewModel>();
            CreateMap<PermissionViewModel, TlPermission>();

            CreateMap<TlCustomer, CustomerDetailsViewModel>()
                .ForMember(dest => dest.ServiceCharge, opt => opt.MapFrom(src => ReturnOneZero(src.ServiceCharge)))
                .ForMember(dest => dest.AllowBackOrders, opt => opt.MapFrom(src => ReturnTrueFalse(src.AllowBackOrders)))
                .ForMember(dest => dest.AllowSubstitutions, opt => opt.MapFrom(src => ReturnTrueFalse(src.AllowSubstitutions)))
                .ForMember(dest => dest.AllowBackOrders, opt => opt.MapFrom(src => ReturnTrueFalse(src.AllowBackOrders)))
                .ForMember(dest => dest.MandatoryNotes, opt => opt.MapFrom(src => ReturnOneZero(src.MandatoryNotes)))
                .ForMember(dest => dest.StatementFlag, opt => opt.MapFrom(src => ReturnOneZero(src.StatementFlag)))
                 .ForMember(dest => dest.MandotoryPONumbers, opt => opt.MapFrom(src => ReturnOneZero(src.MandatoryPoNo)));

            CreateMap<TlCustomerShipto, CustomerDetailsViewModel>()
                // .ForMember(dest => dest.ActiveInd, opt => opt.MapFrom(src => ReturnTrueFalse(src.ActiveInd)))
                .ForMember(dest => dest.AllowSubstitutions, opt => opt.MapFrom(src => ReturnTrueFalse(src.AllowSubstitutions)))
                .ForMember(dest => dest.AllowBackOrders, opt => opt.MapFrom(src => ReturnTrueFalse(src.AllowBackOrders)))
                .ForMember(dest => dest.ServiceCharge, opt => opt.MapFrom(src => ReturnTrueFalse(src.ServiceCharge)))
                .ForMember(dest => dest.MandatoryNotes, opt => opt.MapFrom(src => ReturnOneZero(src.MandatoryNotes)))
                .ForMember(dest => dest.MandotoryPONumbers, opt => opt.MapFrom(src => ReturnOneZero(src.MandatoryPoNo)))
                .ForMember(dest => dest.StatementFlag, opt => opt.MapFrom(src => ReturnOneZero(src.StatementFlag)))
            .ForMember(dest => dest.PrintPriceOnAck, opt => opt.MapFrom(src => ReturnOneZero(src.PrintPriceAcknowledge)));

            CreateMap<TlCustomerShipto, SparesViewModel>();
            CreateMap<TlCustomer, CustomerProfileViewModel>();

            CreateMap<TlCustomerShipto, CustomerProfileViewModel>();
            CreateMap<TlCustOrder, OrderViewModel>()
             .ForMember(dest => dest.ShowReport, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.CreditMemoReasonCd) || src.OrderSubNo == 1 ? false : true))
             .ForMember(dest => dest.CreditMemo, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.CreditMemoReasonCd) ? true : false))
             .ForMember(dest => dest.ORDERINFO, opt => opt.MapFrom(src => JoinStr(src.OrderInformation)))
             .ForMember(dest => dest.SpecialOrderFlag, opt => opt.MapFrom(src => (src.InvoicePdfTemplateCd == "X") ? true : false));
            // .ForMember(dest => dest.WmsOrderStatusCd, opt => opt.MapFrom(src =>src.WmsOrderStatusCd));
            CreateMap<TlCustomer, CustOrderProfileViewModel>();
            CreateMap<TlCustOrderProfileHist, CustOrderProfileViewModel>();
            CreateMap<CustOrderProfileViewModel,TlCustOrderProfileHist >();
            CreateMap<TlCustOrder, OrderAltHeaderViewModel>();
            CreateMap<TlCustOrder, BreakOrdersViewModel>()
                .ForMember(dest => dest.ORDERINFO, opt => opt.MapFrom(src => JoinStr(src.OrderInformation)));
            CreateMap<OrderAltHeaderViewModel, TlCustOrder>()
                .ForMember(dest => dest.OrderPrimeNo, opt => opt.MapFrom(src => src.OrderNo));
            CreateMap<TlCustOrderPart, OrderViewModel>();
            CreateMap<CustomerViewModel, TlCustomer>()
                    .ForMember(dest => dest.InterchgInd, opt => opt.MapFrom(src => ReturnYesNo(src.InterchgInd)))
                    .ForMember(dest => dest.ServiceCharge, opt => opt.MapFrom(src => ReturnYesNo(src.ServiceCharge)))
                    .ForMember(dest => dest.AllowSubstitutions, opt => opt.MapFrom(src => ReturnYesNo(src.AllowSubstitutions)))
                    .ForMember(dest => dest.AllowBackOrders, opt => opt.MapFrom(src => ReturnYesNo(src.AllowBackOrders)))
                    .ForMember(dest => dest.MandatoryNotes, opt => opt.MapFrom(src => ReturnYesNo(src.MandatoryNotes)))
                    .ForMember(dest => dest.PalletRounding, opt => opt.MapFrom(src => ReturnYesNo(src.PalletRounding)))
                    .ForMember(dest => dest.MandatoryPoNo, opt => opt.MapFrom(src => ReturnYesNo(src.MandatoryPoNo)))
                    .ForMember(dest => dest.Slc, opt => opt.MapFrom(src => ReturnYesNo(src.Slc)))
                    .ForMember(dest => dest.PrintPriceAcknowledge, opt => opt.MapFrom(src => ReturnYesNo(src.PrintPriceAcknowledge)))
                    .ForMember(dest => dest.StatementFlag, opt => opt.MapFrom(src => ReturnYesNo(src.StatementFlag)))
                    .ForMember(dest => dest.InvoiceByPoInd, opt => opt.MapFrom(src => ReturnYesNo(src.InvoiceByPo)))
                    .ForMember(dest => dest.AltState, opt => opt.MapFrom(src => src.AltState))
                    .ForMember(dest => dest.ArNo, opt => opt.MapFrom(src => src.customerProfile.ArNo))
                    .ForMember(dest => dest.CsrInits, opt => opt.MapFrom(src => src.customerProfile.CsrInits))
                    .ForMember(dest => dest.Contact, opt => opt.MapFrom(src => src.customerProfile.Contact))
                    .ForMember(dest => dest.IntlPhone, opt => opt.MapFrom(src => src.customerProfile.IntlPhoneNo))
                    .ForMember(dest => dest.IntlFax, opt => opt.MapFrom(src => src.customerProfile.IntlFax))
                    .ForMember(dest => dest.FaxPhoneNo, opt => opt.MapFrom(src => src.FaxPhoneNo))
                    .ForMember(dest => dest.PhoneNo, opt => opt.MapFrom(src => src.PhoneNo))
                    .ForMember(dest => dest.EmailAddr, opt => opt.MapFrom(src => src.customerProfile.EmailAddr))
                    .ForMember(dest => dest.AltContact, opt => opt.MapFrom(src => src.customerProfile.alternateContact))
                    .ForMember(dest => dest.AltIntlPhone, opt => opt.MapFrom(src => src.customerProfile.AddtionalIntlPhoneNo))
                    .ForMember(dest => dest.AltIntlFax, opt => opt.MapFrom(src => src.customerProfile.AddtionalIntlFax))
                    .ForMember(dest => dest.AltFax, opt => opt.MapFrom(src => src.customerProfile.AddtionalFax))
                    .ForMember(dest => dest.AltPhoneNo, opt => opt.MapFrom(src => src.customerProfile.AddtionalPhoneNo))
                    .ForMember(dest => dest.AltEmailAddr, opt => opt.MapFrom(src => src.customerProfile.AddtionalEmailAddr))
                    .ForMember(dest => dest.ArgGeoZone, opt => opt.MapFrom(src => src.customerProfile.ArgGeoZone))
                    .ForMember(dest => dest.ArgGeoArea, opt => opt.MapFrom(src => src.customerProfile.ArgGeoArea))
                    .ForMember(dest => dest.InvoiceFormatCd, opt => opt.MapFrom(src => src.customerProfile.InvoiceFormatCd))
                    .ForMember(dest => dest.BranchGeoArea, opt => opt.MapFrom(src => src.customerProfile.BranchGeoArea))
                    .ForMember(dest => dest.CreditRatingCd, opt => opt.MapFrom(src => src.customerProfile.CreditRatingCd))
                    .ForMember(dest => dest.CreditMgrNm, opt => opt.MapFrom(src => src.customerProfile.CreditMgrNm))
                    .ForMember(dest => dest.TopsCode, opt => opt.MapFrom(src => src.customerProfile.TopsCodes))

                    .ForMember(dest => dest.MasterCustNo, opt => opt.MapFrom(src => src.CustNo)); // We will only be creating master Customers.

            CreateMap<Zipcode, ZipCodeViewModel>();

            CreateMap<CustomerProfileViewModel, TlCustomerExport>()
                .ForMember(dest => dest.IntIncoterm, opt => opt.MapFrom(src => src.IntIncoterm))
                .ForMember(dest => dest.IntIncotermDesc, opt => opt.MapFrom(src => src.IntIncotermDescription))
                .ForMember(dest => dest.FinalIncoterm, opt => opt.MapFrom(src => src.FinalIncoterm))
                .ForMember(dest => dest.FinalIncotermDesc, opt => opt.MapFrom(src => src.FinalIncotermDescription))
                .ForMember(dest => dest.ContainerType, opt => opt.MapFrom(src => src.ContainerType))
                .ForMember(dest => dest.FreightPayment, opt => opt.MapFrom(src => src.FreightPayment))
                .ForMember(dest => dest.SoldToLine1, opt => opt.MapFrom(src => src.SoldToAddress1))
                .ForMember(dest => dest.SoldToLine2, opt => opt.MapFrom(src => src.SoldToAddress2))
                .ForMember(dest => dest.SoldToLine3, opt => opt.MapFrom(src => src.SoldToCity))
                .ForMember(dest => dest.SoldToLine4, opt => opt.MapFrom(src => src.SoldToState))
                .ForMember(dest => dest.SoldToLine5, opt => opt.MapFrom(src => src.SoldToTelephoneNumber))
                .ForMember(dest => dest.SoldToLine6, opt => opt.MapFrom(src => src.SoldToFaxNumber))
                .ForMember(dest => dest.SoldToLine7, opt => opt.MapFrom(src => src.SoldToEmail))
                .ForMember(dest => dest.SoldToAddress1, opt => opt.MapFrom(src => src.SoldToCountry))
                .ForMember(dest => dest.SoldToAddress2, opt => opt.MapFrom(src => src.SoldToZip))
                .ForMember(dest => dest.ConsigneeLine1, opt => opt.MapFrom(src => src.ConsigneeAddress1))
                .ForMember(dest => dest.ConsigneeLine2, opt => opt.MapFrom(src => src.ConsigneeAddress1))
                .ForMember(dest => dest.ConsigneeLine3, opt => opt.MapFrom(src => src.ConsigneeCity))
                .ForMember(dest => dest.ConsigneeLine4, opt => opt.MapFrom(src => src.ConsigneeState))
                .ForMember(dest => dest.ConsigneeLine5, opt => opt.MapFrom(src => src.ConsigneeTelephoneNumber))
                .ForMember(dest => dest.ConsigneeLine6, opt => opt.MapFrom(src => src.ConsigneeFaxNumber))
                .ForMember(dest => dest.ConsigneeLine7, opt => opt.MapFrom(src => src.ConsigneeEmail))
                .ForMember(dest => dest.ConsigneeAddress1, opt => opt.MapFrom(src => src.ConsigneeCountry))
                .ForMember(dest => dest.ConsigneeAddress2, opt => opt.MapFrom(src => src.ConsigneeZip))
                .ForMember(dest => dest.NotifyFirstLine1, opt => opt.MapFrom(src => src.NotifyFirstAddress1))
                .ForMember(dest => dest.NotifyFirstLine2, opt => opt.MapFrom(src => src.NotifyFirstAddress2))
                .ForMember(dest => dest.NotifyFirstLine3, opt => opt.MapFrom(src => src.NotifyFirstCity))
                .ForMember(dest => dest.NotifyFirstLine4, opt => opt.MapFrom(src => src.NotifyFirstState))
                .ForMember(dest => dest.NotifyFirstLine5, opt => opt.MapFrom(src => src.NotifyFirstTelephoneNumber))
                .ForMember(dest => dest.NotifyFirstLine6, opt => opt.MapFrom(src => src.NotifyFirstFaxNumber))
                .ForMember(dest => dest.NotifyFirstLine7, opt => opt.MapFrom(src => src.NotifyFirstEmail))
                .ForMember(dest => dest.NotifyFirstAddress1, opt => opt.MapFrom(src => src.NotifyFirstCountry))
                .ForMember(dest => dest.NotifyFirstAddress2, opt => opt.MapFrom(src => src.NotifyFirstZip))
                .ForMember(dest => dest.NotifySecondLine1, opt => opt.MapFrom(src => src.NotifySecondAddress1))
                .ForMember(dest => dest.NotifySecondLine2, opt => opt.MapFrom(src => src.NotifySecondAddress2))
                .ForMember(dest => dest.NotifySecondLine3, opt => opt.MapFrom(src => src.NotifySecondCity))
                .ForMember(dest => dest.NotifySecondLine4, opt => opt.MapFrom(src => src.NotifySecondState))
                .ForMember(dest => dest.NotifySecondLine5, opt => opt.MapFrom(src => src.NotifySecondTelephoneNumber))
                .ForMember(dest => dest.NotifySecondLine6, opt => opt.MapFrom(src => src.NotifySecondFaxNumber))
                .ForMember(dest => dest.NotifySecondLine7, opt => opt.MapFrom(src => src.NotifySecondEmail))
                .ForMember(dest => dest.NotifySecondAddress1, opt => opt.MapFrom(src => src.NotifySecondCountry))
                .ForMember(dest => dest.NotifySecondAddress2, opt => opt.MapFrom(src => src.NotifySecondZip))
                .ForMember(dest => dest.ShippingContainer1, opt => opt.MapFrom(src => src.ShippingContainerMarking1))
                .ForMember(dest => dest.ShippingContainer2, opt => opt.MapFrom(src => src.ShippingContainerMarking2))
                .ForMember(dest => dest.ShippingContainer3, opt => opt.MapFrom(src => src.ShippingContainerMarking3))
                .ForMember(dest => dest.ShippingContainer4, opt => opt.MapFrom(src => src.ShippingContainerMarking4))
                .ForMember(dest => dest.ShippingContainer5, opt => opt.MapFrom(src => src.ShippingContainerMarking5))             
               ;

            CreateMap<TlCustomerExport, CustomerProfileViewModel>()
                .ForMember(dest => dest.SoldToAddress1, opt => opt.MapFrom(src => src.SoldToLine1))
                .ForMember(dest => dest.SoldToAddress2, opt => opt.MapFrom(src => src.SoldToLine2))
                .ForMember(dest => dest.SoldToCity, opt => opt.MapFrom(src => src.SoldToLine3))
                .ForMember(dest => dest.SoldToState, opt => opt.MapFrom(src => src.SoldToLine4))
                .ForMember(dest => dest.SoldToTelephoneNumber, opt => opt.MapFrom(src => src.SoldToLine5))
                .ForMember(dest => dest.SoldToFaxNumber, opt => opt.MapFrom(src => src.SoldToLine6))
                .ForMember(dest => dest.SoldToEmail, opt => opt.MapFrom(src => src.SoldToLine7))
                .ForMember(dest => dest.SoldToCountry, opt => opt.MapFrom(src => src.SoldToAddress1))
                .ForMember(dest => dest.SoldToZip, opt => opt.MapFrom(src => src.SoldToAddress2))
                .ForMember(dest => dest.ConsigneeAddress1, opt => opt.MapFrom(src => src.ConsigneeLine1))
                .ForMember(dest => dest.ConsigneeAddress2, opt => opt.MapFrom(src => src.ConsigneeLine2))
                .ForMember(dest => dest.ConsigneeCity, opt => opt.MapFrom(src => src.ConsigneeLine3))
                .ForMember(dest => dest.ConsigneeState, opt => opt.MapFrom(src => src.ConsigneeLine4))
                .ForMember(dest => dest.ConsigneeTelephoneNumber, opt => opt.MapFrom(src => src.ConsigneeLine5))
                .ForMember(dest => dest.ConsigneeFaxNumber, opt => opt.MapFrom(src => src.ConsigneeLine6))
                .ForMember(dest => dest.ConsigneeEmail, opt => opt.MapFrom(src => src.ConsigneeLine7))
                .ForMember(dest => dest.ConsigneeCountry, opt => opt.MapFrom(src => src.ConsigneeAddress1))
                .ForMember(dest => dest.ConsigneeZip, opt => opt.MapFrom(src => src.ConsigneeAddress2))
                .ForMember(dest => dest.NotifyFirstAddress1, opt => opt.MapFrom(src => src.NotifyFirstLine1))
                .ForMember(dest => dest.NotifyFirstAddress2, opt => opt.MapFrom(src => src.NotifyFirstLine2))
                .ForMember(dest => dest.NotifyFirstCity, opt => opt.MapFrom(src => src.NotifyFirstLine3))
                .ForMember(dest => dest.NotifyFirstState, opt => opt.MapFrom(src => src.NotifyFirstLine4))
                .ForMember(dest => dest.NotifyFirstTelephoneNumber, opt => opt.MapFrom(src => src.NotifyFirstLine5))
                .ForMember(dest => dest.NotifyFirstFaxNumber, opt => opt.MapFrom(src => src.NotifyFirstLine6))
                .ForMember(dest => dest.NotifyFirstEmail, opt => opt.MapFrom(src => src.NotifyFirstLine7))
                .ForMember(dest => dest.NotifyFirstCountry, opt => opt.MapFrom(src => src.NotifyFirstAddress1))
                .ForMember(dest => dest.NotifyFirstZip, opt => opt.MapFrom(src => src.NotifyFirstAddress2))
                .ForMember(dest => dest.NotifySecondAddress1, opt => opt.MapFrom(src => src.NotifySecondLine1))
                .ForMember(dest => dest.NotifySecondAddress2, opt => opt.MapFrom(src => src.NotifySecondLine2))
                .ForMember(dest => dest.NotifySecondCity, opt => opt.MapFrom(src => src.NotifySecondLine3))
                .ForMember(dest => dest.NotifySecondState, opt => opt.MapFrom(src => src.NotifySecondLine4))
                .ForMember(dest => dest.NotifySecondTelephoneNumber, opt => opt.MapFrom(src => src.NotifySecondLine5))
                .ForMember(dest => dest.NotifySecondFaxNumber, opt => opt.MapFrom(src => src.NotifySecondLine6))
                .ForMember(dest => dest.NotifySecondEmail, opt => opt.MapFrom(src => src.NotifySecondLine7))
                .ForMember(dest => dest.NotifySecondCountry, opt => opt.MapFrom(src => src.NotifySecondAddress1))
                .ForMember(dest => dest.NotifySecondZip, opt => opt.MapFrom(src => src.NotifySecondAddress2))
                .ForMember(dest => dest.ShippingContainerMarking1, opt => opt.MapFrom(src => src.ShippingContainer1))
                .ForMember(dest => dest.ShippingContainerMarking2, opt => opt.MapFrom(src => src.ShippingContainer2))
                .ForMember(dest => dest.ShippingContainerMarking3, opt => opt.MapFrom(src => src.ShippingContainer3))
                .ForMember(dest => dest.ShippingContainerMarking4, opt => opt.MapFrom(src => src.ShippingContainer4))
                .ForMember(dest => dest.ShippingContainerMarking5, opt => opt.MapFrom(src => src.ShippingContainer5))
                .ForMember(dest => dest.ShippingContainerMarking5, opt => opt.MapFrom(src => src.ShippingContainer5))   ;

            CreateMap<TlCustOrderCmnt, OrderCommentsViewModel>();
            CreateMap<TlCustOrderPart, OrderPartsExportViewModel>()
                 // Added this formatting for Batch Processing
                 .ForMember(dest => dest.OrderNo, opt => opt.MapFrom(src => src.OrderNo.PadRight(12)))
                 .ForMember(dest => dest.PartNo, opt => opt.MapFrom(src => src.PartNo.PadRight(14)))
                .ForMember(dest => dest.UnitsQty, opt => opt.MapFrom(src => Convert.ToString(src.OrderQty).PadLeft(9, '0')));
            CreateMap<TlCustOrderHist, OrderHistoryViewModel>()
                .ForMember(dest => dest.ORDERINFO, opt => opt.MapFrom(src => JoinStr(src.OrderInformation)));
            CreateMap<TlCustOrderPartHist, OrderHistoryViewModel>();
            CreateMap<TlCustOrderPart, CustOrderPartViewModel>();
            CreateMap<RedirectListViewModel, TlCustomerRedirect>();
            CreateMap<CustomerNoteViewModel, TlCustomerNotes>();
            CreateMap<CustomerShiptoNoteViewModel, TlCustomerShiptoNote>();
            CreateMap<CustAversionViewModel, TlCustomerAversion>();
            CreateMap<BreakOrderEditViewModel, BreakOrderSeqPreviewViewModel>();
            CreateMap<BreakOrderSeqPreviewViewModel, BreakOrderEditViewModel>();
            CreateMap<TlCustomerRedirect, RedirectListViewModel>();
            CreateMap<TlCustomerNotes, CustomerNoteViewModel>();
            CreateMap<TlCustomerShiptoNote, CustomerShiptoNoteViewModel>();
            CreateMap<TlCustomerNoteType, CustomerNotesTypeListViewModel>();
            CreateMap<TlCustomerAversion, CustAversionViewModel>();
            CreateMap<TlPriceType, PriceTypeViewModel>();
            CreateMap<BreakOrderRearrangedSeqViewModel, TlBreakOrderSequence>()
               .ForMember(dest => dest.OrderNo, opt => opt.MapFrom(src => src.OrderNo))
               .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category))
               .ForMember(dest => dest.BreakOrderSequence, opt => opt.MapFrom(src => src.BreakOrderSequence))
               .ForMember(dest => dest.SequenceId, opt => opt.MapFrom(src => src.SequenceId));
            CreateMap<TlBreakOrderSequence, BreakOrderRearrangedSeqViewModel>()
               .ForMember(dest => dest.OrderNo, opt => opt.MapFrom(src => src.OrderNo))
               .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category))
               .ForMember(dest => dest.BreakOrderSequence, opt => opt.MapFrom(src => src.BreakOrderSequence))
               .ForMember(dest => dest.SequenceId, opt => opt.MapFrom(src => src.SequenceId));
            CreateMap<TlLoadOrder, ScheduleLTLOrderViewModel>()
                .ForMember(dest => dest.STKLT, opt => opt.MapFrom(src => src.FullPalletPallets))
                .ForMember(dest => dest.TempRepack, opt => opt.MapFrom(src => src.TempRepackPieces))
                .ForMember(dest => dest.LamiRepack, opt => opt.MapFrom(src => src.LamiRepackPieces));
            CreateMap<TlCustOrder, ScheduleLTLOrderViewModel>()
                .ForMember(dest => dest.OrderNo, opt => opt.MapFrom(src => src.OrderNo))
                .ForMember(dest => dest.ShipToCustNm, opt => opt.MapFrom(src => src.ShipToCustNm))
                .ForMember(dest => dest.ShipToCityNm, opt => opt.MapFrom(src => src.ShipToCityNm))
                .ForMember(dest => dest.ScheduleDt, opt => opt.MapFrom(src => src.ScheduleDt))
                .ForMember(dest => dest.OrderStatusCd, opt => opt.MapFrom(src => src.OrderStatusCd))
                .ForMember(dest => dest.CS, opt => opt.MapFrom(src => src.OrderPalletQty));

            CreateMap<TlCustOrder, OhdrViewModel>();
            CreateMap<TlCustOrder, OrderDetailsViewModel>();
            CreateMap<TlCustOrderProfile, OrderDetailViewModel>();
            CreateMap<TlCustomerShipto, TlCustOrderProfile>();
            CreateMap<OrderDetailViewModel, TlCustOrderProfile>();
            CreateMap<TlCustOrderHist, OrderDetailsViewModel>();
            CreateMap<TlCustOrder, AltHeaderViewModel>();
            CreateMap<TlCustomerShipto, AltHeaderViewModel>();
            CreateMap<TlCustOrder, LogisticsViewModel>();
            CreateMap<TlCustOrderHist, LogisticsViewModel>();
            CreateMap<TlCustOrderCmnt, OrderLinesViewModel>();
            CreateMap<TlCustOrderPart, OrderLinesViewModel>();
            CreateMap<TlCustOrder, OrderLinesViewModel>();
            CreateMap<TlCustOrder, AIMBOCSViewModel>();
            CreateMap<OrderHeader, AIMBOCSViewModel>();
            CreateMap<TlLoad, AIMBOCSViewModel>();
            CreateMap<TlLoadHist, AIMBOCSViewModel>();
            CreateMap<TlCustOrder, OrderExportProfileViewModel>();
            CreateMap<TlCustomerExport, OrderExportProfileViewModel>();
            CreateMap<TlCountry, CountryViewModel>();
            CreateMap<TlState, StateViewModel>();
            CreateMap<BreakOrderSequenceViewModel, TlBreakOrderSequence>()
                 .ForMember(dest => dest.BreakOrderSequence, opt => opt.MapFrom(src => src.SequenceCD))
                 .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.SequenceDesc));
            CreateMap<TlCustOrder, VehicleLoadViewModel>()
                // Added this formatting for Batch Processing
                .ForMember(dest => dest.OrderNo, opt => opt.MapFrom(src => ("A" + src.OrderNo).PadRight(12)))
                .ForMember(dest => dest.LocNo, opt => opt.MapFrom(src => src.LocNo))
                .ForMember(dest => dest.ArriveDate, opt => opt.MapFrom(src => ConvertToEasternTime(DateTime.UtcNow).Date.ToString("MM/dd/yy")))
                .ForMember(dest => dest.BranchNo, opt => opt.MapFrom(src => src.OldCustNo.Substring(src.OldCustNo.Length - 3)))
                .ForMember(dest => dest.destStatus, opt => opt.MapFrom(src => 1))
                .ForMember(dest => dest.ShipDt, opt => opt.MapFrom(src => ConvertToEasternTime(DateTime.UtcNow).Date.ToString("MM/dd/yy")))
                .ForMember(dest => dest.sourceStatus, opt => opt.MapFrom(src => 1))
                .ForMember(dest => dest.transMode, opt => opt.MapFrom(src => "TRUCK"))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => "ORDERED - ARG"));

            CreateMap<CustomerShipToViewModel, TlCustomerShipto>()
                .ForMember(dest => dest.AllowSubstitutions, opt => opt.MapFrom(src => ReturnYesNo(src.AllowSubstitutions)))
                .ForMember(dest => dest.AllowBackOrders, opt => opt.MapFrom(src => ReturnYesNo(src.AllowBackOrders)))
                .ForMember(dest => dest.InterchgInd, opt => opt.MapFrom(src => ReturnYesNo(src.InterchgInd)))
                .ForMember(dest => dest.InvoiceByPoInd, opt => opt.MapFrom(src => ReturnYesNo(src.InvoiceByPo)))
                .ForMember(dest => dest.PalletRoundingInd, opt => opt.MapFrom(src => ReturnYesNo(src.PalletRoundingInd)))
                .ForMember(dest => dest.ServiceCharge, opt => opt.MapFrom(src => ReturnYesNo(src.ServiceCharge)))
                .ForMember(dest => dest.PrintPriceAcknowledge, opt => opt.MapFrom(src => ReturnYesNo(src.PrintPriceAcknowledge)))
                .ForMember(dest => dest.SLC, opt => opt.MapFrom(src => ReturnYesNo(src.SLC)))
                .ForMember(dest => dest.MandatoryNotes, opt => opt.MapFrom(src => ReturnYesNo(src.MandatoryNotes)))
                .ForMember(dest => dest.StatementFlag, opt => opt.MapFrom(src => ReturnYesNo(src.StatementFlag)))
                .ForMember(dest => dest.MandatoryPoNo, opt => opt.MapFrom(src => ReturnYesNo(src.MandatoryPoNo)))
                .ForMember(dest => dest.BillToNo, opt => opt.MapFrom(src => (src.CustNo)))
                .ForMember(dest => dest.BillToOnlyInd, opt => opt.MapFrom(src => ReturnYesNo(src.BillToOnlyInd)))

                    .ForMember(dest => dest.CsrInits, opt => opt.MapFrom(src => src.customerProfile.CsrInits))
                    .ForMember(dest => dest.Contact, opt => opt.MapFrom(src => src.customerProfile.Contact))
                    .ForMember(dest => dest.IntlPhone, opt => opt.MapFrom(src => src.customerProfile.IntlPhoneNo))
                    .ForMember(dest => dest.IntlFax, opt => opt.MapFrom(src => src.customerProfile.IntlFax))
                    .ForMember(dest => dest.FaxPhoneNo, opt => opt.MapFrom(src => src.FaxPhoneNo))
                    .ForMember(dest => dest.PhoneNo, opt => opt.MapFrom(src => src.PhoneNo))
                    .ForMember(dest => dest.EmailAddr, opt => opt.MapFrom(src => src.customerProfile.EmailAddr))
                    .ForMember(dest => dest.AltContact, opt => opt.MapFrom(src => src.customerProfile.alternateContact))
                    .ForMember(dest => dest.AltIntlPhone, opt => opt.MapFrom(src => src.customerProfile.AddtionalIntlPhoneNo))
                    .ForMember(dest => dest.AltIntlFax, opt => opt.MapFrom(src => src.customerProfile.AddtionalIntlFax))
                    .ForMember(dest => dest.AltFax, opt => opt.MapFrom(src => src.customerProfile.AddtionalFax))
                    .ForMember(dest => dest.AltPhoneNo, opt => opt.MapFrom(src => src.customerProfile.AddtionalPhoneNo))
                    .ForMember(dest => dest.AltEmailAddr, opt => opt.MapFrom(src => src.customerProfile.AddtionalEmailAddr))
                    .ForMember(dest => dest.ArgGeoZone, opt => opt.MapFrom(src => src.customerProfile.ArgGeoZone))
                    .ForMember(dest => dest.ArgGeoArea, opt => opt.MapFrom(src => src.customerProfile.ArgGeoArea))
                    .ForMember(dest => dest.InvoiceFormatCd, opt => opt.MapFrom(src => src.customerProfile.InvoiceFormatCd))
                    .ForMember(dest => dest.BranchGeoArea, opt => opt.MapFrom(src => src.customerProfile.BranchGeoArea))
                    .ForMember(dest => dest.CreditRating, opt => opt.MapFrom(src => src.customerProfile.CreditRatingCd))
                    .ForMember(dest => dest.TopsCode, opt => opt.MapFrom(src => src.customerProfile.TopsCodes));

            CreateMap<TlCustOrderPart, TlCustOrderPartCancel>()
                .ForMember(dest => dest.CancelDt, opt => opt.MapFrom(src => ConvertToEasternTime(DateTime.UtcNow)));
            CreateMap<TlCustOrder, TlCustOrderCancel>()
               .ForMember(dest => dest.CancelDt, opt => opt.MapFrom(src => ConvertToEasternTime(DateTime.UtcNow)));
            CreateMap<TlCustOrderCmnt, TlCustOrderCmntCancel>()
               .ForMember(dest => dest.CancelDt, opt => opt.MapFrom(src => ConvertToEasternTime(DateTime.UtcNow)));
            //CreateMap<CustomerProfileViewModel, TlCustomerShipto>()
            //.ForMember(dest => dest.CsrInits, opt => opt.MapFrom(src => src.CsrInits))
            //.ForMember(dest => dest.Contact, opt => opt.MapFrom(src => src.Contact))
            //.ForMember(dest => dest.IntlPhone, opt => opt.MapFrom(src => src.IntlPhoneNo))
            //.ForMember(dest => dest.IntlFax, opt => opt.MapFrom(src => src.IntlFax))
            //.ForMember(dest => dest.FaxPhoneNo, opt => opt.MapFrom(src => src.FaxPhoneNo))
            //.ForMember(dest => dest.PhoneNo, opt => opt.MapFrom(src => src.PhoneNo))
            //.ForMember(dest => dest.EmailAddr, opt => opt.MapFrom(src => src.EmailAddr))
            //.ForMember(dest => dest.ArgGeoZone, opt => opt.MapFrom(src => src.ArgGeoZone))
            //.ForMember(dest => dest.ArgGeoArea, opt => opt.MapFrom(src => src.ArgGeoArea))
            //.ForMember(dest => dest.InvoiceFormatCd, opt => opt.MapFrom(src => src.InvoiceFormatCd))
            //.ForMember(dest => dest.BranchGeoArea, opt => opt.MapFrom(src => src.BranchGeoArea))
            //.ForMember(dest => dest.BranchGeoZone, opt => opt.MapFrom(src => src.BranchGeoZone))
            //.ForMember(dest => dest.TopsCode, opt => opt.MapFrom(src => src.TopsCodes));

            CreateMap<TlCustomerShipto, CustomerShipToViewModel>()

                .ForMember(dest => dest.AllowSubstitutions, opt => opt.MapFrom(src => ReturnTrueFalse(src.AllowSubstitutions)))
                .ForMember(dest => dest.AllowBackOrders, opt => opt.MapFrom(src => ReturnTrueFalse(src.AllowBackOrders)))
                .ForMember(dest => dest.InterchgInd, opt => opt.MapFrom(src => ReturnTrueFalse(src.InterchgInd)))
                .ForMember(dest => dest.InvoiceByPo, opt => opt.MapFrom(src => ReturnTrueFalse(src.InvoiceByPoInd)))
                .ForMember(dest => dest.PalletRoundingInd, opt => opt.MapFrom(src => ReturnTrueFalse(src.PalletRoundingInd)))
                .ForMember(dest => dest.ServiceCharge, opt => opt.MapFrom(src => ReturnTrueFalse(src.ServiceCharge)))
                .ForMember(dest => dest.PrintPriceAcknowledge, opt => opt.MapFrom(src => ReturnTrueFalse(src.PrintPriceAcknowledge)))
                .ForMember(dest => dest.SLC, opt => opt.MapFrom(src => ReturnTrueFalse(src.SLC)))
                .ForMember(dest => dest.MandatoryNotes, opt => opt.MapFrom(src => ReturnTrueFalse(src.MandatoryNotes)))
                .ForMember(dest => dest.MandatoryPoNo, opt => opt.MapFrom(src => ReturnTrueFalse(src.MandatoryPoNo)))
                .ForMember(dest => dest.StatementFlag, opt => opt.MapFrom(src => ReturnTrueFalse(src.StatementFlag)))
                .ForMember(dest => dest.BillToOnlyInd, opt => opt.MapFrom(src => ReturnTrueFalse(src.BillToOnlyInd)));

            CreateMap<CreateOrderLineViewModel, TlCustOrderPart>();
            CreateMap<OrderExportProfileViewModel, TlCustOrderExport>()
                .ForMember(dest => dest.ContainerType, opt => opt.MapFrom(src => src.ContainerType))
                .ForMember(dest => dest.FreightPayment, opt => opt.MapFrom(src => src.FreightPayment))
                .ForMember(dest => dest.IntIncoterm, opt => opt.MapFrom(src => src.IntIncoterm))
                .ForMember(dest => dest.IntIncotermDesc, opt => opt.MapFrom(src => src.IntIncotermDescription))
                .ForMember(dest => dest.FinalIncoterm, opt => opt.MapFrom(src => src.FinalIncoterm))
                .ForMember(dest => dest.FinalIncotermDesc, opt => opt.MapFrom(src => src.FinalIncotermDescription))
                .ForMember(dest => dest.IntIncoterm, opt => opt.MapFrom(src => src.IntIncoterm))
                .ForMember(dest => dest.SoldToLine1, opt => opt.MapFrom(src => src.SoldToAddress1))
                .ForMember(dest => dest.SoldToLine2, opt => opt.MapFrom(src => src.SoldToAddress2))
                .ForMember(dest => dest.SoldToLine3, opt => opt.MapFrom(src => src.SoldToCity))
                .ForMember(dest => dest.SoldToLine4, opt => opt.MapFrom(src => src.SoldToState))
                .ForMember(dest => dest.SoldToLine5, opt => opt.MapFrom(src => src.SoldToTelephoneNumber))
                .ForMember(dest => dest.SoldToLine6, opt => opt.MapFrom(src => src.SoldToFaxNumber))
                .ForMember(dest => dest.SoldToLine7, opt => opt.MapFrom(src => src.SoldToEmail))
                .ForMember(dest => dest.SoldToAddress1, opt => opt.MapFrom(src => src.SoldToCountry))
                .ForMember(dest => dest.SoldToAddress2, opt => opt.MapFrom(src => src.SoldToZip))
                .ForMember(dest => dest.ConsigneeLine1, opt => opt.MapFrom(src => src.ConsigneeAddress1))
                .ForMember(dest => dest.ConsigneeLine2, opt => opt.MapFrom(src => src.ConsigneeAddress2))
                .ForMember(dest => dest.ConsigneeLine3, opt => opt.MapFrom(src => src.ConsigneeCity))
                .ForMember(dest => dest.ConsigneeLine4, opt => opt.MapFrom(src => src.ConsigneeState))
                .ForMember(dest => dest.ConsigneeLine5, opt => opt.MapFrom(src => src.ConsigneeTelephoneNumber))
                .ForMember(dest => dest.ConsigneeLine6, opt => opt.MapFrom(src => src.ConsigneeFaxNumber))
                .ForMember(dest => dest.ConsigneeLine7, opt => opt.MapFrom(src => src.ConsigneeEmail))
                .ForMember(dest => dest.ConsigneeAddress1, opt => opt.MapFrom(src => src.ConsigneeCountry))
                .ForMember(dest => dest.ConsigneeAddress2, opt => opt.MapFrom(src => src.ConsigneeZip))
                .ForMember(dest => dest.NotifyFirstLine1, opt => opt.MapFrom(src => src.NotifyFirstAddress1))
                .ForMember(dest => dest.NotifyFirstLine2, opt => opt.MapFrom(src => src.NotifyFirstAddress2))
                .ForMember(dest => dest.NotifyFirstLine3, opt => opt.MapFrom(src => src.NotifyFirstCity))
                .ForMember(dest => dest.NotifyFirstLine4, opt => opt.MapFrom(src => src.NotifyFirstState))
                .ForMember(dest => dest.NotifyFirstLine5, opt => opt.MapFrom(src => src.NotifyFirstTelephoneNumber))
                .ForMember(dest => dest.NotifyFirstLine6, opt => opt.MapFrom(src => src.NotifyFirstFaxNumber))
                .ForMember(dest => dest.NotifyFirstLine7, opt => opt.MapFrom(src => src.NotifyFirstEmail))
                .ForMember(dest => dest.NotifyFirstAddress1, opt => opt.MapFrom(src => src.NotifyFirstCountry))
                .ForMember(dest => dest.NotifyFirstAddress2, opt => opt.MapFrom(src => src.NotifyFirstZip))
                .ForMember(dest => dest.NotifySecondLine1, opt => opt.MapFrom(src => src.NotifySecondAddress1))
                .ForMember(dest => dest.NotifySecondLine2, opt => opt.MapFrom(src => src.NotifySecondAddress2))
                .ForMember(dest => dest.NotifySecondLine3, opt => opt.MapFrom(src => src.NotifySecondCity))
                .ForMember(dest => dest.NotifySecondLine4, opt => opt.MapFrom(src => src.NotifySecondState))
                .ForMember(dest => dest.NotifySecondLine5, opt => opt.MapFrom(src => src.NotifySecondTelephoneNumber))
                .ForMember(dest => dest.NotifySecondLine6, opt => opt.MapFrom(src => src.NotifySecondFaxNumber))
                .ForMember(dest => dest.NotifySecondLine7, opt => opt.MapFrom(src => src.NotifySecondEmail))
                .ForMember(dest => dest.NotifySecondAddress1, opt => opt.MapFrom(src => src.NotifySecondCountry))
                .ForMember(dest => dest.NotifySecondAddress2, opt => opt.MapFrom(src => src.NotifySecondZip))
                .ForMember(dest => dest.InvoiceSpclCmnts, opt => opt.MapFrom(src => src.InvoiceSpclCmnts));
            CreateMap<TlCustOrderExport, OrderExportProfileViewModel>()
                .ForMember(dest => dest.ContainerType, opt => opt.MapFrom(src => src.ContainerType))
                .ForMember(dest => dest.ContainerType, opt => opt.MapFrom(src => src.ContainerType))
                .ForMember(dest => dest.ContainerType, opt => opt.MapFrom(src => src.ContainerType))
                .ForMember(dest => dest.FreightPayment, opt => opt.MapFrom(src => src.FreightPayment))
                .ForMember(dest => dest.IntIncoterm, opt => opt.MapFrom(src => src.IntIncoterm))
                .ForMember(dest => dest.IntIncotermDescription, opt => opt.MapFrom(src => src.IntIncotermDesc))
                .ForMember(dest => dest.FinalIncoterm, opt => opt.MapFrom(src => src.FinalIncoterm))
                .ForMember(dest => dest.FinalIncotermDescription, opt => opt.MapFrom(src => src.FinalIncotermDesc))
                .ForMember(dest => dest.IntIncoterm, opt => opt.MapFrom(src => src.IntIncoterm))
                .ForMember(dest => dest.SoldToAddress1, opt => opt.MapFrom(src => src.SoldToLine1))
                .ForMember(dest => dest.SoldToAddress2, opt => opt.MapFrom(src => src.SoldToLine2))
                .ForMember(dest => dest.SoldToCity, opt => opt.MapFrom(src => src.SoldToLine3))
                .ForMember(dest => dest.SoldToState, opt => opt.MapFrom(src => src.SoldToLine4))
                .ForMember(dest => dest.SoldToTelephoneNumber, opt => opt.MapFrom(src => src.SoldToLine5))
                .ForMember(dest => dest.SoldToFaxNumber, opt => opt.MapFrom(src => src.SoldToLine6))
                .ForMember(dest => dest.SoldToEmail, opt => opt.MapFrom(src => src.SoldToLine7))
                .ForMember(dest => dest.SoldToCountry, opt => opt.MapFrom(src => src.SoldToAddress1))
                .ForMember(dest => dest.SoldToZip, opt => opt.MapFrom(src => src.SoldToAddress2))
                .ForMember(dest => dest.ConsigneeAddress1, opt => opt.MapFrom(src => src.ConsigneeLine1))
                .ForMember(dest => dest.ConsigneeAddress2, opt => opt.MapFrom(src => src.ConsigneeLine2))
                .ForMember(dest => dest.ConsigneeCity, opt => opt.MapFrom(src => src.ConsigneeLine3))
                .ForMember(dest => dest.ConsigneeState, opt => opt.MapFrom(src => src.ConsigneeLine4))
                .ForMember(dest => dest.ConsigneeTelephoneNumber, opt => opt.MapFrom(src => src.ConsigneeLine5))
                .ForMember(dest => dest.ConsigneeFaxNumber, opt => opt.MapFrom(src => src.ConsigneeLine6))
                .ForMember(dest => dest.ConsigneeEmail, opt => opt.MapFrom(src => src.ConsigneeLine7))
                .ForMember(dest => dest.ConsigneeCountry, opt => opt.MapFrom(src => src.ConsigneeAddress1))
                .ForMember(dest => dest.ConsigneeZip, opt => opt.MapFrom(src => src.ConsigneeAddress2))
                .ForMember(dest => dest.NotifyFirstAddress1, opt => opt.MapFrom(src => src.NotifyFirstLine1))
                .ForMember(dest => dest.NotifyFirstAddress2, opt => opt.MapFrom(src => src.NotifyFirstLine2))
                .ForMember(dest => dest.NotifyFirstCity, opt => opt.MapFrom(src => src.NotifyFirstLine3))
                .ForMember(dest => dest.NotifyFirstState, opt => opt.MapFrom(src => src.NotifyFirstLine4))
                .ForMember(dest => dest.NotifyFirstTelephoneNumber, opt => opt.MapFrom(src => src.NotifyFirstLine5))
                .ForMember(dest => dest.NotifyFirstFaxNumber, opt => opt.MapFrom(src => src.NotifyFirstLine6))
                .ForMember(dest => dest.NotifyFirstEmail, opt => opt.MapFrom(src => src.NotifyFirstLine7))
                .ForMember(dest => dest.NotifyFirstCountry, opt => opt.MapFrom(src => src.NotifyFirstAddress1))
                .ForMember(dest => dest.NotifyFirstZip, opt => opt.MapFrom(src => src.NotifyFirstAddress2))
                .ForMember(dest => dest.NotifySecondAddress1, opt => opt.MapFrom(src => src.NotifySecondLine1))
                .ForMember(dest => dest.NotifySecondAddress2, opt => opt.MapFrom(src => src.NotifySecondLine2))
                .ForMember(dest => dest.NotifySecondCity, opt => opt.MapFrom(src => src.NotifySecondLine3))
                .ForMember(dest => dest.NotifySecondState, opt => opt.MapFrom(src => src.NotifySecondLine4))
                .ForMember(dest => dest.NotifySecondTelephoneNumber, opt => opt.MapFrom(src => src.NotifySecondLine5))
                .ForMember(dest => dest.NotifySecondFaxNumber, opt => opt.MapFrom(src => src.NotifySecondLine6))
                .ForMember(dest => dest.NotifySecondEmail, opt => opt.MapFrom(src => src.NotifySecondLine7))
                .ForMember(dest => dest.NotifySecondCountry, opt => opt.MapFrom(src => src.NotifySecondAddress1))
                .ForMember(dest => dest.NotifySecondZip, opt => opt.MapFrom(src => src.NotifySecondAddress2))
                .ForMember(dest => dest.InvoiceSpclCmnts, opt => opt.MapFrom(src => src.InvoiceSpclCmnts));

            CreateMap<OrderExportProfileViewModel, TlCustOrder>();
            CreateMap<OrderExportProfileViewModel, TlCustomerExport>()
                .ForMember(dest => dest.ContainerType, opt => opt.MapFrom(src => src.ContainerType))
                .ForMember(dest => dest.FreightPayment, opt => opt.MapFrom(src => src.FreightPayment))
                .ForMember(dest => dest.IntIncoterm, opt => opt.MapFrom(src => src.IntIncoterm))
                .ForMember(dest => dest.IntIncotermDesc, opt => opt.MapFrom(src => src.IntIncotermDescription))
                .ForMember(dest => dest.FinalIncoterm, opt => opt.MapFrom(src => src.FinalIncoterm))
                .ForMember(dest => dest.FinalIncotermDesc, opt => opt.MapFrom(src => src.FinalIncotermDescription))
                .ForMember(dest => dest.IntIncoterm, opt => opt.MapFrom(src => src.IntIncoterm))
                .ForMember(dest => dest.SoldToLine1, opt => opt.MapFrom(src => src.SoldToAddress1))
                .ForMember(dest => dest.SoldToLine2, opt => opt.MapFrom(src => src.SoldToAddress2))
                .ForMember(dest => dest.SoldToLine3, opt => opt.MapFrom(src => src.SoldToCity))
                .ForMember(dest => dest.SoldToLine4, opt => opt.MapFrom(src => src.SoldToState))
                .ForMember(dest => dest.SoldToLine5, opt => opt.MapFrom(src => src.SoldToTelephoneNumber))
                .ForMember(dest => dest.SoldToLine6, opt => opt.MapFrom(src => src.SoldToFaxNumber))
                .ForMember(dest => dest.SoldToLine7, opt => opt.MapFrom(src => src.SoldToEmail))
                .ForMember(dest => dest.SoldToAddress1, opt => opt.MapFrom(src => src.SoldToCountry))
                .ForMember(dest => dest.SoldToAddress2, opt => opt.MapFrom(src => src.SoldToZip))
                .ForMember(dest => dest.ConsigneeLine1, opt => opt.MapFrom(src => src.ConsigneeAddress1))
                .ForMember(dest => dest.ConsigneeLine2, opt => opt.MapFrom(src => src.ConsigneeAddress2))
                .ForMember(dest => dest.ConsigneeLine3, opt => opt.MapFrom(src => src.ConsigneeCity))
                .ForMember(dest => dest.ConsigneeLine4, opt => opt.MapFrom(src => src.ConsigneeState))
                .ForMember(dest => dest.ConsigneeLine5, opt => opt.MapFrom(src => src.ConsigneeTelephoneNumber))
                .ForMember(dest => dest.ConsigneeLine6, opt => opt.MapFrom(src => src.ConsigneeFaxNumber))
                .ForMember(dest => dest.ConsigneeLine7, opt => opt.MapFrom(src => src.ConsigneeEmail))
                .ForMember(dest => dest.ConsigneeAddress1, opt => opt.MapFrom(src => src.ConsigneeCountry))
                .ForMember(dest => dest.ConsigneeAddress2, opt => opt.MapFrom(src => src.ConsigneeZip))
                .ForMember(dest => dest.NotifyFirstLine1, opt => opt.MapFrom(src => src.NotifyFirstAddress1))
                .ForMember(dest => dest.NotifyFirstLine2, opt => opt.MapFrom(src => src.NotifyFirstAddress2))
                .ForMember(dest => dest.NotifyFirstLine3, opt => opt.MapFrom(src => src.NotifyFirstCity))
                .ForMember(dest => dest.NotifyFirstLine4, opt => opt.MapFrom(src => src.NotifyFirstState))
                .ForMember(dest => dest.NotifyFirstLine5, opt => opt.MapFrom(src => src.NotifyFirstTelephoneNumber))
                .ForMember(dest => dest.NotifyFirstLine6, opt => opt.MapFrom(src => src.NotifyFirstFaxNumber))
                .ForMember(dest => dest.NotifyFirstLine7, opt => opt.MapFrom(src => src.NotifyFirstEmail))
                .ForMember(dest => dest.NotifyFirstAddress1, opt => opt.MapFrom(src => src.NotifyFirstCountry))
                .ForMember(dest => dest.NotifyFirstAddress2, opt => opt.MapFrom(src => src.NotifyFirstZip))
                .ForMember(dest => dest.NotifySecondLine1, opt => opt.MapFrom(src => src.NotifySecondAddress1))
                .ForMember(dest => dest.NotifySecondLine2, opt => opt.MapFrom(src => src.NotifySecondAddress2))
                .ForMember(dest => dest.NotifySecondLine3, opt => opt.MapFrom(src => src.NotifySecondCity))
                .ForMember(dest => dest.NotifySecondLine4, opt => opt.MapFrom(src => src.NotifySecondState))
                .ForMember(dest => dest.NotifySecondLine5, opt => opt.MapFrom(src => src.NotifySecondTelephoneNumber))
                .ForMember(dest => dest.NotifySecondLine6, opt => opt.MapFrom(src => src.NotifySecondFaxNumber))
                .ForMember(dest => dest.NotifySecondLine7, opt => opt.MapFrom(src => src.NotifySecondEmail))
                .ForMember(dest => dest.NotifySecondAddress1, opt => opt.MapFrom(src => src.NotifySecondCountry))
                .ForMember(dest => dest.NotifySecondAddress2, opt => opt.MapFrom(src => src.NotifySecondZip));
            CreateMap<TlCustomerExport, OrderExportProfileViewModel>()
                .ForMember(dest => dest.ContainerType, opt => opt.MapFrom(src => src.ContainerType))
                .ForMember(dest => dest.FreightPayment, opt => opt.MapFrom(src => src.FreightPayment))
                .ForMember(dest => dest.IntIncoterm, opt => opt.MapFrom(src => src.IntIncoterm))
                .ForMember(dest => dest.IntIncotermDescription, opt => opt.MapFrom(src => src.IntIncotermDesc))
                .ForMember(dest => dest.FinalIncoterm, opt => opt.MapFrom(src => src.FinalIncoterm))
                .ForMember(dest => dest.FinalIncotermDescription, opt => opt.MapFrom(src => src.FinalIncotermDesc))                
                .ForMember(dest => dest.SoldToAddress1, opt => opt.MapFrom(src => src.SoldToLine1))
                .ForMember(dest => dest.SoldToAddress2, opt => opt.MapFrom(src => src.SoldToLine2))
                .ForMember(dest => dest.SoldToCity, opt => opt.MapFrom(src => src.SoldToLine3))
                .ForMember(dest => dest.SoldToState, opt => opt.MapFrom(src => src.SoldToLine4))
                .ForMember(dest => dest.SoldToTelephoneNumber, opt => opt.MapFrom(src => src.SoldToLine5))
                .ForMember(dest => dest.SoldToFaxNumber, opt => opt.MapFrom(src => src.SoldToLine6))
                .ForMember(dest => dest.SoldToEmail, opt => opt.MapFrom(src => src.SoldToLine7))
                .ForMember(dest => dest.SoldToCountry, opt => opt.MapFrom(src => src.SoldToAddress1))
                .ForMember(dest => dest.SoldToZip, opt => opt.MapFrom(src => src.SoldToAddress2))
                .ForMember(dest => dest.ConsigneeAddress1, opt => opt.MapFrom(src => src.ConsigneeLine1))
                .ForMember(dest => dest.ConsigneeAddress2, opt => opt.MapFrom(src => src.ConsigneeLine2))
                .ForMember(dest => dest.ConsigneeCity, opt => opt.MapFrom(src => src.ConsigneeLine3))
                .ForMember(dest => dest.ConsigneeState, opt => opt.MapFrom(src => src.ConsigneeLine4))
                .ForMember(dest => dest.ConsigneeTelephoneNumber, opt => opt.MapFrom(src => src.ConsigneeLine5))
                .ForMember(dest => dest.ConsigneeFaxNumber, opt => opt.MapFrom(src => src.ConsigneeLine6))
                .ForMember(dest => dest.ConsigneeEmail, opt => opt.MapFrom(src => src.ConsigneeLine7))
                .ForMember(dest => dest.ConsigneeCountry, opt => opt.MapFrom(src => src.ConsigneeAddress1))
                .ForMember(dest => dest.ConsigneeZip, opt => opt.MapFrom(src => src.ConsigneeAddress2))
                .ForMember(dest => dest.NotifyFirstAddress1, opt => opt.MapFrom(src => src.NotifyFirstLine1))
                .ForMember(dest => dest.NotifyFirstAddress2, opt => opt.MapFrom(src => src.NotifyFirstLine2))
                .ForMember(dest => dest.NotifyFirstCity, opt => opt.MapFrom(src => src.NotifyFirstLine3))
                .ForMember(dest => dest.NotifyFirstState, opt => opt.MapFrom(src => src.NotifyFirstLine4))
                .ForMember(dest => dest.NotifyFirstTelephoneNumber, opt => opt.MapFrom(src => src.NotifyFirstLine5))
                .ForMember(dest => dest.NotifyFirstFaxNumber, opt => opt.MapFrom(src => src.NotifyFirstLine6))
                .ForMember(dest => dest.NotifyFirstEmail, opt => opt.MapFrom(src => src.NotifyFirstLine7))
                .ForMember(dest => dest.NotifyFirstCountry, opt => opt.MapFrom(src => src.NotifyFirstAddress1))
                .ForMember(dest => dest.NotifyFirstZip, opt => opt.MapFrom(src => src.NotifyFirstAddress2))
                .ForMember(dest => dest.NotifySecondAddress1, opt => opt.MapFrom(src => src.NotifySecondLine1))
                .ForMember(dest => dest.NotifySecondAddress2, opt => opt.MapFrom(src => src.NotifySecondLine2))
                .ForMember(dest => dest.NotifySecondCity, opt => opt.MapFrom(src => src.NotifySecondLine3))
                .ForMember(dest => dest.NotifySecondState, opt => opt.MapFrom(src => src.NotifySecondLine4))
                .ForMember(dest => dest.NotifySecondTelephoneNumber, opt => opt.MapFrom(src => src.NotifySecondLine5))
                .ForMember(dest => dest.NotifySecondFaxNumber, opt => opt.MapFrom(src => src.NotifySecondLine6))
                .ForMember(dest => dest.NotifySecondEmail, opt => opt.MapFrom(src => src.NotifySecondLine7))
                .ForMember(dest => dest.NotifySecondCountry, opt => opt.MapFrom(src => src.NotifySecondAddress1))
                .ForMember(dest => dest.NotifySecondZip, opt => opt.MapFrom(src => src.NotifySecondAddress2));
            CreateMap<TlCustomerExport, TlCustOrderExport>();
            CreateMap<TlCustomer, TlCustOrderProfile>();
            CreateMap<TlCustOrderProfile, TlCustomer>();
            CreateMap<TlCustOrderExport, TlCustomerExport>();
            CreateMap<TlCustOrderPart, OrderLineViewModel>();
            CreateMap<CustOrderCmntViewModel, TlCustOrderCmnt>();
            CreateMap<OrderDetailViewModel, TlCustOrder>();
            CreateMap<OrderDetailViewModel, TlCustOrderExport>()
                .ForMember(dest => dest.ContainerType, opt => opt.MapFrom(src => src.ContainerType))
                .ForMember(dest => dest.FreightPayment, opt => opt.MapFrom(src => src.FreightPayment))
                .ForMember(dest => dest.IntIncoterm, opt => opt.MapFrom(src => src.IntIncoterm))
                .ForMember(dest => dest.IntIncotermDesc, opt => opt.MapFrom(src => src.IntIncotermDescription))
                .ForMember(dest => dest.FinalIncoterm, opt => opt.MapFrom(src => src.FinalIncoterm))
                .ForMember(dest => dest.FinalIncotermDesc, opt => opt.MapFrom(src => src.FinalIncotermDescription))
                .ForMember(dest => dest.IntIncoterm, opt => opt.MapFrom(src => src.IntIncoterm))
                .ForMember(dest => dest.SoldToLine1, opt => opt.MapFrom(src => src.SoldToAddress1))
                .ForMember(dest => dest.SoldToLine2, opt => opt.MapFrom(src => src.SoldToAddress2))
                .ForMember(dest => dest.SoldToLine3, opt => opt.MapFrom(src => src.SoldToCity))
                .ForMember(dest => dest.SoldToLine4, opt => opt.MapFrom(src => src.SoldToState))
                .ForMember(dest => dest.SoldToLine5, opt => opt.MapFrom(src => src.SoldToTelephoneNumber))
                .ForMember(dest => dest.SoldToLine6, opt => opt.MapFrom(src => src.SoldToFaxNumber))
                .ForMember(dest => dest.SoldToLine7, opt => opt.MapFrom(src => src.SoldToEmail))
                .ForMember(dest => dest.SoldToAddress1, opt => opt.MapFrom(src => src.SoldToCountry))
                .ForMember(dest => dest.SoldToAddress2, opt => opt.MapFrom(src => src.SoldToZip))
                .ForMember(dest => dest.ConsigneeLine1, opt => opt.MapFrom(src => src.ConsigneeAddress1))
                .ForMember(dest => dest.ConsigneeLine2, opt => opt.MapFrom(src => src.ConsigneeAddress2))
                .ForMember(dest => dest.ConsigneeLine3, opt => opt.MapFrom(src => src.ConsigneeCity))
                .ForMember(dest => dest.ConsigneeLine4, opt => opt.MapFrom(src => src.ConsigneeState))
                .ForMember(dest => dest.ConsigneeLine5, opt => opt.MapFrom(src => src.ConsigneeTelephoneNumber))
                .ForMember(dest => dest.ConsigneeLine6, opt => opt.MapFrom(src => src.ConsigneeFaxNumber))
                .ForMember(dest => dest.ConsigneeLine7, opt => opt.MapFrom(src => src.ConsigneeEmail))
                .ForMember(dest => dest.ConsigneeAddress1, opt => opt.MapFrom(src => src.ConsigneeCountry))
                .ForMember(dest => dest.ConsigneeAddress2, opt => opt.MapFrom(src => src.ConsigneeZip))
                .ForMember(dest => dest.NotifyFirstLine1, opt => opt.MapFrom(src => src.NotifyFirstAddress1))
                .ForMember(dest => dest.NotifyFirstLine2, opt => opt.MapFrom(src => src.NotifyFirstAddress2))
                .ForMember(dest => dest.NotifyFirstLine3, opt => opt.MapFrom(src => src.NotifyFirstCity))
                .ForMember(dest => dest.NotifyFirstLine4, opt => opt.MapFrom(src => src.NotifyFirstState))
                .ForMember(dest => dest.NotifyFirstLine5, opt => opt.MapFrom(src => src.NotifyFirstTelephoneNumber))
                .ForMember(dest => dest.NotifyFirstLine6, opt => opt.MapFrom(src => src.NotifyFirstFaxNumber))
                .ForMember(dest => dest.NotifyFirstLine7, opt => opt.MapFrom(src => src.NotifyFirstEmail))
                .ForMember(dest => dest.NotifyFirstAddress1, opt => opt.MapFrom(src => src.NotifyFirstCountry))
                .ForMember(dest => dest.NotifyFirstAddress2, opt => opt.MapFrom(src => src.NotifyFirstZip))
                .ForMember(dest => dest.NotifySecondLine1, opt => opt.MapFrom(src => src.NotifySecondAddress1))
                .ForMember(dest => dest.NotifySecondLine2, opt => opt.MapFrom(src => src.NotifySecondAddress2))
                .ForMember(dest => dest.NotifySecondLine3, opt => opt.MapFrom(src => src.NotifySecondCity))
                .ForMember(dest => dest.NotifySecondLine4, opt => opt.MapFrom(src => src.NotifySecondState))
                .ForMember(dest => dest.NotifySecondLine5, opt => opt.MapFrom(src => src.NotifySecondTelephoneNumber))
                .ForMember(dest => dest.NotifySecondLine6, opt => opt.MapFrom(src => src.NotifySecondFaxNumber))
                .ForMember(dest => dest.NotifySecondLine7, opt => opt.MapFrom(src => src.NotifySecondEmail))
                .ForMember(dest => dest.NotifySecondAddress1, opt => opt.MapFrom(src => src.NotifySecondCountry))
                .ForMember(dest => dest.NotifySecondAddress2, opt => opt.MapFrom(src => src.NotifySecondZip))
                .ForMember(dest => dest.InvoiceSpclCmnts, opt => opt.MapFrom(src => src.InvoiceSpclCmnts));
            CreateMap<VwTlDotCode, DOTNumberViewModel>()
                .ForMember(dest => dest.Dot_No, opt => opt.MapFrom(src => src.DotNo))
                .ForMember(dest => dest.VendorId, opt => opt.MapFrom(src => src.VendorId))
                .ForMember(dest => dest.VendorDesc, opt => opt.MapFrom(src => src.VendorDesc));
            CreateMap<ValidParm, NagsPrefixViewModel>()
                .ForMember(dest => dest.NagsPrefixCd, opt => opt.MapFrom(src => src.ParmCd))
                .ForMember(dest => dest.NagsPrefixDesc, opt => opt.MapFrom(src => src.ParmDesc))
                .ForMember(dest => dest.ActiveInd, opt => opt.MapFrom(src => src.ActiveInd));
            CreateMap<TlVendor, VendorViewModel>()
                .ForMember(dest => dest.VendorCd, opt => opt.MapFrom(src => src.VendorCd));
            CreateMap<ValidParm, ColorViewModel>()
                .ForMember(dest => dest.ColorCd, opt => opt.MapFrom(src => src.ParmCd))
                .ForMember(dest => dest.ColorName, opt => opt.MapFrom(src => src.ParmDesc));
            CreateMap<ValidParm, HardWareViewModel>()
                .ForMember(dest => dest.HardwareCd, opt => opt.MapFrom(src => src.ParmCd))
                .ForMember(dest => dest.Hardware, opt => opt.MapFrom(src => src.ParmDesc));
            CreateMap<string, HardWareViewModel>()
                .ForMember(dest => dest.HardwareCd, opt => opt.MapFrom(src => src));
            CreateMap<string, MarketingBrandViewModel>()
                .ForMember(dest => dest.MarketingBrandCd, opt => opt.MapFrom(src => src));
            CreateMap<TlSundryPart, SundryMarketViewModel>()
                .ForMember(dest => dest.Part_UID_No, opt => opt.MapFrom(src => src.PartUidNo))
                .ForMember(dest => dest.Sundry_Part_No, opt => opt.MapFrom(src => src.SundryPartNo))
                .ForMember(dest => dest.Arg_Part_No, opt => opt.MapFrom(src => src.ArgPartNo));

            CreateMap<VwTlActiveBranches, ActiveBranchesViewModel>();
            CreateMap<VwTlAreaRegion, AreaRegionViewModel>();
            CreateMap<VwTlArea, AreaViewModel>();
            CreateMap<ValidParm, InvoiceFormatParmViewModel>()
                .ForMember(dest => dest.InvoiceCd, opt => opt.MapFrom(src => src.ParmCd))
                .ForMember(dest => dest.InvoiceDesc, opt => opt.MapFrom(src => src.ParmDesc));

            CreateMap<TlPackersProdsetting, PackersSettingViewModel>();
            CreateMap<TlPackersProjection, PackersProjectionViewModel>();
            CreateMap<PackersProjectionViewModel, TlPackersProjection>();
            CreateMap<TlCustOrderHist, OrderAltHeaderViewModel>();
            CreateMap<TlCustOrderPartHist, TlCustOrderPart>();
            CreateMap<TlCustOrderCmntHist, TlCustOrderCmnt>();
            CreateMap<TlCustOrderHist, TlCustOrder>();
            CreateMap<TlCustOrderProfileHist, TlCustOrderProfile>();
            CreateMap<TlCustOrderExportHist, TlCustOrderExport>();
            CreateMap<TlAcre, AcreViewModel>()
                .ForMember(dest => dest.ArNo, opt => opt.MapFrom(src => src.ArNo))
                .ForMember(dest => dest.BillingTerms, opt => opt.MapFrom(src => src.CbPaymtTermsCd))
                .ForMember(dest => dest.CreditMgrName, opt => opt.MapFrom(src => src.CreditMgrNm)) 
                .ForMember(dest => dest.OverallCreditLimit, opt => opt.MapFrom(src => src.OverallCreditLimit));
            CreateMap<VwPartInventory, PartsInventoryViewDetails>();
            CreateMap<OrderCommentsViewModel, TlCustOrderCmnt>();
            CreateMap<VwOemPartInventory, PartsInventoryViewDetails>();
            CreateMap<VwOemParts, PartsInventoryViewDetails>();
            CreateMap<TlHeavytruckPartXref, HeavytruckPartXref>();
            CreateMap<TlCustomerComments, CustomerComments>();
            CreateMap<CustomerComments, TlCustomerComments>();
            
            CreateMap<TlCustOrder, OptimizeOrderViewModel>()
                .ForMember(dest => dest.ORDERINFO, opt => opt.MapFrom(src => JoinStr(src.OrderInformation)))
                .ForMember(dest => dest.SCHEDULEDT, opt => opt.MapFrom(src => src.ScheduleDt))
                .ForMember(dest => dest.DELIVERYDT, opt => opt.MapFrom(src => src.DeliveryDt))
                 .ForMember(dest => dest.ORDERNO, opt => opt.MapFrom(src => src.OrderNo))
                .ForMember(dest => dest.CUSTNM, opt => opt.MapFrom(src => src.ShipToCustNm))
                .ForMember(dest => dest.CITYNM, opt => opt.MapFrom(src => src.ShipToCityNm))
                 .ForMember(dest => dest.ESTIMATEDPACKERS, opt => opt.MapFrom(src => src.EstimatedPackers))
                .ForMember(dest => dest.AimbocsProcessing, opt => opt.MapFrom(src => src.AimbocsProcessing))
                 .ForMember(dest => dest.ORDERWGT, opt => opt.MapFrom(src => src.OrderWgt))
                 .ForMember(dest => dest.ORDERSTATUSCD, opt => opt.MapFrom(src => src.OrderStatusCd))
                 .ForMember(dest => dest.TOPSCODE, opt => opt.MapFrom(src => src.EosSourceFileName))
                  .ForMember(dest => dest.DUEDATE, opt => opt.MapFrom(src => src.RequestedDt))
                .ForMember(dest => dest.ORDERPALLETQTY, opt => opt.MapFrom(src => src.OrderPalletQty));



        }
        private List<string> JoinStr(string input)
        {
            List<string> res = new List<string>();
            if (String.IsNullOrEmpty(input))
                return res;
            else
            {
                res = input.Split(',').ToList();
                return res;
            }
        }

        private string ReturnYesNo(bool? value)
        {
            return value == null ? null : (bool)value ? "Y" : "N";
        }

        private bool? ReturnTrueFalse(string value)
        {
            return value == null ? null : value == "Y" ? true : false;
        }
        private int? ReturnOneZero(string value)
        {
            return value == null ? null : value == "Y" ? 1 : 0;
        }

        public DateTime ConvertToEasternTime(DateTime inputDt)
        {
            try
            {
                TimeZoneInfo easternZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
                DateTime easternTime = TimeZoneInfo.ConvertTime(inputDt, easternZone);
                return easternTime;
            }
            catch (TimeZoneNotFoundException ex)
            {
                TimeZoneInfo easternZone = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
                DateTime easternTime = TimeZoneInfo.ConvertTime(inputDt, easternZone);
                return easternTime;
            }
        }
    }
}