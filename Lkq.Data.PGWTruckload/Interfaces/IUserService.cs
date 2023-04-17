using System.Threading.Tasks;

namespace Lkq.Data.PGWTruckload.Interfaces
{
    public interface IUserService
    {
        Task<string> GetLoggedOnUserEmailId();
        Task<string> GetLoggedOnUserName();
        Task<string> GetLoggedOnUserId();
        Task<string> GetOrderStatus();
        Task<string> GetLoggedOnUserUniqueId();
    }
}
