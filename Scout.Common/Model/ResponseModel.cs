using System;
using System.Collections.Generic;
using System.Text;

namespace Scout.Common.Model
{
    public class ResponseModel
    {
        public ResponseModel()
        {
            this.Code = ApiCodeEnum.Success;
        }

        /// <summary>
        /// 返回的业务数据
        /// </summary>
        public dynamic Data { get; set; }

        /// <summary>
        /// 状态码 0.系统错误,需要前台统一提示 1.正常, 2.业务错误，可以直接弹出message 3. 未授权
        /// </summary> 
        public ApiCodeEnum Code { get; set; }

        /// <summary>
        /// 错误内容
        /// </summary>      
        public string Message { get; set; }




    }
}
