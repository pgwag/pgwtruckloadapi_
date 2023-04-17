using Lkq.Data.PGWTruckload.Interfaces;
using Lkq.Models.PGWTruckload;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Lkq.Data.PGWTruckload
{
    public class PackersRespository : IPackersRepository
    {
        private readonly IUnitOfWork _unitOfWork;

        public PackersRespository(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork; ;
        }

        public async Task<IEnumerable<TlPackersProdsetting>> GetProcutivitySettings()
        {
            return await _unitOfWork.Repository<TlPackersProdsetting>().GetAllAsync();
        }

        public async Task<bool> UpdatePackersSetting(IEnumerable<TlPackersProdsetting> packersSettings)
        {
            try
            {
                await _unitOfWork.Repository<TlPackersProdsetting>().UpdateRangeAsync(packersSettings);
            }
            catch (Exception)
            {
            }
            return true;
        }

        public async Task<bool> UpdateRecordtoDeactive(TlPackersProdsetting packersSettings)
        {
            try
            {
                await _unitOfWork.Repository<TlPackersProdsetting>().UpdateAsync(packersSettings);
                return true;
            }
            catch
            {
                _unitOfWork.RollBackTransaction();
                return true;
            }
        }

        public async Task<bool> AddPackersSettings(IEnumerable<TlPackersProdsetting> addpackersSettings)
        {
            try
            {
                _unitOfWork.StartTransaction();

                await _unitOfWork.Repository<TlPackersProdsetting>().AddRangeAsync(addpackersSettings);

                _unitOfWork.EndTransaction();

                return true;
            }
            catch
            {
                _unitOfWork.RollBackTransaction();
                return false;
            }
        }

        public async Task<IEnumerable<TlPackersProjection>> GetPackersProjection(DateTime fromscheduleDate, DateTime toscheduleDate)
        {
            return await _unitOfWork.Repository<TlPackersProjection>().FindAllAsync(x => x.ProjectionDate >= fromscheduleDate && x.ProjectionDate <= toscheduleDate);
        }

        public async Task<IEnumerable<TlCustOrder>> GetAssignedPackers(DateTime fromscheduleDate, DateTime toscheduleDate)
        {
            return await _unitOfWork.Repository<TlCustOrder>().FindAllAsync(x => x.ScheduleDt >= fromscheduleDate && x.ScheduleDt <= toscheduleDate);
        }

        public async Task<bool> UpdatePackersProjection(IEnumerable<TlPackersProjection> updatePackersProjection)
        {
            try
            {
                await _unitOfWork.Repository<TlPackersProjection>().UpdateRangeAsync(updatePackersProjection);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}