using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lkq.ViewModel.PGWTruckload
{

    public class CreditMemoReasonViewModel
    {
        public string ReasonCd { get { return _reasonCd?.ToUpper(); } set { _reasonCd = value?.ToUpper(); } }
        private string _reasonCd;
        public string ReasonDesc { get { return _reasonDesc?.ToUpper(); } set { _reasonDesc = value?.ToUpper(); } }
        private string _reasonDesc;
    }


}
