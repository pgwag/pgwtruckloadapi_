using System;

namespace Lkq.Models.PGWTruckload
{
    public class TLInvt
    {
        public int PartUidNo { get; set; }
        public int? OnHandQty { get; set; }
        public int? AssignedQty { get; set; }
        public int? PrevAssignedQty { get; set; }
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
        public int? LocNo { get; set; }
        public int? WinsOnHandQty { get; set; }
    }
}
