using System;
using System.Collections.Generic;
using System.Text;

namespace Scout.Common
{
    public class PlatformConst
    {
        public const string TokenPrefix = "Bearer ";


        public const string DefaultPassword = "Fz123456";//默认密码


        /// <summary>
        /// 区域缓存Key  string 存储 json格式集合
        /// </summary>
        public const string Area_List_Key = "AreaList";

        /// <summary>
        /// 产品线缓存Key string 存储 json格式集合
        /// </summary>
        public const string Product_List_Key = "ProductList";

        /// <summary>
        /// 菜单缓存Key string 存储 json格式集合
        /// </summary>
        public const string Menu_List_Key = "MenuList";

        /// <summary>
        /// 手机短息验证码 格式PhoneCode:17722618150
        /// </summary>
        public const string Phone_Code_Key = "PhoneCode";

    }
}
