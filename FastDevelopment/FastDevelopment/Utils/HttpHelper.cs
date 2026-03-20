using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;

namespace FastDevelopment.Utils
{
    public class HttpHelper
    {
        public static T TEntityPost<T>(object obj, string testUrl, string ContentType = "application/x-www-form-urlencoded;charset=UTF-8") where T : class
        {
            var strLogRemark = System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name + "/" + System.Reflection.MethodBase.GetCurrentMethod().Name;
            var resultStr = string.Empty;
            try
            {
                resultStr = Post(testUrl, ContentType, obj);
                T resultbase = JsonConvert.DeserializeObject<T>(resultStr);
                return resultbase;
            }
            catch (Exception ex)
            {
                LogHelper.LogMsg(strLogRemark + " 【ex】：" + ex.Message);
                return default(T);
            }
        }


        public static string GetHttpResponse(string url)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";
            request.ContentType = "text/html;charset=UTF-8";
            request.UserAgent = null;

            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            Stream myResponseStream = response.GetResponseStream();
            StreamReader myStreamReader = new StreamReader(myResponseStream, Encoding.GetEncoding("utf-8"));
            string retString = myStreamReader.ReadToEnd();
            myStreamReader.Close();
            myResponseStream.Close();

            return retString;
        }

        public static string Post(string testUrl, string ContentType = "application/x-www-form-urlencoded;charset=UTF-8", object obj = null)
        {
            var strLogRemark = System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name + "/" + System.Reflection.MethodBase.GetCurrentMethod().Name;
            var resultStr = string.Empty;
            try
            {
                LogHelper.LogMsg(strLogRemark + " testUrl :" + testUrl);
                var request = (HttpWebRequest)WebRequest.Create(testUrl);
                request.Method = "Post";
                request.ContentType = ContentType;
                var jsonParam = JsonConvert.SerializeObject(obj);
                var byteData = Encoding.UTF8.GetBytes(jsonParam);
                var length = byteData.Length;
                request.ContentLength = length;
                var writer = request.GetRequestStream();
                writer.Write(byteData, 0, length);
                writer.Close();

                var response = (HttpWebResponse)request.GetResponse();
                resultStr = new StreamReader(response.GetResponseStream(), Encoding.GetEncoding("utf-8")).ReadToEnd();
            }
            catch (Exception ex)
            {
                LogHelper.LogMsg(strLogRemark + " 【ex】：" + ex.Message);
            }
            return resultStr;
        }
    }
}
