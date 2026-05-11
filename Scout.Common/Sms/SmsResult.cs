using System;
using System.Collections.Generic;
using System.Text;

namespace Scout.Common.Sms
{
    public class SmsResult
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Success { get; set; }
        /// <summary>
        /// 执行返回的Code
        /// </summary>
        public ApiCodeEnum Code { get; set; }

        /// <summary>
        /// 消息说明内容
        /// </summary>
        public string Message { get; set; }

    }
}
