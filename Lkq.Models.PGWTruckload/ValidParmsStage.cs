using System;



namespace Lkq.Models.PGWTruckload
{
    public partial class ValidParmsStage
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
    }
}
