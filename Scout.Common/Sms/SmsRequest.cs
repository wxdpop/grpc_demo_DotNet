using System;

namespace Scout.Common.Sms
{
    public class SmsRequest
    {
        /// <summary>
        /// 验签字符串
        /// </summary>
        public string Sinature { get; set; }

        /// <summary>
        /// 时间戳
        /// </summary>
        public string Timestamp { get; set; }

        /// <summary>
        /// appid
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// "发送手机号码数组" 多个号码以逗号分隔
        /// </summary>
        public string Moblies { get; set; }

        /// <summary>
        /// "短信内容",（模板短信为变量格式 ， 文本模式必须添加运营商签名符号）
        /// </summary>
        public string SMS_Content { get; set; }

        /// <summary>
        /// 模板变量（双变量模板示例:模板内容为"您有${NUM_2}件快递请到${TXT_20}领取"时,templateParas可填写为"[\"3\",\"人民公园正门\"]"）
        /// </summary>
        public string TemplateParas { get; set; }
    }  
}
