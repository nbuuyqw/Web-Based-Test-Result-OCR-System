using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastDevelopment.Model.API
{
    /// <summary>
    /// 返回类型
    /// </summary>
    public class ApiResultModel
    {
        private string statusCode;
        private object data;
        private string message;
        private bool success;

        /// <summary>
        /// 状态代码
        /// </summary>
        public string StatusCode
        {
            get { return statusCode; }
            set { statusCode = value; }
        }

        /// <summary>
        /// 错误消息
        /// </summary>
        public string Message
        {
            get { return message; }
            set { message = value; }
        }

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Success
        {
            get { return success; }
            set { success = value; }
        }

        /// <summary>
        /// 返回的数据
        /// </summary>
        public object Data
        {
            get { return data; }
            set { data = value; }
        }
    }
}
