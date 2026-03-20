using FastDevelopment.Classes;
using FastDevelopment.Model.API;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FastDevelopment.Controllers
{
    public class BaseController<T> : Controller where T : class, new()
    {
        private static SqlSugarClient _db = null;
        public static SqlSugarClient DB
        {
            get
            {
                if (_db == null)
                {
                    _db = new SqlSugarClient(new ConnectionConfig()
                    {
                        ConnectionString = ConfigurationManager.ConnectionStrings["StrDBCon"].ConnectionString,
                        DbType = DbType.MySql,
                        InitKeyType = InitKeyType.Attribute,
                        IsAutoCloseConnection = true
                    });
                }
                return _db;
            }
        }

        public virtual ActionResult GetAll()
        {
            var list = DB.Queryable<T>();
            return CustomDataJson(list);
        }

        protected T GetById(int id)
        {
            var entity = DB.Queryable<T>().InSingle(id);
            return entity;
        }

        public virtual ActionResult Get(int id)
        {
            return CustomDataJson(GetById(id));
        }




        #region 生成返回Json对象
        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        ///<summary>
        ///把一个对象给弄成json
        ///</summary>
        ///<param name="obj"></param>
        ///<param name="type">想要json成哪种类型</param>
        ///<returns></returns>
        public virtual ActionResult CustomJson(object obj)
        {
            return new CustomizeJsonResult(JsonResultHelper.GenerateResultJson(obj));
        }
        /// <summary>
        /// 把一个集合给json了，多用于分页

        ///// </summary>
        ///// <param name="grid">集合对象</param>
        ///// <param name="count">总数量</param>
        ///// <returns></returns>
        //protected virtual CustomizeJsonResult CustomJson(object grid, int count)
        //{
        //    return new CustomizeJsonResult(JsonResultHelper.GenerateResultJson(grid, JsonContentType.Grid, count));
        //}

        protected CustomizeJsonResult CustomJson(object list, int count, bool success = true, string message = "")
        {
            if (success)
            {
                var m = new { success = success, rows = list, total = count };
                return BeJson(m);
            }
            else
            {
                var m = new { success = success, rows = list, total = count, message = message };
                return BeJson(m);
            }
        }

        protected CustomizeJsonResult BeJson(object model)
        {
            return new CustomizeJsonResult(Newtonsoft.Json.JsonConvert.SerializeObject(model));
        }


        protected virtual ActionResult CustomJson(object grid, int count, object footer)
        {
            var josn = new { rows = grid, total = count, footer = footer };
            return CustomJson(josn);
        }

        protected virtual CustomizeJsonResult CustomJson(Exception ex)
        {
            return CustomJson(this.GetInnerMessage(ex));
        }

        public virtual ActionResult CustomDataJson(object obj)
        {
            var json = new { success = true, data = obj };
            return CustomJson(json);
        }

        /// <summary>
        /// 返回执行结果
        /// </summary>
        /// <param name="success">成功or失败</param>
        /// <param name="message">信息</param>
        /// <param name="args">其他信息</param>
        /// <returns></returns>
        protected virtual CustomizeJsonResult CustomJson(bool success, string message = "", params string[] args)
        {
            return new CustomizeJsonResult(JsonResultHelper.GenerateResultJson(message, success));
        }

        /// <summary>
        /// 返回执行结果，如果只写第一个参数，则默认结果为FALSE
        /// </summary>
        /// <param name="message"></param>
        /// <param name="success"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        protected virtual CustomizeJsonResult CustomJson(string message, bool success = false, params string[] args)
        {
            return new CustomizeJsonResult(JsonResultHelper.GenerateResultJson(message));
        }

        private string GetInnerMessage(Exception ex)
        {
            if (ex.InnerException == null) return ex.Message;
            return GetInnerMessage(ex.InnerException);
        }
        #endregion
    }
}