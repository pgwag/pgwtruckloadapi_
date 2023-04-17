using System;
using System.Collections.Generic;



namespace Lkq.Models.PGWTruckload
{
    public partial class ValidParmsDesc
    {
        public ValidParmsDesc()
        {
            ValidParms = new HashSet<ValidParm>();
        }

        public string ParmNm { get; set; }
        public DateTime? InsertDt { get; set; }
        public string UserIdNo { get; set; }
        public DateTime? UpdateDt { get; set; }
        public string UpdateUserIdNo { get; set; }
        public string ParmNmDesc { get; set; }
        public string SecureInd { get; set; }

        public virtual ICollection<ValidParm> ValidParms { get; set; }
    }
}
