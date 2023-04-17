using Lkq.Models.PGWTruckload;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Lkq.Data.PGWTruckload.Interfaces
{
    public interface IPackersRepository
    {
        Task<IEnumerable<TlPackersProdsetting>> GetProcutivitySettings();

        Task<bool> UpdatePackersSetting(IEnumerable<TlPackersProdsetting> updatepPackersSettings);

        Task<bool> UpdateRecordtoDeactive(TlPackersProdsetting updatepackersSettings);

        Task<bool> AddPackersSettings(IEnumerable<TlPackersProdsetting> addpackersSettings);

        Task<IEnumerable<TlPackersProjection>> GetPackersProjection(DateTime fromscheduleDate, DateTime toscheduleDate);

        Task<bool> UpdatePackersProjection(IEnumerable<TlPackersProjection> updatePackersProjection);

        Task<IEnumerable<TlCustOrder>> GetAssignedPackers(DateTime fromscheduleDate, DateTime toscheduleDate);
    }
}