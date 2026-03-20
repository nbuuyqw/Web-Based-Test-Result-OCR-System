//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Web;
//using System.Web.Mvc;

//namespace FastDevelopment.Controllers
//{
//    public class HomeController : BaseController<object>
//    {
//        public ActionResult Index()
//        {
//            return View();
//        }

//        public ActionResult About()
//        {
//            ViewBag.Message = "Your application description page.";

//            return View();
//        }

//        public ActionResult Contact()
//        {
//            ViewBag.Message = "Your contact page.";

//            return View();
//        }

//        public ActionResult Start()
//        {
//            return CustomJson(true, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " 程序运行成功");
//        }

//        public ActionResult Start1()
//        {
//            return CustomJson(true, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " 程序运行成功111111111");
//        }

//        [Route("home1111/getByTeacher1111/{teaName}")]
//        public ActionResult getByTeacher(string teaName)
//        {
//            var list = new List<Object>();
//            var model = new
//            {
//                cName = "数据库原理",
//                expName = "多表查询",
//                labLocation = "明理楼C405",
//                expTime = "2021/5/3",
//                teaName = "夏雪",
//                expSession = "上午3-4节",
//                expHour = "2",
//                expType = "必修",
//                expPurpose = "利用所学知识，完成数据库多表查询"
//            };
//            list.Add(model);

//            model = new
//            {
//                cName = "数据库原理",
//                expName = "增删改查",
//                labLocation = "明理楼C405",
//                expTime = "2021/5/11",
//                teaName = "夏雪",
//                expSession = "下午7-8节",
//                expHour = "2",
//                expType = "必修",
//                expPurpose = "利用所学知识，完成数据的增删改查"
//            };
//            list.Add(model);

//            model = new
//            {
//                cName = "数据库原理",
//                expName = "数据库表设计",
//                labLocation = "明理楼C405",
//                expTime = "2022/3/24",
//                teaName = "夏雪",
//                expSession = "下午7-8节",
//                expHour = "2",
//                expType = "必修",
//                expPurpose = "利用所学知识，完成对数据库表的设计"
//            };
//            list.Add(model);

//            model = new
//            {
//                cName = "计算机组成原理",
//                expName = "计算机结构",
//                labLocation = "明理楼C406",
//                expTime = "2021/9/12",
//                teaName = "夏雪",
//                expSession = "下午7-8节",
//                expHour = "2",
//                expType = "必修",
//                expPurpose = "利用所学知识，完成对计算机结构的深入理解"
//            };
//            list.Add(model);

//            return CustomJson(list, list.Count);
//        }


//        public ActionResult H123()
//        {
//            var cardType = (Request["type"] == "" || Request["type"] == null) ? "" : Request["type"].ToString() == "-1" ? "" : Request["type"].ToString();
//            var sql = string.Empty;

//            StringBuilder sb = new StringBuilder();

//            return Json(new { success = true, message ="hahahhahaha"}, JsonRequestBehavior.AllowGet);
//            return new ContentResult { Content = "hhhhhhhhhhhhhhh"};
//            return new JsonResult()
//            {
//                Data = new
//                { success = true, message = "hahahhahaha" },
//                JsonRequestBehavior = JsonRequestBehavior.AllowGet//加上这一句
//            };


//        }


//    }
//}