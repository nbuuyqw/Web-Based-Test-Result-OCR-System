using FastDevelopment.Model.Bus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using FastDevelopment.Utils;

namespace FastDevelopment.Controllers
{
    public class DeviceInfoController : BaseController<DeviceInfo>
    {
        //
        // GET: /DeviceInfo/

        public ActionResult AddDevice(DeviceInfo model)
        {
            try
            {
                if (model.DeviceID > 0)
                {
                    var entity = DB.Queryable<DeviceInfo>().InSingle(model.DeviceID);
                    if (entity != null)
                    {
                        return CustomJson("设备编号 "+model.DeviceID+" 已存在!");
                    }
                }
                var obj = DB.Insertable(model).ExecuteCommand();
                return CustomJson(obj > 0 ? true : false);
            }
            catch (Exception ex)
            {
                LogHelper.LogMsg(Request.RawUrl + " ex: " + ex.Message);
                return CustomJson(ex.Message);
            }
        }

        public ActionResult UpdateDevice(DeviceInfo model)
        {
            try
            {
                if (model.DeviceID == 0) return CustomJson("设备编号不能为空!");

                var entity = this.GetById(model.DeviceID);
                if (entity == null) return CustomJson("该条设备信息数据异常!");

                entity.DeviceName = model.DeviceName.IsNullOrEmpty() ? entity.DeviceName : model.DeviceName;
                entity.Manufactor = model.Manufactor.IsNullOrEmpty() ? entity.Manufactor : model.Manufactor;
                entity.ProductionPlace = model.ProductionPlace.IsNullOrEmpty() ? entity.ProductionPlace : model.ProductionPlace;
                if (model.ProduceDate.ToString("yyyy-MM-dd") != "0001-01-01")
                {
                    entity.ProduceDate = model.ProduceDate;
                }
                var obj = DB.Updateable(entity).ExecuteCommand();
                return CustomJson(obj > 0 ? true : false);
            }
            catch (Exception ex)
            {
                LogHelper.LogMsg(Request.RawUrl + " ex: " + ex.Message);
                return CustomJson(ex.Message);
            }
        }

    }
}