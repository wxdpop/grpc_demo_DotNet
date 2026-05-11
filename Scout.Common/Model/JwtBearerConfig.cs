using System;
using System.Collections.Generic;
using System.Text;

namespace Scout.Common
{
    /// <summary>
    /// jwt 签名信息
    /// </summary>
    public class JwtBearerConfig
    {
        public bool IsEnabled { get; set; }

        public string SecurityKey { get; set; }

        public string Issuer { get; set; }

        public string Audience { get; set; }

        public int TokenValidity { get; set; }

    }
}
