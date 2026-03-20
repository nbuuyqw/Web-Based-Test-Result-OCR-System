using FastDevelopment.Model.API;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FastDevelopment.Classes
{
    public class JsonResultHelper
    {

        public static string GenerateResultJson(string msg, bool success = false)
        {
            var obj = new
            {
                success = success,
                message = msg
            };
            return JsonConvert.SerializeObject(obj);
        }

        public static string GenerateResultJson(object data, JsonContentType type = JsonContentType.Model, int count = 0)
        {
            if (data == null)
            {
                return string.Empty;
            }
            switch (type)
            {
                case JsonContentType.Model:
                    return GenerateModelJson(data);
                case JsonContentType.Grid:
                    return GenerateListJson(data, count);
                case JsonContentType.Tree:
                    return GenerateTreeJson(data);
                default:
                    return GenerateModelJson(data);
            }
        }

        private static string GenerateModelJson(object data)
        {
            //var obj = new ApiResultModel
            //{
            //    StatusCode = "200",
            //    Success = true,
            //    Data = data,
            //    Message = ""
            //};
            return JsonConvert.SerializeObject(data);
        }

        private static string GenerateListJson(object data, int count)
        {
            var obj = new
            {
                totalCount = count,
                rowsData = data
            };
            return JsonConvert.SerializeObject(obj);
        }

        private static string GenerateTreeJson(object data)
        {
            return JsonConvert.SerializeObject(data);
        }
    }
}
