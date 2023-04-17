using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lkq.Core.PGWTruckload.Interfaces
{
    public interface IAppUser
    {
        public Task<AppUser> Login(string userid);
        public Task<List<AppUserBranches>> GetUserBranches(string userid);
    }
}
