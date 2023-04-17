using System.Threading.Tasks;

namespace Lkq.Core.PGWTruckload.Interfaces
{
    public interface ICSREngine
    {
        Task<string> CreateOrder(dynamic file, string custEmail);
        Task<(string resultMsg, bool result)> CreateBuildLoadData(dynamic file);
    }
}
