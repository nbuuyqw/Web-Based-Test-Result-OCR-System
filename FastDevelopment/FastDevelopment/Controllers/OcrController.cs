using FastDevelopment.Model.Bus;
using FastDevelopment.Utils;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace FastDevelopment.Controllers
{
    public class OcrController : BaseController<ResultInfo>
    {
        private static readonly string ImageFolder = AppDomain.CurrentDomain.BaseDirectory + "ImageFolder\\";
        //
        // GET: /Ocr/
        public ActionResult GetImage(string id)
        {
            try
            {
                var path = ImageFolder + id + "\\";
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                #region 下载图片==改为写死一张图片
                //var filePathName = path + id + ".jpg";
                //if (System.IO.File.Exists(filePathName))
                //{
                //    //如果已经有了，直接返回
                //    var obj1 = new { imageBase64 = ToBase64(filePathName) };
                //    return CustomDataJson(obj1);
                //}
                ////var webUrl = "http://101.43.133.27:8080/imageServlet-1.0-SNAPSHOT/test";
                //var webUrl = "http://img.dawn.tacoqueen.tech/images/4";

                //WebClient wclient = new WebClient();
                //wclient.BaseAddress = webUrl;
                //wclient.Encoding = Encoding.UTF8;
                //wclient.Headers.Add("Accept", "image/gif, image/x-xbitmap, image/jpeg,image/png, image/jpg,application/txt");
                //wclient.Headers.Add("User-Agent", "Microsoft Internet Explorer");

                //wclient.DownloadFile(webUrl, filePathName);
                //wclient.Dispose();
                var sourcePathName = ImageFolder + "Base.jpg";
                var targetPathName = path + id + ".jpg";
                System.IO.File.Copy(sourcePathName, targetPathName, true);
                #endregion

                var filePathName = ImageFolder + "Base.jpg";
                var obj = new { imageBase64 = ToBase64(targetPathName) };
                return CustomDataJson(obj);
            }
            catch (Exception ex)
            {
                LogHelper.LogMsg(Request.RawUrl + " ex: " + ex.Message);
                return CustomJson(ex.Message);
            }
        }

        private static string ToBase64(string path)
        {
            Bitmap bmp = new Bitmap(path);
            MemoryStream ms = new MemoryStream();
            bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
            byte[] arr = new byte[ms.Length]; ms.Position = 0;
            ms.Read(arr, 0, (int)ms.Length); ms.Close();
            return "data:image/jpeg;base64," + Convert.ToBase64String(arr);
        }

        //ocr分析
        public async Task<ActionResult> OcrAnalysis(int id)
        {
            try
            {
                var path = ImageFolder + id + "\\";
                var filePathName = path + id + ".jpg";
                HttpClient client = new HttpClient();
                byte[] imgBytes = System.IO.File.ReadAllBytes(filePathName);
                string strImgBase64 = Convert.ToBase64String(imgBytes);

                var length = strImgBase64.Length;
                var values = new Dictionary<string, string> {
                    {"img", strImgBase64 },
                    {"enhance", "false" }            
                };

                var testInfo = DB.Queryable<TestInfo>().InSingle(id);

                //调用OCR分析
                string url = "http://ocr.cbnxzs.com:8052/api/paddle";
                // Serialize our concrete class into a JSON String
                var stringPayload = JsonConvert.SerializeObject(values);
                var content = new StringContent(stringPayload, Encoding.UTF8, "application/json");
                var response = await client.PostAsync(url, content);

                string responseString = await response.Content.ReadAsStringAsync();
                LogHelper.LogMsg(Request.RawUrl + " TestId: " + id + ", responseString: " + responseString);

                var list = responseString.Replace("湿 度", "湿度").Replace("温 度", "温度").Split(' ').ToList();
                //由图片信息获取list中第几个是所需要的
                var dianya = list[1];
                var tanφ = list[3];
                var wendu = list[7];
                var shidu = list[11];

                #region 分析完了，随机生成检测结果信息，写入 检测结果信息表，
                var model = new ResultInfo
                {
                    TestID = id,
                    DeviceID = testInfo.DeviceID,
                    TestDate = DateTime.Now,
                    Temprature = wendu,
                    Humidity = shidu,
                    SecondaryVoltage = dianya,                 
                    Tanφ = tanφ
                };
                var entity = DB.Queryable<ResultInfo>().InSingle(id);
                if (entity == null)
                {
                    DB.Insertable(model).ExecuteCommand();
                }
                else
                {
                    DB.Updateable(model).ExecuteCommand();
                }

                #endregion
                var strMsg = "二次电压：" + dianya + "、 tanφ：" + tanφ + "、 温度：" + wendu + "、 湿度：" + shidu;
                return CustomJson(true, strMsg);
            }
            catch (Exception ex)
            {
                LogHelper.LogMsg(Request.RawUrl + " ex: " + ex.Message);
                return CustomJson(ex.Message);
            }
        }
    }
}