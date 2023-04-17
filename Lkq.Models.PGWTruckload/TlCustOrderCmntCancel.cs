using System;

namespace Lkq.Models.PGWTruckload
{
    /// <summary>
    /// 
    /// </summary>
    public partial class TlCustOrderCmntCancel
    {

        //public int? CmntCancelId { get; set; }
        ///// <summary>
        ///// 
        ///// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int LineNo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int ExtraLineNo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string CmntTypeCd { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string CmntText { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime? CancelDt { get; set; }
        /// <summary>
        /// Record Insert user id
        /// </summary>
        public string UserId { get; set; }
        /// <summary>
        /// Record insert date
        /// </summary>
        public DateTime? InsertDate { get; set; }
        /// <summary>
        /// Record update user Id
        /// </summary>
        public string UpdateUserId { get; set; }

        /// <summary>
        /// Record updated date
        /// </summary>
        public DateTime? UpdateDate { get; set; }

    }
}
