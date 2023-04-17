using System;



namespace Lkq.Models.PGWTruckload
{
    /// <summary>
    /// 
    /// </summary>
    public partial class ValidParm
    {
        public string ParmNm { get; set; }
        public string ParmCd { get; set; }
        public string ParmDesc { get; set; }
        public short? SortOrderNo { get; set; }
        public string ActiveInd { get; set; }
        public DateTime? InsertDt { get; set; }
        public string UserIdNo { get; set; }
        public DateTime? UpdateDt { get; set; }
        public string UpdateUserIdNo { get; set; }

        public virtual ValidParmsDesc ParmNmNavigation { get; set; }
    }
}
