using Lkq.Data.PGWTruckload.Interfaces;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Lkq.Utilities.PGWTruckload
{
    public class Validate : IValidate
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IOrderRepository _orderRepository;

        public Validate(ICustomerRepository customerRepository, IOrderRepository orderRepository)
        {
            _customerRepository = customerRepository;
            _orderRepository = orderRepository;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="custNo"></param>
        /// <param name="partUid"></param>
        /// <returns></returns>
        public async Task<string> RestrictedPart(long custNo, int partUid)
        {
            var price = _orderRepository.GetPriceList(partUid).Result.OrderByDescending(x => x.EffDate).FirstOrDefault();
            // var maxPrice = price.FirstOrDefault();
            if (price == null || price.RestrictCatagryCd == null)
                return "";
            var restrictCatgry = _orderRepository.GetRestrictCatgryList(price.RestrictCatagryCd).Result.FirstOrDefault();
            if (restrictCatgry != null)
            {
                var openPartViewList = _orderRepository.GetCustOpenToBuyPartList(custNo, restrictCatgry.RestrictCatgryCd).Result.FirstOrDefault();
                if (openPartViewList == null)
                    return " This part under restricted catagory";
            }

            return "";
        }

        public async Task<bool> ValidateAversion(string partNo, long custNo, long shipToNo)
        {
            var lstAversionXref = await _customerRepository.GetAversionXref(custNo, shipToNo);
            if (lstAversionXref.Any())
            {
                var lstAversion = await _customerRepository.GetAllAversionList();
                var lstJoinAversion = lstAversionXref
                                   .Join(lstAversion,
                                      aversion => aversion.CustAversionId,
                                      xref => xref.CustAversionId,
                                      (xref, aversion) => new { Aversion = aversion, Xref = xref }).ToList();

                var isGlassPart = await _orderRepository.GetGlassPartsByPartNo(partNo);
                if (isGlassPart != null)
                {
                    var glassPartAversions = lstJoinAversion.Where(x => x.Aversion.PartType?.ToUpper() == "GLASSPART").ToList();
                    var isOnlyAvailableVendor = glassPartAversions.Where(x => x.Aversion.NagsPrefix == null && x.Aversion.NagsNo == null && x.Aversion.Color == null
                                 && x.Aversion.Hardware == null && x.Aversion.MarketingBrand == null && (x.Aversion.Vendor != null || x.Aversion.DotNumber != null)).ToList();
                    isOnlyAvailableVendor.ForEach(x =>
                    {
                        glassPartAversions.Remove(x);

                    });
                    if (glassPartAversions.Any())
                    {
                        var IsThisAversionPart = glassPartAversions.Where(x => partNo.Replace(" ", "").StartsWith(x.Aversion.NagsPrefix + x.Aversion.NagsNo + x.Aversion.Color
                            + x.Aversion.Hardware + x.Aversion.MarketingBrand)).FirstOrDefault()?.Aversion;
                        if (IsThisAversionPart != null)
                            return false;
                    }
                }
                else//SundryPart
                {
                    var isSundryPart = _orderRepository.GetSundryPartByPartNo(partNo).Result.FirstOrDefault();
                    if (isSundryPart != null)
                    {
                        var IsThisAversionPart = lstJoinAversion.Where(x => x.Aversion.SundryMarket != null ? partNo.Replace(" ", "").
                        StartsWith(x.Aversion.SundryMarket + x.Aversion.Vendor) : x.Aversion.Vendor != null ? partNo.Replace(" ", "").EndsWith(x.Aversion.Vendor) : false)
                            .FirstOrDefault();
                        if (IsThisAversionPart != null)
                            return false;
                    }
                }

            }
            return true;
        }

        //public async Task<string> GenerateNewOrderNumber()
        //{
        //    var maxOrderNumber = await _orderRepository.GetMaxOrderNo();
        //    var maxCancelOrderNo = await _orderRepository.GetMaxCancelOrderNo();
        //    int orderNo = Convert.ToInt32(maxOrderNumber.Split("-")[0]);
        //    int cancelOrderNo = Convert.ToInt32(maxCancelOrderNo.Split("-")[0]);
        //    return Convert.ToString(cancelOrderNo > orderNo ? cancelOrderNo + 1 : orderNo + 1);
        //}
        public async Task<string> GenerateNewOrderNumber()
        {
            var parameters = new OracleParameter("result", OracleDbType.Varchar2, null, System.Data.ParameterDirection.Output);
            parameters.Size = 500;
            string latestOrderNo = await _orderRepository.GetOrderNextSequenceValue(parameters);
            return latestOrderNo;
        }

        public string ReplaceSpecialChar(string inputValue)
        {
            if (!string.IsNullOrEmpty(inputValue))
                return inputValue.Replace("?", "").Replace(",", "").Replace(";", "").Replace(@"""", "");
            return null;
        }
    }
}
