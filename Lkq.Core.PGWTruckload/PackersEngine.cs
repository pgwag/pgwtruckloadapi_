using AutoMapper;
using Lkq.Core.PGWTruckload.Interfaces;
using Lkq.Data.PGWTruckload.Interfaces;
using Lkq.Models.PGWTruckload;
using Lkq.Utilities.PGWTruckload.Interface;
using Lkq.Utilities.PGWTruckload.Paging;
using Lkq.ViewModel.PGWTruckload;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;


namespace Lkq.Core.PGWTruckload
{
    public class PackersEngine : IPackersEngine
    {
        private readonly IPackersRepository _packersRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<PackersEngine> _logger;
        private readonly IUserService _userService;
        private readonly IConvertDate _convertDate;

        public PackersEngine(IPackersRepository _packersrepository, IMapper _mapper, ILogger<PackersEngine> _logger, IUserService userService, IConvertDate convertDate)
        {
            this._packersRepository = _packersrepository;
            this._mapper = _mapper;
            this._logger = _logger;
            this._userService = userService;
            this._convertDate = convertDate;
        }

        public async Task<IEnumerable<PackersSettingViewModel>> GetPackersProductivitySettings()
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");

            List<PackersSettingViewModel> _result = null;

            List<TlPackersProdsetting> _packersSettings = new List<TlPackersProdsetting>();

            TlPackersProdsetting objpackerssettingvm;

            try
            {
                var model = await _packersRepository.GetProcutivitySettings();

                if (model != null)
                {
                    var _activeRecords = model.Where(x => x.Isactive == "1").ToList();

                    foreach (var item in _activeRecords)
                    {
                        var _revisedFactor = model.Where(x => x.PalletCategory == item.PalletCategory && x.Isactive == "0").ToList();

                        objpackerssettingvm = new TlPackersProdsetting();

                        objpackerssettingvm.PalletCategory = item.PalletCategory;
                        objpackerssettingvm.ProductivityFactor = item.ProductivityFactor + "-" + _revisedFactor.OrderByDescending(x => x.RevisedFactor).Select(v => v.ProductivityFactor).FirstOrDefault();
                        objpackerssettingvm.RevisedFactor = _revisedFactor.OrderByDescending(x => x.RevisedFactor).FirstOrDefault() != null ? Convert.ToDateTime(_revisedFactor.OrderByDescending(x => x.RevisedFactor).FirstOrDefault().RevisedFactor) : null;
                        _packersSettings.Add(objpackerssettingvm);
                    }

                    _result = _mapper.Map<List<PackersSettingViewModel>>(_packersSettings);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }

            return _result;
        }

        public async Task<bool> SaveProductivitySettings(IEnumerable<PackersSettingViewModel> objpacketsettingtupdate)
        {
            bool IsUpdated = false;

            try
            {
                _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");

                List<TlPackersProdsetting> _packersSettings = new List<TlPackersProdsetting>();

                TlPackersProdsetting objpackerssetting;

                var model = await _packersRepository.GetProcutivitySettings();

                foreach (var item in objpacketsettingtupdate)
                {
                    var IsExists = model.Where(x => x.PalletCategory == item.PalletCategory.Trim() && x.ProductivityFactor == item.ProductivityFactor.Trim() && x.Isactive == "1").ToList();

                    if (IsExists.Count() == 0)
                    {
                        var updateResult = model.Where(x => x.PalletCategory == item.PalletCategory && x.Isactive == "1").ToList();

                        foreach (var extItem in updateResult)
                        {
                            extItem.Isactive = "0";
                            extItem.UpdateUserId = await _userService.GetLoggedOnUserId();
                            extItem.UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                            await _packersRepository.UpdateRecordtoDeactive(extItem);
                        }

                        objpackerssetting = new TlPackersProdsetting();

                        objpackerssetting.PalletCategory = item.PalletCategory;
                        objpackerssetting.ProductivityFactor = item.ProductivityFactor;
                        objpackerssetting.RevisedFactor = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                        objpackerssetting.Isactive = "1";
                        objpackerssetting.UserId = await _userService.GetLoggedOnUserId();
                        objpackerssetting.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                        _packersSettings.Add(objpackerssetting);
                    }
                }

                if (_packersSettings.Count > 0)
                {
                    IsUpdated = await _packersRepository.AddPackersSettings(_packersSettings);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }

            return IsUpdated;
        }

        public async Task<PackersProjectionSummary> GetPackersProjectionDateFilters(DateTime fromscheduleDate, DateTime toscheduleDate, PackersProjectionViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");

            PackersProjectionViewModel objGetPackesProjection = null;

            List<PackersProjectionViewModel> lstGetPackersProj = new();

            PackersProjectionSummary objpacjersprojectionSummary = new();

            try
            {
                var projectionFilter = await _packersRepository.GetPackersProjection(fromscheduleDate, toscheduleDate);

                var GetAssignedPackersCount = await _packersRepository.GetAssignedPackers(fromscheduleDate, toscheduleDate);

                if (projectionFilter.Any())
                {
                    foreach (var item in projectionFilter)
                    {
                        objGetPackesProjection = new PackersProjectionViewModel();
                        objGetPackesProjection.PackersProjId = item.PackersProjId;
                        objGetPackesProjection.ProjectionDate = item.ProjectionDate;
                        objGetPackesProjection.ProjectionDay = item.ProjectionDay;
                        objGetPackesProjection.Serviciblity = item.Serviciblity;
                        objGetPackesProjection.AvailablePackers = item.AvailablePackers;
                        objGetPackesProjection.EstimatedPackers = GetAssignedPackersCount.Where(x => x.ScheduleDt == item.ProjectionDate).Sum(x => x.EstimatedPackers);

                        lstGetPackersProj.Add(objGetPackesProjection);
                    }

                    lstGetPackersProj = lstGetPackersProj.Where(x => (x.AvailablePackers == filters.AvailablePackers) || filters.AvailablePackers == null)
                                                .Where(x => (x.EstimatedPackers == filters.EstimatedPackers) || filters.EstimatedPackers == null)
                                                .Where(x => (x.ProjectionDate != null && filters.ProjectionDate != null && x.ProjectionDate.ToString().Contains(filters.ProjectionDate.ToString())) || filters.ProjectionDate == null)
                                                .Where(x => (x.ProjectionDay != null && filters.ProjectionDay != null && x.ProjectionDay.ToUpper().Contains(filters.ProjectionDay.ToUpper())) || filters.ProjectionDay == null)
                                                .Where(x => (x.Serviciblity != null && filters.Serviciblity != null && x.Serviciblity.ToUpper().Contains(filters.Serviciblity.ToUpper())) || filters.Serviciblity == null)
                                                .ToList();

                    var orderByProperty = typeof(PackersProjectionViewModel).GetProperty(sortColumn);
                    var pagedData = PagedList<PackersProjectionViewModel>.ToPagedList(lstGetPackersProj, pageNumber,
                        pageSize, sortOrder, x => orderByProperty.GetValue(x));

                    if (pagedData.Count() > 0)
                    {
                        PagingMetadata pagingMetadata = new PagingMetadata()
                        {
                            CurrentPage = pagedData.CurrentPage,
                            HasNext = pagedData.HasNext,
                            HasPrevious = pagedData.HasPrevious,
                            PageSize = pagedData.PageSize,
                            TotalCount = pagedData.TotalCount,
                            TotalPages = pagedData.TotalPages
                        };

                        objpacjersprojectionSummary.packersCalendardatalist = pagedData;
                        objpacjersprojectionSummary.pagingMetaData = pagingMetadata;
                        return objpacjersprojectionSummary;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }

            return null;
        }

        public async Task<bool> UpdatePackersProjection(IEnumerable<PackersProjectionViewModel> packersProjection)
        {
            bool IsUpdated = false;

            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");

            try
            {
                var updatePackersProjection = _mapper.Map<List<TlPackersProjection>>(packersProjection);
                string userId = await _userService.GetLoggedOnUserId();
                updatePackersProjection.ForEach(x => { x.UpdateUserId = userId; x.UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result; });
                IsUpdated = await _packersRepository.UpdatePackersProjection(updatePackersProjection);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }

            return IsUpdated;
        }
    }
}