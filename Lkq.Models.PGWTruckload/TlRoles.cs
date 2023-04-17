using System;

namespace Lkq.Models.PGWTruckload
{
    public class TlRoles
    {
        /// <summary>
        /// 
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string RoleName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Active { get; set; }
        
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

        //public virtual ICollection<TlPermission> TlPermissionRoles{ get; set; }
    }
}
