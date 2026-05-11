using Scout.Common.Model;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Scout.Common.Sms
{
    public class SmsClient
    {
        private readonly SmsConfig _smsConfig;

        public SmsClient(IOptions<SmsConfig> settingConfig)
        {
            _smsConfig = settingConfig.Value;
        }

        /// <summary>
        /// 手机发送信息
        /// </summary>
        /// <param name="messageContent">消息内容实体</param>
        /// <param name="telephone">需要发送的手机号码</param>
        /// <param name="appid">平台申请的appid</param>
        /// <param name="templateParas">模板参数（验证码参数）</param>
        /// <param name="url">地址</param>
        /// <returns></returns>
        public SmsResult SendMessage(string messageContent, string telephone, string templateParas)
        {
            SmsRequest request = new SmsRequest()
            {
                AppId = _smsConfig.AppId,
                Moblies = telephone,
                SMS_Content = messageContent,
                TemplateParas = $"[\"{ templateParas }\"]",
                Timestamp = SignatureHelper.ConvertDateTimeToLong(DateTime.Now).ToString(),
            };
            Dictionary<string, string> ApiInfoDic = SignatureHelper.ObjectToMap(request);//对象转成字典类型
            request.Sinature = SignatureHelper.GetSinature(ApiInfoDic);
            try
            {
                var resultstr = HttpHelper.HttpPost(_smsConfig.SmsUrl, JsonConvert.SerializeObject(request));
                return JsonConvert.DeserializeObject<SmsResult>(resultstr);
            }
            catch
            {
                throw new MessageException("发送短信失败,请重试!");
            }
        }

        /// <summary>
        /// 手机发送信息
        /// </summary>
        /// <param name="messageContent">消息内容实体</param>
        /// <param name="telephone">需要发送的手机号码</param>
        /// <param name="appid">平台申请的appid</param>
        /// <param name="templateParas">模板参数（验证码参数）</param>
        /// <returns></returns>
        public async Task<SmsResult> SendMessageAsync(string messageContent, string telephone, string templateParas)
        {
            SmsRequest request = new SmsRequest()
            {
                AppId = _smsConfig.AppId,
                Moblies = telephone,
                SMS_Content = messageContent,
                TemplateParas = $"[\"{ templateParas }\"]",
                Timestamp = SignatureHelper.ConvertDateTimeToLong(DateTime.Now).ToString(),
            };
            Dictionary<string, string> ApiInfoDic = SignatureHelper.ObjectToMap(request);//对象转成字典类型
            request.Sinature = SignatureHelper.GetSinature(ApiInfoDic);
            try
            {
                var resultstr = await HttpHelper.HttpPostAsync(_smsConfig.SmsUrl, JsonConvert.SerializeObject(request));
                return JsonConvert.DeserializeObject<SmsResult>(resultstr);
            }
            catch
            {
                throw new MessageException("发送短信失败,请重试!");
            }
        }

    }
}
