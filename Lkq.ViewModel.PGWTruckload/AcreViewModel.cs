using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lkq.ViewModel.PGWTruckload
{
    public  class AcreViewModel
    {
        [Required]
        public long ArNo { get; set; } 
        public string CreditMgrName { get { return _creditMgrName?.ToUpper(); } set { _creditMgrName = value?.ToUpper(); } }
        private string _creditMgrName;
        public string OverallCreditLimit { get { return _overallCreditLimit?.ToUpper(); } set { _overallCreditLimit = value?.ToUpper(); } }
        private string _overallCreditLimit;
        public string BillingTerms { get { return _billingTerms?.ToUpper(); } set { _billingTerms = value?.ToUpper(); } }
        private string _billingTerms;

    }
}
