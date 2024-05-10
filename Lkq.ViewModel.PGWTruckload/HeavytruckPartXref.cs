using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lkq.ViewModel.PGWTruckload
{
    public class HeavytruckPartXref
    { 
        public int PartUidNo { get; set; }
        public string ArgPartNo { get { return _argPartNo?.ToUpper(); } set { _argPartNo = value?.ToUpper(); } }
        private string _argPartNo;
        public string ProductDesc { get { return _prodDesc?.ToUpper(); } set { _prodDesc = value?.ToUpper(); } }
        private string _prodDesc;
        public string OemPartNo { get { return _oemPartNo?.ToUpper(); } set { _oemPartNo = value?.ToUpper(); } }
        private string _oemPartNo;
        public string PartGroupCd { get { return _partGroupCd?.ToUpper(); } set { _partGroupCd = value?.ToUpper(); } }
        private string _partGroupCd;
        public string PartStatusCd { get { return _partStatusCd?.ToUpper(); } set { _partStatusCd = value?.ToUpper(); } }
        private string _partStatusCd;
    }
}
