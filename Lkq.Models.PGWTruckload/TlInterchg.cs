using System;

namespace Lkq.Models.PGWTruckload
{
    /// <summary>
    /// 
    /// </summary>
    public partial class TlInterchg
    {
        /// <summary>
        /// 
        /// </summary>
        public string NagsNo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ReplacementNagsNo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime? InsertDt { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string UserIdNo { get; set; }
        public string ReplacementPartNo { get; set; }
        public string ArgPartNo { get; set; }
    }
}
