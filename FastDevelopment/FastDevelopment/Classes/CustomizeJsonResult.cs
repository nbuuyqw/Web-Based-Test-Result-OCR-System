using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FastDevelopment.Classes
{
    public class CustomizeJsonResult : ActionResult
    {
        private string json = string.Empty;

        public CustomizeJsonResult(string json)
        {
            this.json = json;
        }

        public override void ExecuteResult(ControllerContext context)
        {
            if (string.IsNullOrEmpty(json))
            {
                new EmptyResult().ExecuteResult(context);
                return;
            }
            context.HttpContext.Response.ContentType = "application/json";

            context.HttpContext.Response.Write(json);
        }
    }
}