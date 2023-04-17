using Lkq.Models.PGWTruckload;

namespace Lkq.Utilities.PGWTruckload
{
    public enum TransactionCode
    {
        TC13,
        TC07,
        TC03,
        TC06,
        TC05
    }

    public static class GetTransReference
    {
        public static string GetRef(TlInvtAudit x)
        {
            string res = string.Empty;

            if (x.TransactionCode == TransactionCode.TC13.ToString())
            {
                res = x.PoNo;
            }
            else if (x.TransactionCode == TransactionCode.TC07.ToString())
            {
                res = x.OrderNo;
            }
            else if (x.TransactionCode == TransactionCode.TC06.ToString() || x.TransactionCode == TransactionCode.TC03.ToString() || x.TransactionCode == TransactionCode.TC05.ToString())
            {
                res = x.AdjReason;
            }

            return res;
        }

        public static int? GetLedgerValue(TlInvtAudit x)
        {
            int? res;

            if (x.TransactionCode == TransactionCode.TC13.ToString() || x.TransactionCode == TransactionCode.TC06.ToString())
            {
                res = x.Quantity;
            }
            else if (x.TransactionCode == TransactionCode.TC07.ToString() || x.TransactionCode == TransactionCode.TC03.ToString() || x.TransactionCode == TransactionCode.TC05.ToString())
            {
                res = x.Quantity != 0 ? -(x.Quantity) : x.Quantity;
            }
            else
            {
                res = null;
            }

            return res;
        }
    }
}