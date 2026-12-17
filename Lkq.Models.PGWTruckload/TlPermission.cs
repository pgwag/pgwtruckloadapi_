using System;
using System.Collections.Generic;

namespace Lkq.Models.PGWTruckload
{
    public class TlPermission
    {
        public TlPermission()
        {
            TlResources = new HashSet<TlResources>();
        }
        /// <summary>
        /// 
        /// </summary>
        public int PermissionId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int ResourceId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string CreatePermission { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string ViewPermission { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string EditPermission { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string DeletePermission { get; set; }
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

        //public virtual TlRoles UserRoles { get; set; }
        public virtual ICollection<TlResources> TlResources { get; set; }
    }
}
