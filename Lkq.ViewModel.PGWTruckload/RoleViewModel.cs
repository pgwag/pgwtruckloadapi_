using System.Collections.Generic;

namespace Lkq.ViewModel.PGWTruckload
{
    public class RoleViewModel
    {
        /// <summary>
        /// 
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string RoleName { get { return _roleName?.ToUpper(); } set { _roleName = value?.ToUpper(); } }
        private string _roleName;


        /// <summary>
        /// 
        /// </summary>
        public string Description { get { return _description?.ToUpper(); } set { _description = value?.ToUpper(); } }
        private string _description;
       

        /// <summary>
        /// 
        /// </summary>
        public string Active { get; set; }

        public int UserCount { get; set; }

        public int PermissionCount { get; set; }

        public List<PermissionViewModel> Permissions { get; set; }
    }
}
