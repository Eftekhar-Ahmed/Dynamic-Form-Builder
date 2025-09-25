using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiClassService
{
    [Serializable]
    public class JwtTokenUser
    {
        public string? UserId { get; set; } = "NOUSER";
        public string? Password { get; set; } = "#$^&%##%&**^%$*&";
        public int Expirhour { get; set; } = 6;
    }

    [Serializable]
    public class JwtTokenInfo
    {
        public bool istokenstr { get; set; } = false;
        public string tokenstr { get; set; } = "Nothing";
        public DateTime createtime { get; set; } = DateTime.UtcNow;
        public DateTime expirytime { get; set; } = DateTime.UtcNow;
        public string tokenmsg { get; set; } = "Failed to create token";
    }
}
