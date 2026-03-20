using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace FastDevelopment.Utils
{
    public static class StringHelper
    {
        public static bool IsNullOrEmpty(this string value)
        {
            return string.IsNullOrEmpty(value);
        }

        public static int ToInt(this string str, int defaultValue = 0)
        {
            int result;
            if (!int.TryParse(str, out result))
            {
                return defaultValue;
            }
            return result;
        }

        public static bool ToBool(this string str)
        {
            bool result;
            if (!bool.TryParse(str, out result))
            {
                return false;
            }
            return result;
        }

        public static decimal ToDecimal(this string str, int defaultValue = 0)
        {
            decimal result;
            if (!Decimal.TryParse(str, out result))
            {
                return defaultValue;
            }
            return result;
        }

        public static string ToMd5(this string value)
        {
            string result;
            using (MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider())
            {
                result = BitConverter.ToString(mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes(value))).Replace("-", "").ToLower();
            }
            return result;
        }

        public static string ToJson(this object obj)
        {
            return JsonConvert.SerializeObject(obj);
        }

        public static T ToObject<T>(this string value)
        {
            return JsonConvert.DeserializeObject<T>(value);
        }
    }
}
