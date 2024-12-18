using System;

namespace Lkq.Models.PGWTruckload
{
    public class TlUsers
    {
        /// <summary>
        /// 
        /// </summary>
        public int UserId { get; set; }
        ///// <summary>
        ///// 
        ///// </summary>
        //public int RoleId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string IsActive { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string CSR_Inits { get; set; }
        /// <summary>
        /// Record Insert user id
        /// </summary>
        public string InsertUserId { get; set; }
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
        /// <summary>
        /// Default Loc No
        /// </summary>
        public int? DefaultLocNo { get; set; }   
    }
}
