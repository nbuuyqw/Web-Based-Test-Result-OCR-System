using FastDevelopment.Model.Bus;
using FastDevelopment.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FastDevelopment.Controllers
{
    public class TestInfoController : BaseController<TestInfo>
    {
        //
        // GET: /TestInfo/
        public override ActionResult GetAll()
        {
            try
            {
                var strSql = " select * from testinfo t left join deviceinfo d on t.DeviceID=d.DeviceID left join resultinfo r on t.TestID = r.TestID where 1=1 ";
                var testState = this.Request["TestState"];
                if (!testState.IsNullOrEmpty())
                {
                    strSql += " and TestState='" + testState + "'  ";
                }

                var testID = this.Request["TestID"];
                if (!testID.IsNullOrEmpty())
                {
                    strSql += " and t.TestID like '%" + testID + "%'  ";
                }
                var deviceID = this.Request["DeviceID"];
                if (!deviceID.IsNullOrEmpty())
                {
                    strSql += " and t.DeviceID like '%" + deviceID + "%'  ";
                }
                var manufactor = this.Request["Manufactor"];
                if (!manufactor.IsNullOrEmpty())
                {
                    strSql += " and d.Manufactor like '%" + manufactor + "%'  ";
                }

                strSql += " order by t.TestID asc ";
                var list = DB.Ado.SqlQuery<TestInfo>(strSql);
                return CustomJson(list, list.Count);
            }
            catch (Exception ex)
            {
                LogHelper.LogMsg(Request.RawUrl + " ex: " + ex.Message);
                return CustomJson(ex.Message);
            }
        }



        public ActionResult AddTest(TestInfo model)
        {
            try
            {
                if (model.TestID > 0)
                {
                    var entity = DB.Queryable<TestInfo>().InSingle(model.TestID);
                    if (entity != null)
                    {
                        return CustomJson("TestID " + model.DeviceID + " 已存在!");
                    }
                }

                var device = DB.Queryable<DeviceInfo>().InSingle(model.DeviceID);
                if (device == null)
                {
                    return CustomJson("未找到编号为 " + model.DeviceID + " 的设备信息，请先添加设备!");
                }

                model.TestState = "测试准备";
                var obj = DB.Insertable(model).ExecuteCommand();

                return CustomJson(obj > 0 ? true : false);
            }
            catch (Exception ex)
            {
                LogHelper.LogMsg(Request.RawUrl + " ex: " + ex.Message);
                return CustomJson(ex.Message);
            }
        }

        public ActionResult UpdateTest(TestInfo model)
        {
            try
            {
                if (model.TestID == 0) return CustomJson("TestID不能为空!");

                var entity = this.GetById(model.TestID);
                if (entity == null) return CustomJson("该条测试信息数据异常!");

                entity.DeviceID = model.DeviceID == 0 ? entity.DeviceID : model.DeviceID;
                entity.ProjectType = model.ProjectType.IsNullOrEmpty() ? entity.ProjectType : model.ProjectType;
                entity.GearPosition = model.GearPosition.IsNullOrEmpty() ? entity.GearPosition : model.GearPosition;
                entity.Percentage = model.Percentage.IsNullOrEmpty() ? entity.Percentage : model.Percentage;
                entity.DataMax = model.DataMax.IsNullOrEmpty() ? entity.DataMax : model.DataMax;
                entity.DataMin = model.DataMin.IsNullOrEmpty() ? entity.DataMin : model.DataMin;

                var obj = DB.Updateable(entity).ExecuteCommand();
                return CustomJson(obj > 0 ? true : false);
            }
            catch (Exception ex)
            {
                LogHelper.LogMsg(Request.RawUrl + " ex: " + ex.Message);
                return CustomJson(ex.Message);
            }
        }

        public ActionResult CompleteTest(int id, string testState)
        {
            try
            {
                if (id == 0) return CustomJson("测试编号不能为空!");
                if (testState.IsNullOrEmpty()) return CustomJson("测试状态不能为空!");

                var entity = this.GetById(id);
                if (entity == null) return CustomJson("该条测试信息数据异常!");

                entity.TestState = testState;
                if (testState == "测试完成")
                {
                    #region 写入报告信息表
                    var device = DB.Queryable<DeviceInfo>().InSingle(entity.DeviceID);
                    var result = DB.Queryable<ResultInfo>().InSingle(entity.TestID);

                    var report = new ReportInfo { };
                    report.DeviceID = entity.DeviceID;
                    report.DeviceName = device == null ? "" : device.DeviceName;
                    report.Manufactor = device == null ? "" : device.Manufactor;
                    report.ProductionPlace = device == null ? "" : device.ProductionPlace;
                    report.TestDate = DateTime.Now;
                    report.TestID = entity.TestID;
                    report.ProjectType = entity.ProjectType;
                    report.GearPosition = entity.GearPosition;
                    report.Percentage = entity.Percentage;
                    report.DataMax = entity.DataMax;
                    report.DataMin = entity.DataMin;
                    report.Temprature = result == null ? "" : result.Temprature;
                    report.TestResult = result == null ? "" : result.TestResult;
                    report.SecondaryVoltage = result == null ? "" : result.SecondaryVoltage;
                    report.Humidity = result == null ? "" : result.Humidity;
                    report.Tanφ = result == null ? "" : result.Tanφ;

                    DB.Insertable(report).ExecuteCommand();

                    #endregion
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