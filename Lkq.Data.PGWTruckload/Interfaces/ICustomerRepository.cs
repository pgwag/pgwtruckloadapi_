using Lkq.Models.PGWTruckload;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Lkq.Data.PGWTruckload.Interfaces
{
    public interface ICustomerRepository
    {
        Task<IEnumerable<ValidParm>> GetLeadTimeName(string leadTimeId, string ValidLeadTimeValue);
        Task<IEnumerable<TlCustomerShipto>> GetCustomersShiptoListAsync(long custNo);
        Task<IEnumerable<TlCustomerShipto>> GetCustomersShiptoListAsync(string keyword);
        Task<IEnumerable<TlCustOrder>> GetCustomerOrderByCustomerIdAsync(long custNo);
        Task<IEnumerable<TlCustOrderHist>> GetCustomerOrderHistoryByCustomerId(long custNo);
        Task<IEnumerable<TlCustomer>> GetCustomersByCustNo(long custNo);
        Task<IEnumerable<TlCustomer>> GetCustomersByKeyword(string keyword);
        Task<TlCustomer> GetCustomerById(long id);
        Task<IEnumerable<ValidParm>> GetParamsByParamName(string paramName);
        Task<TlCustomerShipto> GetShipToCustomer(long customerId);
        Task<IEnumerable<TlCustomerShipto>> GetShipToCustomersByCustNo(long custNo);
        Task<TlCustomerShipto> GetShipToCustomersById(long shipToNo);
        Task<IEnumerable<TlCustOrder>> GetCustomerOrderByShipToIdAsync(long number);
        Task<IEnumerable<TlCustOrderHist>> GetCustomerOrderHistoryByShipToId(long number);
        Task<IEnumerable<TlCustomerShipto>> GetShipToCustomer(long masterCustomerId, long shipTOcustomerId);
        Task<IEnumerable<TlCustomerShipto>> GetShipToCustomer(long masterCustomerId, string keyword);
        Task<TlAcre> GetCustomersAcreDetails(long arNumber);
        Task<IEnumerable<TlCustomer>> GetGeneralCustomerByMasterCustomerId(long masterCustomerId, long generalCustomerId);
        Task<IEnumerable<TlCustomer>> GetGeneralCustomerByMasterCustomerId(long masterCustomerId, string keyWord);
        Task<IEnumerable<TlCustomer>> GetGeneralCustomerByMasterCustomerId(long masterCustomerId);
        Task<TlCustomerExport> GetCustomersExportDetails(long shiptoNumber);
        Task<IEnumerable<ValidParm>> GetAllParamsList();
        Task<IEnumerable<TlCustomer>> GetAllCustomerList();
        Task<IEnumerable<Zipcode>> GetZipcodeByID(string zipCode);
        Task<bool> SaveCustomerDetails(TlCustomer model);
        Task<bool> UpdateCustomer(TlCustomer customer);
        Task<bool> UpdateShipToCustomer(TlCustomerShipto customer);
        Task<bool> SaveShiptoCustomerDetails(TlCustomerShipto model);
        Task<bool> SaveShiptoExportCustomerDetails(TlCustomerExport model);
        Task<bool> UpdateShiptoExportCustomerDetails(TlCustomerExport model);
        Task<TlCustomerExport> GetCustomersExportDetailsAsNoTrack(long shiptoNumber);
        Task<bool> SaveReDirectListDetails(TlCustomerRedirect model);
        Task<bool> UpdateReDirectList(TlCustomerRedirect reDirectList);
        Task<bool> DeleteReDirectList(TlCustomerRedirect reDirectList);
        Task<IEnumerable<TlCustomerRedirect>> GetReDirectListByShiptoNo(long shipToNo);
        Task<IEnumerable<TlCustomerNoteType>> GetAllCustomerNoteTypeList();
        Task<IEnumerable<TlCustomerNoteXref>> GetCustomerNoteMasterDetails(long custNo);
        Task<IEnumerable<TlCustomerNoteXref>> GetMasterAndShipTOCustomerNotes(long custNo, long shipToNo);
        Task<IEnumerable<TlCustomerNotes>> GetRBCCustomerNoteDetails();
        Task<IEnumerable<TlCustomerNotes>> GetCustomerNoteDetails();
        Task<IEnumerable<TlCustomerNoteXref>> GetCustomerNoteMasterDetailsByCustNoteId(long custNoteId);
        Task<TlCustomerAversion> GetCustomerAversionDetails(long aversionId);
        Task<IEnumerable<TlCustomerAversion>> GetCustomerAversionDetails();
        Task<IEnumerable<TlCustomerAversionXref>> GetCustomerAversionMasterDetailsByCustAversionId(long custAversionId);
        Task<IEnumerable<TlCustomerAversionXref>> GetCustomerAversionMasterDetails(long custNo);
        Task<IEnumerable<TlCustomerAversionXref>> GetAversionXref(long custNo, long shiptoNo);
        Task<IEnumerable<TlCustomerAversion>> GetAllAversionList();

        // Task<TlCustomerNote> GetCustomerNoteByCustNo();
        Task<bool> SaveCustomerNotes(TlCustomerNotes model);
        Task<bool> SaveCustomerNotesXref(TlCustomerNoteXref model);
        Task<bool> UpdateCustomerNotes(TlCustomerNotes custNotes);
        Task<bool> DeleteCustomerNote(TlCustomerNotes custNotes);
        Task<bool> DeleteCustomerNoteXref(TlCustomerNoteXref custNotes);

        Task<bool> SaveCustomerAversion(TlCustomerAversion model);
        Task<bool> SaveCustomerAversionXref(TlCustomerAversionXref model);
        Task<IEnumerable<TlCustOrder>> GetOrdersByCustNo(long custNo);
        Task<IEnumerable<TlCustOrder>> GetOrdersByCustNo(List<long> custNos);
        Task<IEnumerable<TlCustOrder>> GetOrdersByShipToNo(List<long> shipToNos);

        //Task<IEnumerable<TlCustomerShiptoNote>> GetCustomerShiptoNotesDetails(long shiptoNo);
        //Task<IEnumerable<TlCustomerNoteXref>> GetCustomerNofromNotes(long custNo);
        //Task<IEnumerable<TlCustomerNote>> GetCustomerNoteDetails(int CustNoteId);

        //Task<IEnumerable<TlCustomer>> GetActiveCustomersByCustNo(int custNo);
        //Task<IEnumerable<TlCustomer>> GetActiveGeneralCustomerByMasterCustomerId(int masterCustomerId);
        //Task<IEnumerable<TlCustomerShipto>> GetActiveShipToCustomer(int masterCustomerId, int shipTocustomerId);
        //Task<bool> SaveCustomerShiptoNotes(TlCustomerShiptoNote model);
        //Task<bool> UpdateCustomerShiptoNotes(TlCustomerShiptoNote shipNotes);
        //Task<bool> DeleteCustomerShiptoNote(TlCustomerShiptoNote custNotes);
        Task<IEnumerable<TlCustAversion>> GetAllCustomerAversionList(long custNO);


        //Task<bool> SaveCustomerAversion(TlCustAversion model);
        Task<bool> UpdateCustomerAversion(TlCustomerAversion custAversion);
        Task<bool> DeleteCustomerAversion(TlCustomerAversion custAvers);
        Task<bool> DeleteCustomerAvesionXref(TlCustomerAversionXref custAversion);
        Task<bool> UpdateCustomerOrderStatus(TlCustOrder custId);
        Task<IEnumerable<TlCountry>> GetCountryList();
        Task<IEnumerable<TlState>> GetStateList(int countryId);
        Task<IEnumerable<TlState>> GetStateByCode(string stateId);
        Task<IEnumerable<TlState>> GetStateById(int stateId);
        Task<IEnumerable<TlState>> GetStateCdByName(string stateNm);
        Task<IEnumerable<TlCountry>> GetCountryById(int countryId);
        Task<IEnumerable<TlCountry>> GetCountryByName(string countryName);

        Task<bool> UpdateCustomerStatus(TlCustomer cusObj);
        Task<bool> UpdateShiptoStatus(TlCustomerShipto shiptoObj);
        Task<long> GetMaxCustNo();
        Task<long> GetMaxShipToNo(long masterCustomerId);

        Task<bool> UpdateShiptoStatus(IEnumerable<TlCustomerShipto> shipToCustomers);
        Task<IEnumerable<TlCustomerShipto>> GetShipToCustomersByKeyword(string keyword, string duplateKeyword);
        Task<IEnumerable<VwTlDotCode>> GetDOTNumbers();
        Task<IEnumerable<TlGlassPart>> GetGlassParts(string NagsPrefix);
        Task<IEnumerable<TlVendor>> GetVendors();
        Task<IEnumerable<TlCountry>> GetCountryByCd(string countryCd);
        Task<IEnumerable<TlSundryPart>> GetSundryParts(string SundryPart);
        Task<IEnumerable<TlGlassPart>> GetGlassParts(string NagsPrefix, string NagsNo);
        Task<IEnumerable<TlGlassPart>> GetGlassParts(string NagsPrefix, string NagsNo, string ColorCd);
        Task<IEnumerable<TlGlassPart>> GetGlassParts(string NagsPrefix, string NagsNumber, string ColorCd, string HardwareInd);
        Task<IEnumerable<TlGlassPart>> GetGlassParts(string NagsPrefix, string NagsNumber, string ColorCd, string HardwareInd, string Vendor, string MarketingBrand);
        Task<IEnumerable<TlGlassPart>> GetGlassParts(List<int> lstVendorPartNos);

        Task<IEnumerable<TlSundryPart>> GetSundryParts(string SundryPart, string Vendor, string DOTNumber);
        Task<IEnumerable<TlVendorPart>> GetVendorParts(string VendorCd);
        public Task<IEnumerable<ValidParm>> GetValidParmValues(string keyword, string searchParameter);
        Task<IEnumerable<VwTlActiveBranches>> GetActiveBranches();
        Task<IEnumerable<VwTlAreaRegion>> GetAreaRegion();
        Task<IEnumerable<VwTlArea>> GetArea();
        Task<IEnumerable<VwTlActiveBranches>> GetBranchGeoAreaByAreaNo(long areaNo);
        Task<IEnumerable<VwTlAreaRegion>> GetAreaGeoZoneByRegionId(string regionCd);
        Task<IEnumerable<VwTlArea>> GetAreaGeoAreaByRegionId(string areaCd);
        Task<IEnumerable<ValidParm>> GetInvoiceFormatByparmCd(string parmCd, string parm);
        Task<IEnumerable<TlVendorPart>> GetVendorParts(List<int> PartUIDNos);
        Task<IEnumerable<VwTlPartVendorDot>> GetPartsByDOTCode(string DOTCode);
        Task<IEnumerable<Zipcode>> GetCityCdByCityName(string cityName);
        Task<IEnumerable<TlCustomerAversion>> GetCustomerAversionDetails(List<long> AversionIds);
        Task <TlAcre>GetARNo(long arNo);
        Task<IEnumerable<TlState>> GetStates(List<string> states);
        //  Task<IEnumerable<TlState>> GetStateByCode(string stateCd);
        Task<IEnumerable<TlCustomerComments>> GetCustomerComments(long shipToNo);
        Task<bool> SaveCustomerComments(TlCustomerComments comments);
        Task<bool> UpdateCustomerComments(TlCustomerComments comments);
    }
}
