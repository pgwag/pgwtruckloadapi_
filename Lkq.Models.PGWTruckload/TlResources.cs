namespace Lkq.Models.PGWTruckload
{
    public class TlResources
    {
        /// <summary>
        /// 
        /// </summary>
        public int ResourceID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ResourceName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ResourceATTR { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ResourceATTRValue { get; set; }

        public virtual TlPermission NoResourceNavigation { get; set; }
    }
}
