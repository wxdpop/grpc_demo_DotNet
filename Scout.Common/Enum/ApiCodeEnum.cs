using System;
using System.Collections.Generic;
using System.Text;

namespace Scout.Common
{
    public enum ApiCodeEnum
    {
        /// <summary>
        /// 系统错误
        /// </summary>
        SystemError = 0,

        /// <summary>
        /// 成功
        /// </summary>
        Success = 1,

        /// <summary>
        /// 业务状态
        /// </summary>
        Business = 2,

        /// <summary>
        /// 无权限
        /// </summary>
        NoAuth = 3,

        /// <summary>
        /// 会话被挤出
        /// </summary>
        Supplant = 4
    }

}
