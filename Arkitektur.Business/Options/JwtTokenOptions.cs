using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arkitektur.Business.Options
{
    public class JwtTokenOptions
    {
        public string Issuer { get; set; } //https://api.arkitektur.com
        public string Audience { get; set; } //https://www.arkitektur.com
        public string Key { get; set; } //https://www.arkitektur.com
        public int ExpireInMinutes { get; set; } //https://www.arkitektur.com
    }
}
