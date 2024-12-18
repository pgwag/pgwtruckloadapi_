namespace Lkq.ViewModel.PGWTruckload
{
    public class UserFilterViewModel
    {
        //[StringLength(6)]
        public string UserName { get { return _userName?.ToUpper(); } set { _userName = value?.ToUpper(); } }
        private string _userName;
        //[MinLength(3)]
        public string Email { get { return _email?.ToUpper(); } set { _email = value?.ToUpper(); } }
        private string _email;
        //[MinLength(3)]
        public string PhoneNumber { get { return _phoneNumber?.ToUpper(); } set { _phoneNumber = value?.ToUpper(); } }
        private string _phoneNumber;
        public string RoleName { get { return _roleName?.ToUpper(); } set { _roleName = value?.ToUpper(); } }
        private string _roleName;

        public int? DefaultLocNo { get; set; }
    }
}
