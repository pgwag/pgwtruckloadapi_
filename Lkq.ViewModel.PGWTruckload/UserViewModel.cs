namespace Lkq.ViewModel.PGWTruckload
{
    public class UserViewModel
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
        public int? DefaultLocNo { get;set; }
    }
}
