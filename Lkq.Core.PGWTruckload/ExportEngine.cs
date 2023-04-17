using AutoMapper;
using Lkq.Core.PGWTruckload.Interfaces;
using Lkq.Data.PGWTruckload.Interfaces;
using Lkq.Utilities.PGWTruckload;
using Lkq.ViewModel.PGWTruckload;
using Lkq.ViewModel.PGWTruckload.Export;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lkq.Core.PGWTruckload
{
    public class ExportEngine : IExportEngine
    {
        private readonly IExportRepository _orderIntegrationRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<ExportEngine> _logger;
        /// <summary>
        /// Configuration
        /// </summary>
        public IConfiguration _configuration { get; }
        /// <summary>
        /// CTOR
        /// </summary>
        /// <param name="mapper"></param>
        /// <param name="customerRepository"></param>
        /// <param name="logger"></param>       
        public ExportEngine(IMapper mapper, IExportRepository orderIntegrationRepository, ILogger<ExportEngine> logger, IConfiguration config)
        {
            this._orderIntegrationRepository = orderIntegrationRepository;
            this._mapper = mapper;
            this._logger = logger;
            _configuration = config;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<bool> ExportTransmittedOrders()
        {

            ExportOcmt();
            ExportOhdr();
            ExportOdtl();
            return true;
        }
        /// <summary>
        /// Export the order comments
        /// </summary>

        private async void ExportOcmt()
        {
            var tlOrder = await _orderIntegrationRepository.GetTransmittedOrderAsync();
            var tlOrderCmnt = await _orderIntegrationRepository.GetOrderCommentsAsync();

            var result = tlOrder.Join(tlOrderCmnt, o => o.OrderNo, to => to.OrderNo, (r, ro) =>
            new OcmtViewModel()
            {
                LocNo = r.LocNo,
                OrderNo = r.OrderNo,
                CmntTypeCd = ro.CmntTypeCd,
                LineNo = ro.LineNo,
                CmntText = ro.CmntText
            });
            var path = _configuration.GetSection("Path:ExportFilePath").Value;
            ExportToDatFile.ExportToTextFile(result, Path.Combine(path + "ocmt.dat"));
        }
        /// <summary>
        /// Export the order header
        /// </summary>
        private async void ExportOhdr()
        {
            var tlOrderhdr = await _orderIntegrationRepository.GetTransmittedOrderAsync();
            var result = _mapper.Map<IEnumerable<OhdrViewModel>>(tlOrderhdr);
            var path = _configuration.GetSection("Path:ExportFilePath").Value;
            ExportToDatFile.ExportToTextFile(result, Path.Combine(path + "Ohdr.dat"));
        }
        /// <summary>
        /// Export the order details
        /// </summary>
        private async void ExportOdtl()
        {
            var tlOrder = await _orderIntegrationRepository.GetTransmittedOrderAsync();
            var tlOrderPart = await _orderIntegrationRepository.GetOrderPartAsync();
            var tlSundry = await _orderIntegrationRepository.GetSundryPartAsync();
            var tlVendor = await _orderIntegrationRepository.GetVendorPartAsync();
            var tlGlassPart = await _orderIntegrationRepository.GetGlassPartAsync();

            var result = tlOrder.Join(tlOrderPart, o => o.OrderNo, to => to.OrderNo, (order, orderPart) => new { order, orderPart }).Where(x => x.order.OrderStatusCd == "TRANSMITTED")
                .GroupJoin(tlSundry, d => d.orderPart.PartUidNo, g => g.PartUidNo, (d, g) => new { d.order, d.orderPart, Sundry = g.FirstOrDefault() })
               .GroupJoin(tlVendor, d => d.Sundry?.PartUidNo, g => g.PartUidNo, (d, g) => new { d.order, d.orderPart, d.Sundry, vendor = g.FirstOrDefault() })
                .GroupJoin(tlGlassPart, d => d.vendor?.PartUidNo, g => g.PartUidNo, (d, g) =>
                new OdtlViewModel()
                {
                    OrderNo = d.order.OrderNo,
                    FullPalletInd = "",
                    SundryPartNo = d?.Sundry?.SundryPartNo,
                    NagsPrefix = g.FirstOrDefault()?.NagsNo,
                    NagsNo = g.FirstOrDefault()?.NagsNo,
                    ColorCd = g.FirstOrDefault()?.ColorCd,
                    HdweInd = g.FirstOrDefault()?.HdweInd,
                    MrktBrandCd = g.FirstOrDefault()?.MrktBrandCd,
                    OrderQty = Convert.ToInt32(d?.orderPart?.OrderQty),
                    PartPrice = 0,
                    UomCd = d?.orderPart?.UomCd,
                    OrigOrderQty = d?.orderPart?.OrigOrderQty,
                    StdPackQty = d?.vendor?.StdPackQty,
                    LocNo = d?.order?.LocNo,
                    Additives = "",
                    PackTypeCode = "",
                    ItemPoNo = d?.orderPart?.ItemPoNo,
                    CustPartNo = d?.orderPart?.CustPartNo,
                    CusBin_Location = "",
                    NA = "",
                    EtaDate = null,
                    ItemDestCd = d?.orderPart?.ItemDestCd,
                    ItemCustDestCd = d?.orderPart?.ItemCustDestCd,
                    ItemProgramId = d?.orderPart?.ItemProgramId,
                    ItemProgramOrderId = d?.orderPart?.ItemProgramOrderId
                }).ToList();
            var path = _configuration.GetSection("Path:ExportFilePath").Value;
            ExportToDatFile.ExportToTextFile(result, Path.Combine(path + "odtl.dat"));
        }
        public async Task<bool> ExportLoadLine()
        {
            var tlOrderParts = await _orderIntegrationRepository.GetOrderLinesAsync();
            var result = _mapper.Map<IEnumerable<OrderPartsExportViewModel>>(tlOrderParts);
            var path = _configuration.GetSection("Path:ExportFilePath").Value;
            //var directory = @"\\rocargappd01.lkq.lkqx.net\\zdrive\\ARGMaint\\Batch\DataOut\\";
            return ExportToDatFile.ExportToPrnFile(result, Path.Join(path, "a_vehicle_load_line.prn"));
        }
        public async Task<IEnumerable<OrderPartsExportViewModel>> GetOrderLines()
        {
            var tlOrderParts = await _orderIntegrationRepository.GetOrderLinesAsync();
            var result = _mapper.Map<IEnumerable<OrderPartsExportViewModel>>(tlOrderParts);
            return result;

        }

        // To convert the Data from DB as MemoryStream.
        //This memory stream is passed in the API response for the .bat file to process
        public async Task<StringBuilder> ConvertLoadLineAsStream<T>(IEnumerable<T> data)
        {
            StringBuilder result = new StringBuilder();
            try
            {
                var plist = typeof(T).GetProperties().Where(p => p.CanRead && (p.PropertyType.IsValueType || p.PropertyType == typeof(string)) && p.GetIndexParameters().Length == 0).ToList();
                if (plist.Count > 0)
                {
                    foreach (var item in data)
                    {
                        var values = new List<object>();
                        foreach (var p in plist)
                        {
                            if (p.Name != "OrderQty") // OrderQty as Int is not required, so converting to String as required in the file
                                values.Add(p.GetValue(item, null));
                        }
                        result.AppendJoin("", values);
                        result.Append('\n');
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public async Task<IEnumerable<VehicleLoadViewModel>> GetVehicleLoad()
        {
            var loadDetails = await _orderIntegrationRepository.GetVehicleLoadAsync();
            var result = _mapper.Map<IEnumerable<VehicleLoadViewModel>>(loadDetails);
            return result;
        }

        // To convert the Data from DB as MemoryStream.
        //This memory stream is passed in the API response for the .bat file to process
        public async Task<StringBuilder> ConvertVehicleLoadasStream<T>(IEnumerable<T> data)
        {
            StringBuilder result = new StringBuilder();
            try
            {
                var plist = typeof(T).GetProperties().Where(p => p.CanRead && (p.PropertyType.IsValueType || p.PropertyType == typeof(string)) && p.GetIndexParameters().Length == 0).ToList();
                if (plist.Count > 0)
                {
                    foreach (var item in data)
                    {
                        var values = new List<object>();
                        foreach (var p in plist)
                            values.Add(p.GetValue(item, null));
                        result.AppendJoin("", values);
                        result.Append('\n');
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
    }
}
