using System;

namespace Lkq.ViewModel.PGWTruckload
{
    public class PartsInventoryLedgerViewDetails
    {
        public DateTime? TransactionDate { get; set; }
        public String TransactionTime { get; set; }
        private string _transactionTime;
        public string Reference { get { return _refrence?.ToUpper(); } set { _refrence = value?.ToUpper(); } }
        private string _refrence;
        public int? BeginingBalance { get; set; }
        public int? In { get; set; }
        public int? Out { get; set; }
        public int? Adjustment { get; set; }
        public int? Balance { get; set; }
        public string InserttDate { get { return _insertDate?.ToUpper(); } set { _insertDate = value?.ToUpper(); } }
        private string _insertDate;
        public int LocNo { get; set; }
    }
}