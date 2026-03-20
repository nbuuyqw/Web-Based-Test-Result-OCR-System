using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

//[assembly: log4net.Config.XmlConfigurator(ConfigFile = "log4net.config", ConfigFileExtension = "config", Watch = true)]
[assembly: log4net.Config.XmlConfigurator(Watch = true)]
namespace FastDevelopment.Utils
{
    public class LogHelper
    {
        private static ILog Log = log4net.LogManager.GetLogger(typeof(string));

        /// <summary>
        /// 消息记录日志
        /// </summary>
        /// <param name="msg"></param>
        public static void LogMsg(string msg)
        {
            Log.Info(msg.ToString());
        }

        #region 配置的输出都一样
        /// <summary>
        /// 异常日志
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="ex"></param>
        private static void LogError(string msg = "异常")
        {
            Log.Error(msg);
        }

        /// <summary>
        /// 警告日志
        /// </summary>
        /// <param name="msg"></param>
        private static void LogWarn(string msg)
        {
            Log.Warn(msg);
        }

        /// <summary>
        /// 信息记录日志
        /// </summary>
        /// <param name="msg"></param>
        private static void LogInfo(string msg)
        {
            Log.Info(msg.ToString());
        }

        /// <summary>
        /// Debug日志
        /// </summary>
        /// <param name="msg"></param>
        private static void LogDebug(string msg)
        {
            Log.Debug(msg);
        }
        #endregion
    }
}