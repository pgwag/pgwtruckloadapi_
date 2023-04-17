using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lkq.Utilities.PGWTruckload
{
    public class ConvertDate : Interface.IConvertDate
    {
        public ConvertDate()
        {
            
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="inputDt"></param>
        /// <returns>EasternTime</returns>
        public async Task<DateTime> ConvertToEasternTime(DateTime inputDt)
        {
            try
            {
                TimeZoneInfo easternZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
                DateTime easternTime = TimeZoneInfo.ConvertTime(inputDt, easternZone);
                return easternTime;
            }
            catch (TimeZoneNotFoundException ex)
            {
                TimeZoneInfo easternZone = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
                DateTime easternTime = TimeZoneInfo.ConvertTime(inputDt, easternZone);
                return easternTime;
            }
        }
    }
}
