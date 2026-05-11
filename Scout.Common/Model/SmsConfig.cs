using System;
using System.Collections.Generic;
using System.Text;

namespace Scout.Common.Model
{
    public class SmsConfig
    {
        /// <summary>
        /// 所属应用Id
        /// </summary>
        public string AppId { get; set; }


        /// <summary>
        /// 发送短信地址
        /// </summary>
        public string SmsUrl { get; set; }
    }
}
