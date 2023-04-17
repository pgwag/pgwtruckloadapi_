using Microsoft.IdentityModel.Clients.ActiveDirectory;

namespace Lkq.Utilities.PGWTruckload
{
    public class RoleActionFilter
    {
        private bool _auth;

        public void OnAuthentication(AuthenticationContext filterContext)
        {
            ////Logic for making a user authenticate  
            //_auth = (filterContext.ActionDescriptor.GetCustomAttributes(
            //    typeof(OverrideAuthenticationAttribute), true).Length == 0);
        }

        //public void OnAuthenticationChallenge(AuthenticationChallengeContext filterContext)
        //{
        //    //var user = filterContext.HttpContext.User;

        //    //if (user == null || !user.Identity.IsAuthenticated)
        //    //{
        //    //    filterContext.Result = new HttpUnauthorizedResult();
        //    //}
        //}
    }
}
