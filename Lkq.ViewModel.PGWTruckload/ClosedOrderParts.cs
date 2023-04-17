using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lkq.ViewModel.PGWTruckload
{
    public class ClosedOrderPartsCreditMemo
    {
        public string OrderNo { get; set; }
        public long? InvoiceNo { get; set; }
        public DateTime? InvoiceDt { get; set; }
        public DateTime? OrderDt { get; set; }
        public string CustPoNo { get; set; }
        public string UomCd { get; set; }
        public string PartNo { get; set; }
        public short? OrderQty { get; set; }
        public decimal? TlPrice { get; set; }
        public short LineNo { get; set; }
    }
    
}
