using Lkq.Core.PGWTruckload.Enum;
using Lkq.Models.PGWTruckload;
using Lkq.Utilities.PGWTruckload.Paging;
using Lkq.ViewModel.PGWTruckload;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Lkq.Core.PGWTruckload.Interfaces
{
    public interface ICustomerEngine
    {
        Task<IEnumerable<CustomerShipToViewModel>> GetCustomerShiptoDetails(int id);
        Task<CustomerSummary> GetCustomerSummaryById(long customerId, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn, CustomerSummaryItem filters, bool onlyActive);
        Task<CustomerSummary> GetCustomerSummaryByKeyword(string keyword, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn, CustomerSummaryItem filters, bool onlyActive);
        Task<CustomerDetailsViewModel> ViewCustomerDetails(long custId);
        Task<CustomerHistoryViewModel> ViewCustomerHistoryDetails(long custId);
        Task<SparesViewModel> GetSpares(long customerId);
        Task<CustomerSummary> GetShipToSummary(long masterCustomerId, long shipTOcustomerId, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn, CustomerSummaryItem filters);
        Task<CustomerSummary> GetShipToSummary(long masterCustomerId, string keyword, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn, CustomerSummaryItem filters);
        Task<CustomerProfileViewModel> ViewCustomerProfile(long CustomerId);
        Task<IEnumerable<SICCodeViewModel>> GetSICList();
        Task<IEnumerable<string>> GetOrderTypeList();
        Task<IEnumerable<LeadTimeViewModel>> GetLeadTimeList();
        Task<string> SaveCustomerDetails(CustomerViewModel oCusttDetails);
        Task<List<CountryViewModel>> GetCountryList();
        Task<List<StateViewModel>> GetStateList(string countryCd);
        Task<CustomerViewModel> GetCustomerDetails(long customerId);
        Task<string> SaveShiptoCustomerDetails(CustomerShipToViewModel oCusttDetails);
        Task<IEnumerable<SalesPersonViewModel>> GetSalesManNumberList();
        Task<List<TaxRateCodeViewModel>> GetTaxRateCodeList();
        Task<List<StateTaxViewModel>> GetStateForTaxList();
        Task<List<AltTaxCodeViewModel>> GetAltTaxCodeList();
        Task<List<AltExemptViewModel>> GetAltExemptCodeList();
        Task<List<TaxableFlagViewModel>> GetTaxableFlag();
        Task<List<ExemptRateCodeViewModel>> GetExemptRateCodeList();
        Task<IEnumerable<ZipCodeViewModel>> GetZipcodeStates(string zipCode);
        Task<bool> UpdateCustomerDetails(CustomerViewModel customerDetails);
        Task<bool> UpdateCustomerShipToDetails(CustomerShipToViewModel customerDetails);
        Task<ActiveDeactiveCustomerValidationViewModel> ActiveDeactiveCustValidation(long custId, int shipTocustomerId = 0);
        Task<List<ContainerTypeViewModel>> GetContainerTypes();
        Task<List<FreightPaymentViewModel>> GetFreightPayments();
        Task<List<CustomerTypeViewModel>> GetCustomerType();
        Task<bool> SaveReDirectList(RedirectListViewModel oCusttList, bool Isvalid);
        Task<bool> UpdateReDirectListDetails(RedirectListViewModel reDirectDetails);
        Task<bool> DeleteReDirectListDetails(RedirectListViewModel reDirectDetails);
        Task<IEnumerable<ReDirectTOPSCodeViewModel>> GetTOPSCodeList();
        Task<RedirectSummary> GetReDirectListDetails(long shipToNo, SortingOrderEnum sortOrder, string sortColumn);
        Task<IEnumerable<CustomerNotesTypeListViewModel>> GetCustomerNotesTypeList();
        //Task<IEnumerable<CustomerShiptoNoteViewModel>> GetCustomerShiptoNotes(long shiptoNo);
        Task<CustomerAversionSummary> GetCustomerAversion(long custNo, CustomerAversionFilterViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        Task<string> SaveCustomerAversion(CustAversionViewModel oCustNote);
        Task<string> UpdateCutomerAversion(CustAversionViewModel custNotes);
        Task<bool> DeleteCustomerAversion(CustAversionViewModel avrson);

        Task<bool> SaveCustomerNotes(CustomerNoteViewModel oCustNote);
        Task<bool> UpdateCutomerNotes(CustomerNoteViewModel custNotes);
        Task<bool> DeleteCustomerNotes(CustomerNoteViewModel reDirectDetails);

        Task<UpdateResponse> UpdateDeactivateStatus(int custId, StatusFlag sortOrder);

        Task<IEnumerable<NagsPrefixViewModel>> GetNagsPrefixList(string VendorCd);
        Task<IEnumerable<string>> GetNagsNumbers(string NagsPrefix, string VendorCd);
        Task<IEnumerable<ColorViewModel>> GetColorList(string NagsPrefix, string NagsNo, string VendorCd);
        Task<IEnumerable<DOTNumberViewModel>> GetDOTNumberList();
        Task<IEnumerable<SundryMarketViewModel>> GetSundryMarketList(string Sundrypart, string VendorCd);
        Task<DuplateCustomerPromptViewModel> CheckCustomerKeyword(string keyword, bool isDuplateCheck);
        Task<bool> CheckCustomerCanBeActivated(int custId);
        Task<CustomerNoteSummary> GetCustomerNotes(long custNo, CustomerNotesSummaryItem filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        Task<IEnumerable<VendorViewModel>> GetVendorList(PartType partType, string NagsPrefix, string NagsNumber, string ColorCd, string HardwareInd, string MarketingBrand, string SundryPartNo);
        Task<IEnumerable<HardWareViewModel>> GetHardwareList(string NagsPrefix, string NagsNumber, string ColorCd, string VendorCd);
        Task<IEnumerable<MarketingBrandViewModel>> GetMarketingBrandList(string NagsPrefix, string NagsNumber, string ColorCd, string HardwareInd, string VendorCd);
        Task<IEnumerable<ActiveBranchesViewModel>> GetActiveBranches();
        Task<IEnumerable<AreaRegionViewModel>> GetAreaRegion();
        Task<IEnumerable<AreaViewModel>> GetArea();
        Task<IEnumerable<InvoiceFormatParmViewModel>> GetInvoiceFormat();
        Task<AcreViewModel> ARNoDetails(long arNo);
        public Task<List<ValidParm>> GetValidParmValues(string keyword, string searchParameter);
        Task<CustomerComments> GetCustomerComments(long shipToNo);
        Task<bool> SaveCustomerComments(CustomerComments custComments);
    }
}
