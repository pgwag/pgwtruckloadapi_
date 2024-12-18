using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lkq.Models.PGWTruckload
{
    public partial class TlCustomerComments
    {
        public long ShipToNo { get; set; }
        public string OldShipToNo { get; set; }
        public string PackInstr { get; set; }
        public string LoadInstr { get; set; }
        public string ShipInstr { get; set; }
        public string CarrierInstr { get; set; }
        public DateTime? LastPackInstrDt { get; set; }
        public string LastPackUser { get; set; }
        public DateTime? LastLoadInstrDt { get; set; }
        public string LastLoadUser { get; set; }
        public DateTime? LastShipInstrDt { get; set; }
        public string LastShipUser { get; set; }
        public DateTime? LastCarrierInstrDt { get; set; }
        public string LastCarrierUser { get; set; }
        public string LastTransactionCd { get; set; }
        public string SentToWMSInd { get; set; }
        public DateTime? InsertDt { get; set; }
        public string UserID { get; set; }
        public DateTime? LastUpdateDt { get; set; }
        public string LastUpdateUserId { get; set; }
        public string ActiveInd { get; set; }
    }
}
