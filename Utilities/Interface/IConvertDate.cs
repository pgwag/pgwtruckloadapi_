using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lkq.Utilities.PGWTruckload.Interface
{
    public interface IConvertDate
    {
        Task<DateTime> ConvertToEasternTime(DateTime inputDt);
    }
}
