using System;
using System.Security.Cryptography;
using System.Text;

namespace Scout.Common
{
    /// <summary>
    /// 加密类
    /// </summary>
    public class CryptoUtil
    {
        /// MD5加密
        /// </summary>
        /// <param name="encryptString">待加密的字符串</param>
        /// <returns>加密过的字符串</returns>
        public static string EncryptMD5(string encryptString)
        {
            byte[] result = Encoding.UTF8.GetBytes(encryptString);
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] output = md5.ComputeHash(result);
            string encryptResult = BitConverter.ToString(output).Replace("-", "");
            return encryptResult;
        }

       
    }
}
