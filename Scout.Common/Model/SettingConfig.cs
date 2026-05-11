using System;
using System.Collections.Generic;
using System.Text;

namespace Scout.Common.Model
{
    public class SettingConfig
    {
        /// <summary>
        /// 是否发送短信，1.发送，0.不发送，验证码默认123456
        /// </summary>
        public int IsSendPhoneCode { get; set; }
    }
}
