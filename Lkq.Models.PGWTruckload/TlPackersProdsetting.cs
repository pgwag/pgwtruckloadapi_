using System;

namespace Lkq.Models.PGWTruckload
{
    public class TlPackersProdsetting
    {
        public int PackersId { get; set; }
        public string PalletCategory { get; set; }
        public string ProductivityFactor { get; set; }
        public DateTime? RevisedFactor { get; set; }
        public string Isactive { get; set; }
        /// <summary>
        /// Record Insert user id
        /// </summary>
        public string UserId { get; set; }
        /// <summary>
        /// Record update user Id
        /// </summary>
        public string UpdateUserId { get; set; }
        /// <summary>
        /// Record insert date
        /// </summary>
        public DateTime? InsertDate { get; set; }
        /// <summary>
        /// Record updated date
        /// </summary>
        public DateTime? UpdateDate { get; set; }
        public int? LocNo { get; set; } 
    }
}