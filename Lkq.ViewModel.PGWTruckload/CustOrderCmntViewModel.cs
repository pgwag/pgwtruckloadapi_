using System;
using System.ComponentModel.DataAnnotations;

namespace Lkq.ViewModel.PGWTruckload
{
    public class CustOrderCmntViewModel
    {
        private string _cmntText;
        public string CMNTTEXT { get { return _cmntText?.ToUpper(); } set { _cmntText = value?.ToUpper(); } }
        private string _cmntTypeCd;
        public string CMNTTYPECD { get { return _cmntTypeCd?.ToUpper(); } set { _cmntTypeCd = value?.ToUpper(); } }
        public int ExtraLineNo { get; set; }
        [Key]
        public int LineNo { get; set; }
        [Key]
        public string OrderNo { get; set; }
        public DateTime? INSERTDT { get; set; }
    }
}
