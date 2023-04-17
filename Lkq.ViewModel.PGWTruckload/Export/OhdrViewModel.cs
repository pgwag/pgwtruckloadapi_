using System;

namespace Lkq.ViewModel.PGWTruckload
{
    public class OhdrViewModel
    {
        public int LocNo { get; set; }
        public int? LoadNo { get; set; }
        public string OrderNo { get; set; }
        public int? OrderPrimeNo { get; set; }
        public string OldShipToNo { get; set; }
        /// <summary>
        /// New Field
        /// </summary>
        public int? BolId { get; set; }
        public string CustPoNo { get; set; }
        public DateTime? InsertDt { get; set; }
        /// <summary>
        /// New field
        /// </summary>
        public string ORDER_TYPE_CODE { get; set; }
        /// <summary>
        /// New Field
        /// </summary>
        public int OrderTypeCode { get; set; }
        /// <summary>
        /// New Field
        /// </summary>
        public int LoadPosition { get; set; }
        /// <summary>
        /// New Field
        /// </summary>
        public DateTime? SchedShipDate { get; set; }
        /// <summary>
        /// New Field
        /// </summary>
        public DateTime? ReleaseDate { get; set; }

        /// <summary>
        /// Constant
        /// </summary>
        public string StatusCode { get; set; }
        /// <summary>
        /// Constant
        /// </summary>
        public string PadId { get; set; }
        public string ShipToAddr1 { get; set; }
        public string ShipToAddr2 { get; set; }
        public string ShipToCityNm { get; set; }
        public string ShipToStateCd { get; set; }
        public string ShipToZipCd { get; set; }
        public string Remarks { get; set; }
        public DateTime? PromisedDate { get; set; }
        public int LeadTimeDays { get; set; }
        /// <summary>
        /// New Field
        /// </summary>
        public bool AllowPickReturnables { get; set; }
        /// <summary>
        /// New Field
        /// </summary>
        public bool AllowRepackReturnables { get; set; }
        /// <summary>
        /// New Field
        /// </summary>
        public int Scratch_Id { get; set; }
        /// <summary>
        /// New Field
        /// </summary>
        public int CusReleaseId { get; set; }
        /// <summary>
        /// New Field
        /// </summary>
        public int CanOrderId { get; set; }
        /// <summary>
        /// New Field
        /// </summary>
        public DateTime? SchedStatusDate { get; set; }
        public string DestCd { get; set; }
        public string CustDestCd { get; set; }
        public string ProgramId { get; set; }
        public string ProgramOrderId { get; set; }
















    }
}
