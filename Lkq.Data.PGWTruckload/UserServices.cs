using Lkq.Data.PGWTruckload.Interfaces;
using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Threading.Tasks;

namespace Lkq.Data.PGWTruckload
{
    public class UserService : IUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        
        public UserService(IHttpContextAccessor httpContextAccessor)
        {
            this._httpContextAccessor = httpContextAccessor;
        }

        public async Task<string> GetLoggedOnUserUniqueId()
        {
            var tokenString = _httpContextAccessor.HttpContext.Request.Headers["Authorization"].Count > 0 ? _httpContextAccessor.HttpContext.Request.Headers["Authorization"][0] : null;
            if (string.IsNullOrWhiteSpace(tokenString))
                return string.Empty;
            var jwtEncodedString = tokenString.Substring(7);
            var token = new JwtSecurityToken(jwtEncodedString: jwtEncodedString);
            return token.Claims.FirstOrDefault(x => x.Type == "unique_name").Value;
        }

         public async Task<string> GetLoggedOnUserEmailId()
        {

            var tokenString = _httpContextAccessor.HttpContext.Request.Headers["Authorization"].Count > 0 ? _httpContextAccessor.HttpContext.Request.Headers["Authorization"][0] : null;
            if (string.IsNullOrWhiteSpace(tokenString))
                return string.Empty;
            var jwtEncodedString = tokenString.Substring(7);
            var token = new JwtSecurityToken(jwtEncodedString: jwtEncodedString);
            return token.Claims.FirstOrDefault(x => x.Type == "email").Value;
        }

        public async Task<string> GetLoggedOnUserName()
        {
            var tokenString = _httpContextAccessor.HttpContext.Request.Headers["Authorization"].Count > 0 ? _httpContextAccessor.HttpContext.Request.Headers["Authorization"][0] : null;
            if (string.IsNullOrWhiteSpace(tokenString))
                return string.Empty;
            var jwtEncodedString = tokenString.Substring(7);
            var token = new JwtSecurityToken(jwtEncodedString: jwtEncodedString);
            return token.Claims.FirstOrDefault(x => x.Type == "name").Value;
        }
        public async Task<string> GetLoggedOnUserId()
        {
            var validUserId = _httpContextAccessor.HttpContext.Request.Headers["ValidUserId"].Count > 0 ? _httpContextAccessor.HttpContext.Request.Headers["ValidUserId"][0] : null;
            if (string.IsNullOrEmpty(validUserId))
                return string.Empty;
            else
                return validUserId;
        }

        public async Task<string> GetOrderStatus()
        {
            var orderStatusCd = _httpContextAccessor.HttpContext.Request.Headers["OrderStatusCd"].Count > 0 ? _httpContextAccessor.HttpContext.Request.Headers["OrderStatusCd"][0] : null;
            if (string.IsNullOrEmpty(orderStatusCd))
                return string.Empty;
            else
                return orderStatusCd;
        }
    }
}
