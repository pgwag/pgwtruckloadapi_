using System;

namespace Lkq.Models.PGWTruckload
{
    public partial class TlPackersProjection
    {
        public int PackersProjId { get; set; }
        public DateTime ProjectionDate { get; set; }
        public string ProjectionDay { get; set; }
        public string Serviciblity { get; set; }
        public decimal? AvailablePackers { get; set; }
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
    }
}