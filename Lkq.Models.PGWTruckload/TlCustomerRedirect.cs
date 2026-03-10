using System;

namespace Lkq.Models.PGWTruckload
{
    public partial class TlCustomerRedirect
    {
        /// <summary>
        /// /
        /// </summary>
        public int CustRedirectId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string RedirectName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string TopsCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? ShipToNo { get; set; }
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
        public string RedirectAddr1 { get; set; }
        public string RedirectCityNm { get; set; }
        public string RedirectZipCd { get; set; }
    }
}
