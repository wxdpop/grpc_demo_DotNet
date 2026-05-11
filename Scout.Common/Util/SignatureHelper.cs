using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Linq;
using System.Reflection;

namespace Scout.Common
{
    public class SignatureHelper
    {
        /// <summary>
        /// 获取参数签名
        /// </summary>
        /// <param name="url">需要生成签名的url</param>
        /// <param name="secret">加密秘钥</param>
        /// <returns></returns>
        public static string GenerateSignature(string url, string secret)
        {
            string result = string.Empty;

            int index = url.IndexOf("?");
            if (index > -1)
            {
                //将参数按参数名进行排序，然后对参数值进行加密
                string paramStr = url.Substring(index + 1);
                string[] paramKeyValues = paramStr.Split('&');
                Array.Sort(paramKeyValues);
                StringBuilder paramValueStr = new StringBuilder();
                foreach (string param in paramKeyValues)
                {
                    string[] paramKeyValue = param.Split(new char[] { '=' }, 2);
                    paramValueStr.Append(paramKeyValue[1]);
                }
                paramValueStr.Append(secret);
                result = CryptoUtil.EncryptMD5(paramValueStr.ToString());

                //LogHelper.Logger.Info($"url:{url}, secret:{secret}, 排序后参数值:{paramValueStr.ToString()}, sign:{result}");
            }

            return result;
        }

        /// <summary>
        /// 获取参数签名
        /// </summary>
        /// <param name="paramDic">参数键值对</param>
        /// <param name="secret">加密秘钥</param>
        /// <returns></returns>
        public static string GenerateSignature(SortedDictionary<string, string> paramDic, string secret)
        {
            if (paramDic.Count > 0)
            {
                string paramStr = string.Concat(string.Join("", paramDic.Values), secret);
                return CryptoUtil.EncryptMD5(paramStr);
            }
            return "";
        }

        /// <summary>
        /// 获取参数签名
        /// </summary>
        /// <param name="paramList">参数键值对</param>
        /// <param name="secret">加密秘钥</param>
        /// <returns></returns>
        public static string GenerateSignature(SortedList<string, string> paramList, string secret)
        {
            if (paramList.Count > 0)
            {
                string paramStr = string.Concat(string.Join("", paramList.Values), secret);
                return CryptoUtil.EncryptMD5(paramStr);
            }
            return "";
        }



        /// <summary>
        /// 根据ASCII排序参数 排序成 a=value1&b=value2
        /// </summary>
        /// <param name="paramsMap"></param>
        /// <returns></returns>
        public static String OrderDictionary(Dictionary<string, string> paramsMap)
        {
            var vDic = from objDic in paramsMap orderby objDic.Key ascending select objDic;
            StringBuilder str = new StringBuilder();
            foreach (KeyValuePair<string, string> kv in vDic)
            {
                string pkey = kv.Key.ToLower();
                string pvalue = kv.Value;
                str.Append(pkey + "=" + pvalue + "&");
            }
            String result = str.ToString().Substring(0, str.ToString().Length - 1);
            return result;
        }

        /// <summary>  
        /// 将c# DateTime时间格式转换为Unix时间戳格式  
        /// </summary>  
        /// <param name="time">时间</param>  
        /// <returns>long</returns>  
        public static long ConvertDateTimeToLong(DateTime time)
        {
            DateTime startTime = TimeZoneInfo.ConvertTime(new DateTime(1970, 1, 1, 0, 0, 0, 0), TimeZoneInfo.Local);
            long t = (time.Ticks - startTime.Ticks) / 10000;   //除10000调整为13位      
            return t;
        }

        /// <summary>        
        /// 时间戳转为C#格式时间        
        /// </summary>        
        /// <param name=”timeStamp”></param>        
        /// <returns></returns>        
        public static DateTime ConvertLongToDateTime(long timeStamp)
        {
            DateTime dtStart = TimeZoneInfo.ConvertTime(new DateTime(1970, 1, 1, 0, 0, 0, 0), TimeZoneInfo.Local);
            long lTime = timeStamp * 10000;
            TimeSpan toNow = new TimeSpan(lTime);
            return dtStart.Add(toNow);
        }

        /// <summary>  
        /// SHA1 加密，返回小写字符串  
        /// </summary>  
        /// <param name="content">需要加密字符串</param>  
        /// <param name="encode">指定加密编码</param>  
        /// <returns>返回40位大写字符串</returns>  
        public static string SHA1(string content, Encoding encode)
        {
            try
            {
                SHA1 sha1 = new SHA1CryptoServiceProvider();
                byte[] bytes_in = encode.GetBytes(content);
                byte[] bytes_out = sha1.ComputeHash(bytes_in);
                sha1.Dispose();

                var sb = new StringBuilder();
                foreach (byte b in bytes_out)
                {
                    sb.Append(b.ToString("x2"));
                }
                //所有字符转为小写
                return sb.ToString().ToLower();
            }
            catch (Exception ex)
            {
                throw new Exception("SHA1加密出错：" + ex.Message);
            }
        }

        /// <summary>
        /// 构建签名
        /// </summary>
        /// <param name="Info"></param>
        /// <returns></returns>
        public static string GetSinature(Dictionary<string, string> Info)
        {
            return SHA1(OrderDictionary(Info), Encoding.UTF8);
        }
        /// <summary>
        /// 检查数字签名是否合法
        /// </summary>
        /// <param name="SinStr"></param>
        /// <param name="Info"></param>
        /// <returns></returns>
        public static bool CheckSinature(string SinStr, Dictionary<string, string> Info)
        {
            if (SinStr == GetSinature(Info))
                return true;
            return false;
        }
        /// <summary>
        /// 将当前对象转化成字典类型
        /// </summary>
        /// <param name="obj">需要转化的对象</param>
        /// <returns></returns> 
        public static Dictionary<string, string> ObjectToMap(object obj)
        {
            Dictionary<string, string> map = new Dictionary<string, string>();

            Type t = obj.GetType(); // 获取对象对应的类， 对应的类型

            PropertyInfo[] prop = t.GetProperties(BindingFlags.Public | BindingFlags.Instance); // 获取当前type公共属性

            foreach (PropertyInfo p in prop)
            {
                MethodInfo m = p.GetGetMethod();

                if (m != null && m.IsPublic)
                {
                    // 进行判NULL处理
                    if (m.Invoke(obj, new object[] { }) != null)
                    {
                        map.Add(p.Name, m.Invoke(obj, new object[] { }).ToString()); // 向字典添加元素
                    }
                }
            }
            return map;
        }
    }
}
