using System;
using System.Collections.Generic;

namespace Lkq.Core.PGWTruckload
{
    public class ReportData
    {
        public string OrderdPart { get; set; }
        public string SuppliedPart { get; set; }
        public int? OrderdQty { get; set; }
        public int? WillShipQty { get; set; }
        //public int? BkoQty { get; set; }
        public string ETA { get; set; }
        public string ErrorComments { get; set; }
        public String ActualErrorComments { get; set; }
        public string ActualErrorComment { get; set; }
        public int? OriginalOrderQty { get; set; }
    }
    public class StockDetails
    {
        public string CsrName { get; set; }
        public string CsrPhoneNumber { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPO { get; set; }
        public long PPGCustomerCode { get; set; }
        public string OldCustomerNo { get; set; }
        public DateTime? OrderReceivedDate { get; set; }
        public long PPGOrderNumber { get; set; }


    }
    public class TruckInformation
    {
        public string TruckInfo { get; set; }

        public long TotalPallets { get; set; }
        public long LaminatedPallet { get; set; }
        public long TemperedPallets { get; set; }
        public long SundryPallets { get; set; }
        public long FullPallets { get; set; }

        public long TotalUnits { get; set; }
        public long LaminatedUnits { get; set; }
        public long TemperedUnits { get; set; }
        public long SundryUnits { get; set; }
        public long FullUnits { get; set; }

        public long TotalWeight { get; set; }
        public long LaminatedWeight { get; set; }
        public long TemperedWeight { get; set; }
        public long SundryWeight { get; set; }
        public long FullWeight { get; set; }


    }

    public class StockReport
    {
        public List<ReportData> ReportData { get; set; } = new List<ReportData>();
        public StockDetails StockDetail { get; set; } = new StockDetails();
        public TruckInformation TruckInfor { get; set; } = new TruckInformation();
    }
}
