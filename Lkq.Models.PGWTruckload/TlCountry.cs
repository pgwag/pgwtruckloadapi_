using System.Collections.Generic;

namespace Lkq.Models.PGWTruckload
{
    /// <summary>
    /// 
    /// </summary>
    public partial class TlCountry
    {
        /// <summary>
        /// 
        /// </summary>
        public TlCountry()
        {
            TlStates = new HashSet<TlState>();
        }
        /// <summary>
        /// 
        /// 
        /// </summary>
        public int CountryId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string CountryNm { get; set; }
        public string CountryCd { get; set; }
        /// <summary>
        /// 
        /// </summary>

        public virtual ICollection<TlState> TlStates { get; set; }
    }
}
