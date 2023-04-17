using System.Threading.Tasks;

namespace Lkq.Utilities.PGWTruckload
{
    public interface IValidate
    {
        Task<string> RestrictedPart(long custNo, int partUid);
        Task<bool> ValidateAversion(string partNo, long custNo, long shipToNo);
        Task<string> GenerateNewOrderNumber();
        string ReplaceSpecialChar(string inputValue);
    }
}
