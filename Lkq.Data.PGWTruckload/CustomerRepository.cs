using Lkq.Data.PGWTruckload.Interfaces;
using Lkq.Models.PGWTruckload;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace Lkq.Data.PGWTruckload
{
    public class CustomerRepository : ICustomerRepository

    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidParmCache _validParmCache;
        //private readonly ILogger<CustomerRepository> _logger;
        public CustomerRepository(IUnitOfWork unitOfWork, IValidParmCache validParmCache)
        {
            this._unitOfWork = unitOfWork;
            this._validParmCache = validParmCache;
        }
        public async Task<IEnumerable<TlCustomerShipto>> GetCustomersShiptoListAsync(long custNo)
        {
            return await _unitOfWork.Repository<TlCustomerShipto>().FindAllAsync(x => x.CustNo == custNo);
        }
        public async Task<IEnumerable<TlCustomerShipto>> GetCustomersShiptoListAsync(string keyword)
        {
            return await _unitOfWork.Repository<TlCustomerShipto>().FindAllAsync(x => x.OldShipToNo.StartsWith(keyword.ToUpper())); // we know that OldSHiptoNo are in CAPS in the DB
        }
        public async Task<IEnumerable<TlCustOrder>> GetCustomerOrderByCustomerIdAsync(long custNo)
        {
            return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(x => x.CustNo == custNo);
        }
        public async Task<IEnumerable<TlCustOrderHist>> GetCustomerOrderHistoryByCustomerId(long custNo)
        {
            return await _unitOfWork.Repository<TlCustOrderHist>().FindAllAsync(x => x.CustNo == custNo);
        }
        public async Task<IEnumerable<TlCustomer>> GetCustomersByCustNo(long custNo)
        {
            return await _unitOfWork.Repository<TlCustomer>().FindAllAsync(x => x.CustNo == custNo);
        }
        public async Task<IEnumerable<TlCustomerShipto>> GetShipToCustomersByCustNo(long custNo)
        {
            return await _unitOfWork.Repository<TlCustomerShipto>().FindAllAsync(x => x.ShipToNo == custNo);
        }
        public async Task<TlCustomerShipto> GetShipToCustomersById(long shipToNo)
        {
            return await _unitOfWork.Repository<TlCustomerShipto>().GetByIdAsync(shipToNo);
        }
        public async Task<IEnumerable<TlCustomer>> GetCustomersByKeyword(string keyword)
        {
            return await _unitOfWork.Repository<TlCustomer>().FindAllAsync(x => x.OldCustNo.StartsWith(keyword.ToUpper())); // we know that OldCustNo are in CAPS int eh DB
        }
        public async Task<TlCustomer> GetCustomerById(long id)
        {
            return await _unitOfWork.Repository<TlCustomer>().GetByIdAsync(id);
        }
        public async Task<IEnumerable<ValidParm>> GetParamsByParamName(string paramName)
        {
            return (await _validParmCache.GetAllAsync()).Where(x => paramName != null && string.Equals(x.ParmNm, paramName, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        public async Task<TlCustomerShipto> GetShipToCustomer(long customerId)
        {
            return await _unitOfWork.Repository<TlCustomerShipto>().GetByIdAsync(customerId);
        }
        public async Task<IEnumerable<TlCustomerShipto>> GetShipToCustomer(long masterCustomerId, long shipTOcustomerId)
        {
            return await _unitOfWork.Repository<TlCustomerShipto>().FindAllAsync(x => x.CustNo == masterCustomerId && (x.ShipToNo == shipTOcustomerId || shipTOcustomerId == 0));
        }
        public async Task<IEnumerable<TlCustomerShipto>> GetShipToCustomer(long masterCustomerId, string keyword)
        {
            return await _unitOfWork.Repository<TlCustomerShipto>().FindAllAsync(x => x.CustNo == masterCustomerId && x.OldShipToNo.StartsWith(keyword));
        }
        public async Task<IEnumerable<TlCustOrder>> GetCustomerOrderByShipToIdAsync(long custNo)
        {
            return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(x => x.ShipToNo == custNo);
        }
        public async Task<IEnumerable<TlCustOrderHist>> GetCustomerOrderHistoryByShipToId(long custNo)
        {
            return await _unitOfWork.Repository<TlCustOrderHist>().FindAllAsync(x => x.ShipToNo == custNo);
        }
        public async Task<TlAcre> GetCustomersAcreDetails(long arNumber)
        {
            return await _unitOfWork.Repository<TlAcre>().GetByIdAsync(arNumber);
        }
        public async Task<IEnumerable<TlCustomer>> GetGeneralCustomerByMasterCustomerId(long masterCustomerId, long generalCustomerId)
        {
            // General Customers are present in the Table TL_Customer which contains both Master and General Customer Numbers 
            return await _unitOfWork.Repository<TlCustomer>().FindAllAsync(x => (x.MasterCustNo == masterCustomerId && x.CustNo != masterCustomerId) && (x.CustNo == generalCustomerId || masterCustomerId == 0));
        }
        public async Task<IEnumerable<TlCustomer>> GetGeneralCustomerByMasterCustomerId(long masterCustomerId, string keyword)
        {
            // General Customers are present in the Table TL_Customer which contains both Master and General Customer Numbers 
            return await _unitOfWork.Repository<TlCustomer>().FindAllAsync(x => (x.MasterCustNo == masterCustomerId && x.CustNo != masterCustomerId) && (x.OldCustNo.StartsWith(keyword) || keyword == ""));
        }
        public async Task<IEnumerable<TlCustomer>> GetGeneralCustomerByMasterCustomerId(long masterCustomerId)
        {
            // General Customers are present in the Table TL_Customer which contains both Master and General Customer Numbers 
            return await _unitOfWork.Repository<TlCustomer>().FindAllAsync(x => x.MasterCustNo == masterCustomerId && x.CustNo != masterCustomerId);
        }
        public async Task<TlCustomerExport> GetCustomersExportDetails(long shiptoNumber)
        {
            return await _unitOfWork.Repository<TlCustomerExport>().GetByIdAsync(shiptoNumber);
        }
        public async Task<TlCustomerExport> GetCustomersExportDetailsAsNoTrack(long shiptoNumber)
        {
            return await _unitOfWork.Repository<TlCustomerExport>().GetByTrackIdAsync(x => x.ShipToNo == shiptoNumber);
        }
        public async Task<IEnumerable<ValidParm>> GetAllParamsList()
        {
            return await _validParmCache.GetAllAsync();
        }
        public async Task<IEnumerable<ValidParm>> GetLeadTimeName(string leadTimeId, string ValidLeadTimeValue)
        {
            return (await _validParmCache.GetAllAsync()).Where(x => x.ParmCd == leadTimeId && x.ParmNm == ValidLeadTimeValue).ToList();
        }
        public async Task<IEnumerable<TlCustomer>> GetAllCustomerList()
        {
            try
            {
                return await _unitOfWork.Repository<TlCustomer>().FindAllAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<IEnumerable<TlCustomerNoteType>> GetAllCustomerNoteTypeList()
        {
            return await _unitOfWork.Repository<TlCustomerNoteType>().FindAllAsync();
        }
        public async Task<IEnumerable<TlCustAversion>> GetAllCustomerAversionList(long custNO)
        {
            return await _unitOfWork.Repository<TlCustAversion>().FindAllAsync(x => x.CustNo == custNO);
        }
        public async Task<IEnumerable<TlCustShiptoAversion>> GetAllShiptoAversionList(long shipNo)
        {
            return await _unitOfWork.Repository<TlCustShiptoAversion>().FindAllAsync(x => x.ShipToNo == shipNo);
        }
        public async Task<IEnumerable<TlCustomerRedirect>> GetReDirectListByShiptoNo(long shipToNo)
        {
            return await _unitOfWork.Repository<TlCustomerRedirect>().FindAllAsync(x => x.ShipToNo == shipToNo);
        }

        public async Task<IEnumerable<TlCustomerNoteXref>> GetCustomerNoteMasterDetailsByCustNoteId(long custNoteId)
        {
            return await _unitOfWork.Repository<TlCustomerNoteXref>().FindAllAsync(x => x.CustNoteId == custNoteId);
        }

        public async Task<IEnumerable<TlCustomerNoteXref>> GetCustomerNoteMasterDetails(long custNo)
        {
            return await _unitOfWork.Repository<TlCustomerNoteXref>().FindAllAsync(x => x.CustNo == custNo || x.ShipToNo == custNo);
        }
        public async Task<IEnumerable<TlCustomerNoteXref>> GetMasterAndShipTOCustomerNotes(long custNo, long shipToNo)
        {
            return await _unitOfWork.Repository<TlCustomerNoteXref>().FindAllAsync(x => x.CustNo == custNo || x.ShipToNo == shipToNo);
        }
        public async Task<IEnumerable<TlCustomerAversionXref>> GetCustomerAversionMasterDetails(long custNo)
        {
            return await _unitOfWork.Repository<TlCustomerAversionXref>().FindAllAsync(x => x.CustNo == custNo || x.ShipToNo == custNo);
        }

        public async Task<IEnumerable<TlCustomerAversionXref>> GetAversionXref(long custNo, long shiptoNo)
        {
            return await _unitOfWork.Repository<TlCustomerAversionXref>().FindAllAsync(x => x.CustNo == custNo || x.ShipToNo == shiptoNo);
        }

        public async Task<IEnumerable<TlCustomerNotes>> GetRBCCustomerNoteDetails()
        {
            return await _unitOfWork.Repository<TlCustomerNotes>().FindAllAsync(x => x.NoteTypeId == 4);
        }

        public async Task<IEnumerable<TlCustomerAversion>> GetAllAversionList()
        {
            return await _unitOfWork.Repository<TlCustomerAversion>().FindAllAsync(x => x.ActiveStatus == "Y");
        }
        public async Task<IEnumerable<TlCustomerAversionXref>> GetCustomerAversionMasterDetailsByCustAversionId(long custAversionId)
        {
            return await _unitOfWork.Repository<TlCustomerAversionXref>().FindAllAsync(x => x.CustAversionId == custAversionId);
        }
        public async Task<TlCustomerAversion> GetCustomerAversionDetails(long aversionId)
        {
            return await _unitOfWork.Repository<TlCustomerAversion>().GetByIdAsync(aversionId);
        }
        public async Task<IEnumerable<TlCustomerNotes>> GetCustomerNoteDetails()
        {
            return await _unitOfWork.Repository<TlCustomerNotes>().FindAllAsync();
        }
        public async Task<IEnumerable<TlCustomerAversion>> GetCustomerAversionDetails()
        {
            return await _unitOfWork.Repository<TlCustomerAversion>().FindAllAsync();
        }
        public async Task<IEnumerable<TlCustomerAversion>> GetCustomerAversionDetails(List<long> AversionIds)
        {
            return await _unitOfWork.Repository<TlCustomerAversion>().FindAllAsync(x => AversionIds.Contains(x.CustAversionId));
        }
        //public async Task<IEnumerable<TlCustomerNote>> GetCustomerNoteByCustNo()
        //{
        //    return await _unitOfWork.Repository<TlCustomerNote>().FindAllAsync();
        //}

        public async Task<IEnumerable<TlCustomerShiptoNote>> GetCustomerShiptoNotesDetails(long shiptoNo)
        {
            return await _unitOfWork.Repository<TlCustomerShiptoNote>().FindAllAsync(x => x.ShipToNo == shiptoNo);
        }

        public async Task<IEnumerable<TlCustOrder>> GetOrdersByCustNo(long custNo)
        {
            return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(a => a.CustNo == custNo || a.ShipToNo == custNo);
        }
        //public async Task<IEnumerable<TlCustomer>> GetActiveCustomersByCustNo(int custNo)
        //{
        //    return await _unitOfWork.Repository<TlCustomer>().FindAllAsync(x => x.CustNo == custNo && x.ActiveInd == "Y");
        //}
        //public async Task<IEnumerable<TlCustomer>> GetActiveGeneralCustomerByMasterCustomerId(int masterCustomerId)
        //{
        //    // General Customers are present in the Table TL_Customer which contains both Master and General Customer Numbers 
        //    return await _unitOfWork.Repository<TlCustomer>().FindAllAsync(x => x.MasterCustNo == masterCustomerId && x.CustNo != masterCustomerId && x.ActiveInd == "Y");
        //}

        //public async Task<IEnumerable<TlCustomerShipto>> GetActiveShipToCustomer(int masterCustomerId, int shipTocustomerId)
        //{
        //    return await _unitOfWork.Repository<TlCustomerShipto>().FindAllAsync(x => x.CustNo == masterCustomerId && (x.ShipToNo == shipTocustomerId || shipTocustomerId == 0) && x.ActiveInd == "Y");
        //}

        //public async Task<bool> ActiveDeactiveShipToCustomer(TlCustomerShipto customer)
        //{
        //    //await _unitOfWork.Repository<TlCustomerShipto>().Update(model);
        //    //_unitOfWork.Complete();
        //    return true;
        //}

        //public async Task<bool> ActiveDeactiveCustomer(string customer)
        //{
        //    await _unitOfWork.Repository<TlCustomerShipto>().UpdateAsync(x => x.);
        //    //_unitOfWork.Complete();
        //    return true;
        //}

        public async Task<IEnumerable<Zipcode>> GetZipcodeByID(string zipCode)
        {
            return await _unitOfWork.Repository<Zipcode>().FindAllAsync(x => x.ZipCd == zipCode);
        }

        public async Task<bool> SaveCustomerDetails(TlCustomer customer)
        {
            try
            {
                await _unitOfWork.Repository<TlCustomer>().AddAsync(customer);
                _unitOfWork.Complete();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<bool> UpdateCustomer(TlCustomer customer)
        {
            try
            {
                await _unitOfWork.Repository<TlCustomer>().UpdateAsync(customer);
                _unitOfWork.Complete();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public async Task<bool> UpdateShipToCustomer(TlCustomerShipto customer)
        {
            await _unitOfWork.Repository<TlCustomerShipto>().UpdateAsync(customer);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<bool> SaveShiptoCustomerDetails(TlCustomerShipto model)
        {
            try
            {
                await _unitOfWork.Repository<TlCustomerShipto>().AddAsync(model);
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<bool> SaveShiptoExportCustomerDetails(TlCustomerExport model)
        {
            try
            {
                await _unitOfWork.Repository<TlCustomerExport>().AddAsync(model);
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<bool> UpdateShiptoExportCustomerDetails(TlCustomerExport model)
        {
            try
            {
                await _unitOfWork.Repository<TlCustomerExport>().UpdateAsync(model);
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<bool> SaveReDirectListDetails(TlCustomerRedirect model)
        {
            await _unitOfWork.Repository<TlCustomerRedirect>().AddAsync(model);
            _unitOfWork.Complete();
            return true;
        }

        public async Task<bool> UpdateReDirectList(TlCustomerRedirect reDirectList)
        {
            await _unitOfWork.Repository<TlCustomerRedirect>().UpdateAsync(reDirectList);
            _unitOfWork.Complete();
            return true;
        }

        public async Task<bool> DeleteReDirectList(TlCustomerRedirect reDirectList)
        {
            await _unitOfWork.Repository<TlCustomerRedirect>().RemoveAsync(reDirectList);
            _unitOfWork.Complete();
            return true;
        }

        public async Task<bool> SaveCustomerNotes(TlCustomerNotes model)
        {
            await _unitOfWork.Repository<TlCustomerNotes>().AddAsync(model);
            _unitOfWork.Complete();
            return true;
        }

        public async Task<bool> SaveCustomerNotesXref(TlCustomerNoteXref model)
        {
            await _unitOfWork.Repository<TlCustomerNoteXref>().AddAsync(model);
            _unitOfWork.Complete();
            return true;
        }

        public async Task<bool> UpdateCustomerNotes(TlCustomerNotes custNotes)
        {
            await _unitOfWork.Repository<TlCustomerNotes>().UpdateAsync(custNotes);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<bool> DeleteCustomerNote(TlCustomerNotes custNotes)
        {
            await _unitOfWork.Repository<TlCustomerNotes>().RemoveAsync(custNotes);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<bool> DeleteCustomerNoteXref(TlCustomerNoteXref custNotes)
        {
            await _unitOfWork.Repository<TlCustomerNoteXref>().RemoveAsync(custNotes);
            _unitOfWork.Complete();
            return true;
        }

        public async Task<bool> SaveCustomerShiptoNotes(TlCustomerShiptoNote model)
        {
            await _unitOfWork.Repository<TlCustomerShiptoNote>().AddAsync(model);
            _unitOfWork.Complete();
            return true;
        }

        public async Task<bool> UpdateCustomerShiptoNotes(TlCustomerShiptoNote shipNotes)
        {
            await _unitOfWork.Repository<TlCustomerShiptoNote>().UpdateAsync(shipNotes);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<bool> DeleteCustomerShiptoNote(TlCustomerShiptoNote custNotes)
        {
            await _unitOfWork.Repository<TlCustomerShiptoNote>().RemoveAsync(custNotes);
            _unitOfWork.Complete();
            return true;
        }

        public async Task<bool> SaveCustomerAversion(TlCustomerAversion model)
        {
            await _unitOfWork.Repository<TlCustomerAversion>().AddAsync(model);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<bool> SaveCustomerAversionXref(TlCustomerAversionXref model)
        {
            await _unitOfWork.Repository<TlCustomerAversionXref>().AddAsync(model);
            _unitOfWork.Complete();
            return true;
        }


        public async Task<bool> UpdateCustomerAversion(TlCustomerAversion custAversion)
        {
            await _unitOfWork.Repository<TlCustomerAversion>().UpdateAsync(custAversion);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<bool> DeleteCustomerAversion(TlCustomerAversion custAvers)
        {
            await _unitOfWork.Repository<TlCustomerAversion>().RemoveAsync(custAvers);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<bool> DeleteCustomerAvesionXref(TlCustomerAversionXref custAversion)
        {
            await _unitOfWork.Repository<TlCustomerAversionXref>().RemoveAsync(custAversion);
            _unitOfWork.Complete();
            return true;
        }

        public async Task<bool> SaveCustomerShiptoAversion(TlCustShiptoAversion model)
        {
            await _unitOfWork.Repository<TlCustShiptoAversion>().AddAsync(model);
            _unitOfWork.Complete();
            return true;
        }

        public async Task<bool> UpdateCustomerShiptoAversion(TlCustShiptoAversion custavr)
        {
            await _unitOfWork.Repository<TlCustShiptoAversion>().UpdateAsync(custavr);
            _unitOfWork.Complete();
            return true;
        }
        public async Task<bool> DeleteCustomerShiptoAversion(TlCustShiptoAversion custAvers)
        {
            await _unitOfWork.Repository<TlCustShiptoAversion>().RemoveAsync(custAvers);
            _unitOfWork.Complete();
            return true;
        }

        public async Task<bool> UpdateCustomerOrderStatus(TlCustOrder custOrder)
        {
            //await _unitOfWork.Repository<TlCustOrder>().RemoveAsync(custId);
            //_unitOfWork.Complete();
            return true;
        }

        public async Task<long> GetMaxCustNo()
        {
            long maxCustId = await _unitOfWork.Repository<TlCustomer>().GetMaxValue(x => x.MasterCustNo == x.CustNo, x => x.CustNo);
            return maxCustId;
        }

        public async Task<long> GetMaxShipToNo(long masterCustomerId)
        {
            var shipToCustId = await _unitOfWork.Repository<TlCustomerShipto>().GetMaxValue(x => x.CustNo == masterCustomerId, x => x.ShipToNo);
            return shipToCustId;
        }
        public async Task<IEnumerable<TlCountry>> GetCountryList()
        {
            return await _unitOfWork.Repository<TlCountry>().FindAllAsync();
        }

        public async Task<IEnumerable<TlState>> GetStateList(int countryId)
        {
            return await _unitOfWork.Repository<TlState>().FindAllAsync(x => x.CountryId == countryId);
        }

        public async Task<IEnumerable<TlState>> GetStateById(int stateId)
        {
            return await _unitOfWork.Repository<TlState>().FindAllAsync(x => x.StateId == stateId);
        }

        public async Task<IEnumerable<TlState>> GetStateCdByName(string stateNm)
        {
            return await _unitOfWork.Repository<TlState>().FindAllAsync(x => x.StateNm.ToUpper() == stateNm.ToUpper());
        }
        public async Task<IEnumerable<TlState>> GetStateByCode(string stateCd)
        {
            return await _unitOfWork.Repository<TlState>().FindAllAsync(x => x.StateCode == stateCd);
        }

        public async Task<IEnumerable<TlCountry>> GetCountryById(int countryId)
        {
            return await _unitOfWork.Repository<TlCountry>().FindAllAsync(x => x.CountryId == countryId);
        }
        public async Task<IEnumerable<TlCountry>> GetCountryByName(string countryName)
        {
            return await _unitOfWork.Repository<TlCountry>().FindAllAsync(x => x.CountryNm == countryName);
        }
        public async Task<IEnumerable<TlCountry>> GetCountryByCd(string countryCd)
        {
            return await _unitOfWork.Repository<TlCountry>().FindAllAsync(x => x.CountryCd == countryCd);
        }

        public async Task<bool> UpdateCustomerStatus(TlCustomer cusObj)
        {
            await _unitOfWork.Repository<TlCustomer>().UpdateAsync(cusObj);
            return true;
        }

        public async Task<bool> UpdateShiptoStatus(TlCustomerShipto shiptoObj)
        {
            await _unitOfWork.Repository<TlCustomerShipto>().UpdateAsync(shiptoObj);
            return true;
        }

        public async Task<bool> UpdateShiptoStatus(IEnumerable<TlCustomerShipto> shiptoObj)
        {
            try
            {
                await _unitOfWork.Repository<TlCustomerShipto>().UpdateRangeAsync(shiptoObj);
            }
            catch (Exception)
            {

            }
            return true;
        }

        public async Task<IEnumerable<TlCustomerShipto>> GetShipToCustomersByKeyword(string keyword, string duplateKeyword)
        {
            string custPrefix = keyword.Substring(0, 4);
            string duplatePrefix = duplateKeyword.Substring(0, 4);
            return await _unitOfWork.Repository<TlCustomerShipto>().FindAllAsync(x => x.OldShipToNo.Contains(custPrefix) || x.OldShipToNo.Contains(duplatePrefix));
        }

        public async Task<IEnumerable<VwTlDotCode>> GetDOTNumbers()
        {
            return await _unitOfWork.Repository<VwTlDotCode>().GetAllAsync();
        }

        public async Task<IEnumerable<TlGlassPart>> GetGlassParts(string NagsPrefix)
        {
            return await _unitOfWork.Repository<TlGlassPart>().FindAllAsync(x => x.NagsNo.Contains(NagsPrefix) && x.PartStatusCd != "D");
        }

        public async Task<IEnumerable<TlGlassPart>> GetGlassParts(string NagsPrefix, string NagsNumber)
        {
            return await _unitOfWork.Repository<TlGlassPart>().FindAllAsync(x => x.NagsNo.Contains(NagsPrefix) && x.NagsNo.Contains(NagsNumber) && x.PartStatusCd != "D");
        }

        public async Task<IEnumerable<TlGlassPart>> GetGlassParts(string NagsPrefix, string NagsNumber, string ColorCd)
        {
            return await _unitOfWork.Repository<TlGlassPart>().FindAllAsync(x => x.NagsNo.Contains(NagsPrefix) && x.NagsNo.Contains(NagsNumber) && x.ColorCd == ColorCd && x.PartStatusCd != "D");
        }

        public async Task<IEnumerable<TlGlassPart>> GetGlassParts(string NagsPrefix, string NagsNumber, string ColorCd, string HardwareInd)
        {
            return await _unitOfWork.Repository<TlGlassPart>().FindAllAsync(x => x.NagsNo.Contains(NagsPrefix) && x.NagsNo.Contains(NagsNumber) && x.ColorCd == ColorCd && x.HdweInd == HardwareInd && x.PartStatusCd != "D");
        }
        public async Task<IEnumerable<TlGlassPart>> GetGlassParts(List<int> lstVendorPartNos)
        {
            return await _unitOfWork.Repository<TlGlassPart>().FindAllAsync(x => lstVendorPartNos.Contains(x.PartUidNo) && x.PartStatusCd != "D");
        }
        public async Task<IEnumerable<TlVendor>> GetVendors()
        {
            return await _unitOfWork.Repository<TlVendor>().FindAllAsync();
        }

        public async Task<IEnumerable<TlSundryPart>> GetSundryParts(string SundryParts)
        {
            return await _unitOfWork.Repository<TlSundryPart>().FindAllAsync(x => x.SundryPartNo.Contains(SundryParts) && x.PartStatusCd != "D");
        }


        public async Task<IEnumerable<TlSundryPart>> GetSundryParts(string SundryParts, string DOTNumber, string Vendor)
        {
            // Need Clarifications verifying DOT Number. 
            return await _unitOfWork.Repository<TlSundryPart>().FindAllAsync(x => x.SundryPartNo.Contains(SundryParts != null ? SundryParts : "")
                                                                                 // && x.dot.Contains(DOTNumber != null ? DOTNumber : "")
                                                                                 && x.MfgCd.Contains(Vendor != null ? Vendor : "")
                                                                                 && x.PartStatusCd != "D"
            );
        }


        public async Task<IEnumerable<TlGlassPart>> GetGlassParts(string NagsPrefix, string NagsNumber, string ColorCd, string HardwareInd, string Vendor, string MarketingBrand)
        {
            return await _unitOfWork.Repository<TlGlassPart>().FindAllAsync(x => x.NagsNo.Contains(NagsPrefix + NagsNumber != null ? NagsPrefix + NagsNumber : "")
                                                                                 && x.ColorCd.Contains(ColorCd != null ? ColorCd : "")
                                                                                 && x.HdweInd.Contains(HardwareInd != null ? HardwareInd : "")
                                                                                   //                                                                                && x..Contains(Vendor != null ? Vendor : "") // Commented because we could nto validate venodr for a glass part. 
                                                                                   && x.MrktBrandCd.Contains(MarketingBrand != null ? MarketingBrand : "")
                                                                                   && x.PartStatusCd != "D");
        }

        public async Task<IEnumerable<VwTlActiveBranches>> GetActiveBranches()
        {
            return await _unitOfWork.Repository<VwTlActiveBranches>().GetAllAsync();
        }

        public async Task<IEnumerable<VwTlAreaRegion>> GetAreaRegion()
        {
            return await _unitOfWork.Repository<VwTlAreaRegion>().GetAllAsync();
        }

        public async Task<IEnumerable<VwTlArea>> GetArea()
        {
            return await _unitOfWork.Repository<VwTlArea>().GetAllAsync();
        }

        public async Task<IEnumerable<VwTlActiveBranches>> GetBranchGeoAreaByAreaNo(long areaNo)
        {
            return await _unitOfWork.Repository<VwTlActiveBranches>().FindAllAsync(x => x.LocNo == areaNo);
        }

        public async Task<IEnumerable<VwTlAreaRegion>> GetAreaGeoZoneByRegionId(string regionCd)
        {
            return await _unitOfWork.Repository<VwTlAreaRegion>().FindAllAsync(x => x.RegionCd == regionCd);
        }

        public async Task<IEnumerable<VwTlArea>> GetAreaGeoAreaByRegionId(string areaCd)
        {
            return await _unitOfWork.Repository<VwTlArea>().FindAllAsync(x => x.AreaCd == areaCd);
        }

        public async Task<IEnumerable<ValidParm>> GetInvoiceFormatByparmCd(string parmCd, string parm)
        {
            return (await _validParmCache.GetAllAsync()).Where(x => x.ParmCd == parmCd && x.ParmNm == parm).ToList();
        }

        public async Task<IEnumerable<TlVendorPart>> GetVendorParts(string VendorCd)
        {
            return await _unitOfWork.Repository<TlVendorPart>().FindAllAsync(x => x.VendorCd == VendorCd);
        }

        public async Task<IEnumerable<TlVendorPart>> GetVendorParts(List<int> PartUIDNos)
        {
            return await _unitOfWork.Repository<TlVendorPart>().FindAllAsync(x => PartUIDNos.Contains(x.PartUidNo));
        }

        public async Task<IEnumerable<VwTlPartVendorDot>> GetPartsByDOTCode(string DOTCode)
        {
            return await _unitOfWork.Repository<VwTlPartVendorDot>().FindAllAsync(x => x.DOT_No == DOTCode);

        }
        public async Task<IEnumerable<Zipcode>> GetCityCdByCityName(string cityName)
        {
            return await _unitOfWork.Repository<Zipcode>().FindAllAsync(x => x.CityNm == cityName);
        }

        public async Task<TlAcre> GetARNo(long arNo)
        {
            return await _unitOfWork.Repository<TlAcre>().GetByIdAsync(arNo);
        }

        public async Task<IEnumerable<TlState>> GetStates(List<string> states)
        {
            return await _unitOfWork.Repository<TlState>().FindAllAsync(x => states.Contains(x.StateCode));
        }

        public async Task<IEnumerable<TlCustOrder>> GetOrdersByCustNo(List<long> custNos)
        {
            return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(x => custNos.Contains(x.CustNo.GetValueOrDefault()));
        }
        public async Task<IEnumerable<TlCustOrder>> GetOrdersByShipToNo(List<long> shipToNos)
        {
            return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(x => shipToNos.Contains(x.ShipToNo.GetValueOrDefault()));
        }
        public async Task<IEnumerable<ValidParm>> GetValidParmValues(string keyword, string searchParameter)
        {
            if (keyword == "PARM_CD")
                return await _unitOfWork.Repository<ValidParm>().FindAllAsync(x => x.ParmCd == searchParameter && x.ActiveInd == "Y");
            else if (keyword == "PARM_NM")
                return await _unitOfWork.Repository<ValidParm>().FindAllAsync(x => x.ParmNm == searchParameter && x.ActiveInd == "Y");
            else
                return null;
        }

        public async Task<IEnumerable<TlCustomerComments>> GetCustomerComments(long shipToNo)
        {
            return await _unitOfWork.Repository<TlCustomerComments>().FindAllAsync(x => x.ShipToNo == shipToNo && x.ActiveInd == "Y");
        }
        public async Task<bool> SaveCustomerComments(TlCustomerComments comments)
        {
            try
            {
                await _unitOfWork.Repository<TlCustomerComments>().AddAsync(comments);
                _unitOfWork.Complete();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<bool> UpdateCustomerComments(TlCustomerComments comments)
        {
            try
            {
                await _unitOfWork.Repository<TlCustomerComments>().UpdateAsync(comments);
                _unitOfWork.Complete();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
