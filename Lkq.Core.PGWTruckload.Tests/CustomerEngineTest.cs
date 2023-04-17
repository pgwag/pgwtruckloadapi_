using AutoMapper;
using Lkq.Core.PGWTruckload.Common;
using Lkq.Data.PGWTruckload.Interfaces;
using Lkq.Models.PGWTruckload;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace Lkq.Core.PGWTruckload.Tests
{
    public class CustomerEngineTest
    {
        private readonly IMapper _mapper;
        private readonly ILogger<CustomerEngine> _logger;
        [Fact]
        public void ViewCustomerDetails_Sucess()
        {
            var customerDetail = new TlCustomer
            {
                CustNo = 101000,
                OldCustNo = "ACIB0000",
                CustNm = "VITRO AMERICA",
                SalesRespCd = 0,
                Addr1 = "ACCOUNTS PAYABLE IMAGING",
                Addr2 = "PO BOX 17256",
                Addr3 = "",
                CountryNm = "",
                CityNm = "MEMPHIS",
                StateCd = "TN",
                ZipCd = "38187",
                ArgCustTypeCd = "F",
                ArNo = 12807,
                InforBpNo = "",
                CsrInits = "MKH",
                PartSplitInd = "N",
            }; List<TlCustomerShipto> shipToDetail = new List<TlCustomerShipto>();
            shipToDetail.Add(new TlCustomerShipto
            {
                TaxExemptInd = "Y",
                SalesPersonCd = 4,
            });
            List<ValidParm> lstValidParm = new List<ValidParm>();
            lstValidParm.Add(new ValidParm
            {
                ParmNm = "SALES RESPONSIBILITY CODE",
                ParmDesc = "US FACTORY BUYER",
                ParmCd = "0"
            }); List<ValidParm> lstValidParmSalesMan = new List<ValidParm>();
            lstValidParmSalesMan.Add(new ValidParm
            {
                ParmNm = "SALES RESPONSIBILITY CODE",
                ParmDesc = "US FACTORY BUYER",
                ParmCd = "0"
            });
            var lstCustomerDetail = new List<TlCustomer>();
            var mock = new Mock<ICustomerRepository>();
            mock.Setup(x => x.GetCustomerById(101000)).Returns(Task.FromResult(customerDetail));
            mock.Setup(x => x.GetParamsByParamName(Constants.VALID_PARMS_SALESRESPONSIBILITYCODE)).Returns(Task.FromResult<IEnumerable<ValidParm>>(lstValidParm));
            mock.Setup(x => x.GetParamsByParamName(Constants.VALID_PARMS_SDISALESMANNO)).Returns(Task.FromResult<IEnumerable<ValidParm>>(lstValidParmSalesMan));
            mock.Setup(x => x.GetCustomersShiptoListAsync(101000)).Returns(Task.FromResult<IEnumerable<TlCustomerShipto>>(shipToDetail));
            var mapperConfig = SetupMapper();
            var customerEngine = new CustomerEngine(_mapper, mock.Object, _logger, null, null, null,null) ;
            var result = customerEngine.ViewCustomerDetails(101000).Result;
            Assert.Equal(101000, result.CustNo);
            Assert.Equal("ACIB0000", result.OldCustNo);
            Assert.Equal("VITRO AMERICA", result.CustNm);
            Assert.Equal(0, result.SalesmanNumber);
            Assert.Equal("ACCOUNTS PAYABLE IMAGING", customerDetail.Addr1);
            Assert.Equal("PO BOX 17256", customerDetail.Addr2);
            Assert.Equal("", customerDetail.Addr3);
            Assert.Equal("", result.CountryNm);
            Assert.Equal("MEMPHIS", result.CityNm);
            Assert.Equal("XX", result.StateCd);
            Assert.Equal("38187", result.ZipCd);
            Assert.Equal("F", result.CustomerType);
            Assert.Equal(90, result.ExemptRateCode);
            Assert.Equal("1", result.StateforTax);
            Assert.NotNull(shipToDetail);
        }

        private object SetupMapper()
        {
            throw new NotImplementedException();
        }
    }
}
