using System;
using System.Text;
using System.Text.RegularExpressions;

namespace Lkq.Core.PGWTruckload
{
    public static class StockOutReportTemplate
    {
        public static string GetHTMLString(StockReport stockReport)
        {
            //List<ReportData> oReport;
            StockDetails ostockDtls = new StockDetails();
            TruckInformation oTruckinfo = new TruckInformation();

            var stockdetail = stockReport.StockDetail;
            var truckInfo = stockReport.TruckInfor;
            var oReport = stockReport.ReportData;
            var sb = new StringBuilder();
            sb.Append(@"
                        <html>
                            <head>

<style>
.header {
text-align: center;
color: cornflowerblue;
padding-bottom: 35px;
}
#csrtable{
td, th {
text-align: left!important;
}
}

table {
width: 90%;
border-collapse: collapse;
}
td, th {
border: 1px solid gray;
padding: 13px;
font-size: 19px;
text-align: center;
}table th {
background-color: cornflowerblue;
color: white;
}
</style>


                            </head>

                            <body>
                                <div class='header' align='center'><h1>PGW Autoglass Truckload Stockout and Order Error Report</h1></div>
                                <table align='center' border-collapse: collapse;>
                                <tr>
                                <td align='left'>
                                <div >CSR Name        : @stockdetail  </div>
<br>
                                <div>CSR Phone Number : @phoneNumber </div>
<br>
                                <div >Customer Name : @customerName </div>
<br>
                                <div>Customer PO#   : @customerPo</div>
                                </td>

                                <td align='left'>
                                <div >PGW Customer No : @PPGCustomerCode </div>
<br>
                                <div>PGW Customer Code   : @OldCustomerno</div>
<br>
                                <div>Order Received Date : @receivedDate</div>
<br>
                                <div>PGW Order Number : @PPGOrdrNo</div>
                                
                                </td>
                                </tr>
                                </table>
<br>
");

            sb.Append(@"<table align='center' > 
                                    <tr>
                                        <th>Truck Information</th>
                                        <th>Total</th>
                                        <th>Laminated</th>
                                        <th>Tempered</th>                                        
                                        <th>Sundry</th> 
                                        <th>Full</th> 
                                    </tr>
                                    <tr>
                                        <td>Pallets</td>
                                        <td>@totalPallet</td>
                                        <td>@laminatedPallet</td>
                                        <td>@temperedPallet</td>                                      
                                        <td>@sundryPallet</td>                                      
                                        <td>@fullPallet</td>                                      
                                    </tr>
                                    <tr>
                                        <td>Units to Ship</td>
                                        <td>@totalUnits</td>
                                        <td>@laminatedUnits</td>
                                        <td>@temperedUnits</td>                                        
                                        <td>@sundryUnits</td>                                        
                                        <td>@fullUnits</td>                                        
                                    </tr>
<tr>
                                        <td>Weight</td>
                                        <td>@totalWeight</td>
                                        <td>@laminatedWeight</td>
                                        <td>@temperedWeight</td>                                        
                                        <td>@sundryWeight</td>                                        
                                        <td>@fulldWeight</td>                                        
                                    </tr>
</table>
<br>
");

            sb.Append(@"<table align='center'> 
                                    <tr>
                                        <th>ORDERED PART</th>
                                        <th>SUPPLIED PART</th>
                                        <th>ORDERED QTY</th>
                                        <th>WILL SHIP QTY</th>                                        
                                        <th>ETA</th>
                                        <th>ERROR OR COMMENTS</th>
                                    </tr>");
            foreach (var data in oReport)
            {
                //if (data != null)
              //  {
               //     data.SuppliedPart = data.OrderdQty + "  OF  " + data.OriginalOrderQty;
              //      data.WillShipQty = Convert.ToInt32(data.OrderdQty);
               //     data.OrderdQty = Convert.ToInt16(data.OriginalOrderQty);
               //     data.ErrorComments = "WILL SHIP - " + data.WillShipQty + "  OF  " + data.OrderdQty;
               // }
                sb.AppendFormat(@"<tr>
                                    <td>{0}</td>
                                    <td>{1}</td>
                                    <td>{2}</td>
                                    <td>{3}</td>
                                    <td>{4}</td>
                                    <td>{5}</td>                                    
                                  </tr>", data.OrderdPart, data.SuppliedPart, data.OrderdQty, data.WillShipQty, data.ETA, data.ActualErrorComments);
            }
            sb.Append(@"
                                </table>
                            </body>
                        </html>");
            string strPhone = stockdetail.CsrPhoneNumber!=null?Regex.Replace(stockdetail.CsrPhoneNumber, @"(\d{3})(\d{3})(\d{4})", "($1) $2-$3"):string.Empty;
            sb.Replace("@stockdetail", stockdetail.CsrName);
            sb.Replace("@phoneNumber", strPhone);
            sb.Replace("@customerName", stockdetail.CustomerName);
            sb.Replace("@customerPo", stockdetail.CustomerPO);
            sb.Replace("@PPGCustomerCode", Convert.ToString(stockdetail.PPGCustomerCode));
            sb.Replace("@OldCustomerno", stockdetail.OldCustomerNo);
            sb.Replace("@receivedDate", Convert.ToString(stockdetail.OrderReceivedDate));
            sb.Replace("@PPGOrdrNo", Convert.ToString(stockdetail.PPGOrderNumber));

            sb.Replace("@totalPallet", Convert.ToString(truckInfo.TotalPallets));
            sb.Replace("@laminatedPallet", Convert.ToString(truckInfo.LaminatedPallet));
            sb.Replace("@temperedPallet", Convert.ToString(truckInfo.TemperedPallets));
            sb.Replace("@sundryPallet", Convert.ToString(truckInfo.SundryPallets));
            sb.Replace("@fullPallet", Convert.ToString(truckInfo.FullPallets));

            sb.Replace("@totalUnits", Convert.ToString(truckInfo.TotalUnits));
            sb.Replace("@laminatedUnits", Convert.ToString(truckInfo.LaminatedUnits));
            sb.Replace("@temperedUnits", Convert.ToString(truckInfo.TemperedUnits));
            sb.Replace("@sundryUnits", Convert.ToString(truckInfo.SundryUnits));
            sb.Replace("@fullUnits", Convert.ToString(truckInfo.FullUnits));

            sb.Replace("@totalWeight", Convert.ToString(truckInfo.TotalWeight));
            sb.Replace("@laminatedWeight", Convert.ToString(truckInfo.LaminatedWeight));
            sb.Replace("@temperedWeight", Convert.ToString(truckInfo.TemperedWeight));
            sb.Replace("@sundryWeight", Convert.ToString(truckInfo.SundryWeight));
            sb.Replace("@fulldWeight", Convert.ToString(truckInfo.FullWeight));


            return sb.ToString();
        }
    }
}
