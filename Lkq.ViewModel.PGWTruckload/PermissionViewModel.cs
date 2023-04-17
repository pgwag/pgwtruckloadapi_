namespace Lkq.ViewModel.PGWTruckload
{
    public class PermissionViewModel
    {
        /// <summary>
        /// 
        /// </summary>
        public int PermissionId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int RoleId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int ResourceId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ResourceName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ResourceAttr { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string ResourceAttrValue { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string CreatePermission { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string ViewPermission { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string EditPermission { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string DeletePermission { get; set; }
    }
}
