using Lkq.Utilities.PGWTruckload.Paging;
using System.Collections.Generic;

namespace Lkq.ViewModel.PGWTruckload
{
    public class UserDetailSummary
    {
        public PagedList<UserDetailsViewModel> userList { get; set; }
        public PagingMetadata pagingMetaData { get; set; }
    }
    public class UserDetailsViewModel
    {
        /// <summary>
        /// 
        /// </summary>
        public int UserId { get; set; }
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
        public string FirstName { get { return _firstName?.ToUpper(); } set { _firstName = value?.ToUpper(); } }
        private string _firstName;

        /// <summary>
        /// 
        /// </summary>
        public string LastName { get { return _lastName?.ToUpper(); } set { _lastName = value?.ToUpper(); } }
        private string _lastName;

        /// <summary>
        /// 
        /// </summary>
        public string Email { get { return _email?.ToUpper(); } set { _email = value?.ToUpper(); } }
        private string _email;

        /// <summary>
        /// 
        /// </summary>
        public string PhoneNumber { get { return _phoneNumber?.ToUpper(); } set { _phoneNumber = value?.ToUpper(); } }
        private string _phoneNumber;

        /// <summary>
        /// 
        /// </summary>
        public string IsActive { get { return _isActive?.ToUpper(); } set { _isActive = value?.ToUpper(); } }
        private string _isActive;

        /// <summary>
        /// 
        /// </summary>
        public string csrInit { get { return _csrInits?.ToUpper(); } set { _csrInits = value?.ToUpper(); } }
        private string _csrInits;
        /// <summary>
        /// Get valid user id from valid user table
        /// </summary>
        public string ValidUserId { get { return _validUserId?.ToUpper(); } set { _validUserId = value?.ToUpper(); } }
        private string _validUserId;
        public string UserName { get; set; }
        public RoleViewModel roleViewModel { get; set; }
        public IEnumerable<PermissionViewModel> PermissionViewModel { get; set; }
        public int? DefaultLocNo { get; set; }
    }
}
