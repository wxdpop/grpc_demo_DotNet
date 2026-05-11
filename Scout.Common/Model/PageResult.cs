using System;
using System.Collections.Generic;
using System.Text;

namespace Scout.Common
{
    public class PageResult<T>
    {
        /// <summary>
        /// 当前页索引
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 总页数
        /// </summary>
        public int TotalIndex { get; set; }

        /// <summary>
        /// 总记录数
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 每页的记录数
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 数据集
        /// </summary>
        public List<T> Items { get; set; }
    }

    public class NextPageResult<T>
    {
        /// <summary>
        /// 当前页索引
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页的记录数
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 是否有下一页 ，0=没有下一页，1=有下一页
        /// </summary>
        public int HasMore { get; set; }

        /// <summary>
        /// 数据集
        /// </summary>
        public List<T> Items { get; set; }
    }

    public class PageGrpcResult<T>
    {
        /// <summary>
        /// 当前页索引
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 总页数
        /// </summary>
        public int TotalIndex { get; set; }

        /// <summary>
        /// 总记录数
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 每页的记录数
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 数据集
        /// </summary>
        public IEnumerator<T> Items { get; set; }
    }
    

}
