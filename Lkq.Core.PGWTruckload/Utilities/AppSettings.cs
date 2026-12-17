using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lkq.Core.PGWTruckload.Utilities
{
  public  class AppSettings
    {
        public string Audience { get; set; }
        public string Issuer { get; set; }
        public string SecurityKey { get; set; }
        public int ExpirationHours { get; set; }
        public string BipassUserId { get; set; }
        public string CheckExpiration { get; set; }
        public string APPTLConnStr { get; set; }

    }
}
