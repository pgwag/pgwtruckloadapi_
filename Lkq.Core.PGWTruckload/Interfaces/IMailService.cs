using System.Threading.Tasks;

namespace Lkq.Core.PGWTruckload.Interfaces
{
    public interface IMailService
    {
        Task SendEmailAsync(StockReport stockReport, string emailid, string custMail); //,string[] toMail
    }
}
