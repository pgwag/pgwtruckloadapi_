using Lkq.Core.PGWTruckload.Interfaces;
using Lkq.Core.PGWTruckload.Utilities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.DirectoryServices.AccountManagement;
using Lkq.Core.PGWTruckload;
using Lkq.Data.PGWTruckload.Interfaces;

namespace Lkq.Api.PGWTruckload.Middleware
{
    public class TokenProviderOptionsExtn : TokenProviderOptions
    {
        private SymmetricSecurityKey SigningKey;
        private AppSettings AppSettings { get; set; }
        
        public TokenProviderOptionsExtn(AppSettings settings)
        {
            this.AppSettings = settings;
            this.Audience = settings.Audience;
            this.Expiration = TimeSpan.FromHours(settings.ExpirationHours);
            this.Issuer = settings.Issuer;
            this.Path = "/token";

            SigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SecurityKey));
            this.SigningCredentials = new SigningCredentials(SigningKey, SecurityAlgorithms.HmacSha256);


            this.EnvelopeObject = new Func<HttpContext, string, Task<object>>(async (ctx, username) =>
            {
                IAppUser appuser = (IAppUser)ctx.RequestServices.GetService(typeof(IAppUser));
                var rtn = await appuser.GetUserBranches(username.Length > 7 ? username.Substring(0, 7) : username);
                return rtn;
            });
            this.IdentityResolver = new Func<string, string, HttpContext, Task<System.Security.Claims.ClaimsIdentity>>(async (username, password, ctx) =>
            {
                //var authuser = await ctx.AuthenticateAsync(JwtBearerDefaults.AuthenticationScheme);
                //if (authuser.Succeeded)
                //{
                //    var refreshtypes = new List<string>() { JwtRegisteredClaimNames.Sub, JwtRegisteredClaimNames.Typ, ClaimTypes.Name };
                //    return new ClaimsIdentity(authuser.Principal.Claims.Where(x => refreshtypes.Any(y => y == x.Type)).ToList());
                //}
                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                    return null;
                
                    using (PrincipalContext pc = new PrincipalContext(ContextType.Domain, "PGWAG"))
                    {
                        username = username.ToUpper();
                        // validate the credentials
                        bool isValid = pc.ValidateCredentials(username, password, ContextOptions.Negotiate);
                       // bool isValid = true;
                        isValid = isValid || (settings.BipassUserId == username);
                    if (isValid)
                    {
                        IUserRepository appuser = (IUserRepository)ctx.RequestServices.GetService(typeof(IUserRepository));

                        AppUser userinfo = new AppUser { UserType = string.Empty, LastName = string.Empty, FirstName = string.Empty, Email = string.Empty };
                        var claims = new List<Claim> { new Claim(JwtRegisteredClaimNames.Sub, username),
                                                       new Claim(JwtRegisteredClaimNames.UniqueName, username.Length > 7 ? username.Substring(0, 7) : username),
                                                       new Claim(JwtRegisteredClaimNames.Typ, userinfo.UserType)};
                        var validuser = await appuser.GetUserDetailsfromAgility(claims.Where(x => x.Type == "unique_name").Select(x => x.Value).FirstOrDefault().ToUpper());
                        claims.Add(new Claim(JwtRegisteredClaimNames.Email, validuser.EmailADDR));
                        claims.Add(new Claim(ClaimTypes.Name, $"{validuser.LastName}, {validuser.FirstName}"));
                        return new ClaimsIdentity(claims);
                    }
                    else
                        return null;
                    }
                
            });

        }
        public TokenValidationParameters ValidationParameters()
        {
            return new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = SigningKey,

                ValidateIssuer = false,
                ValidIssuer = this.Issuer,

                ValidateAudience = true,
                ValidAudience = this.Audience,

                ValidateLifetime = this.AppSettings.CheckExpiration == "Y",

                ClockSkew = TimeSpan.Zero,
                AuthenticationType = JwtBearerDefaults.AuthenticationScheme
            };

        }
    }
}
