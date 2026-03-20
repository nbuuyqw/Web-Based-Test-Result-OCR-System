using FastDevelopment.Model.Bus;
using FastDevelopment.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FastDevelopment.Controllers
{
    public class ReportInfoController : BaseController<ReportInfo>
    {
        //
        // GET: /ReportInfo/ 
        public ActionResult GetByTestID(int id)
        {
            try
            {
                if (id == 0) return CustomJson(false);
                var entity = DB.Queryable<ReportInfo>().Where(x => x.TestID == id).ToList().FirstOrDefault();
                return CustomDataJson(entity);
            }
            catch (Exception ex)
            {
                LogHelper.LogMsg(Request.RawUrl + " ex: " + ex.Message);
                return CustomJson(ex.Message);
            }
        }
    }
}