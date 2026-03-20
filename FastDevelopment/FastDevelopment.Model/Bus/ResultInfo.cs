using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastDevelopment.Model.Bus
{
    [Serializable]
    [SugarTable("resultinfo")]
    public class ResultInfo
    {
        /// <summary>
        /// auto_increment
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public int TestID { get; set; }

        /// <summary>
        /// DeviceID
        /// </summary>
        public int DeviceID { get; set; }

        /// <summary>
        /// TestDate
        /// </summary>
        public DateTime TestDate { get; set; }

        /// <summary>
        /// Temprature
        /// </summary>
        public string Temprature { get; set; }

        /// <summary>
        /// Humidity
        /// </summary>
        public string Humidity { get; set; }

        /// <summary>
        /// SecondaryVoltage
        /// </summary>
        public string SecondaryVoltage { get; set; }

        /// <summary>
        /// TestResult
        /// </summary>
        public string TestResult { get; set; }

        /// <summary>
        /// Tanφ
        /// </summary>
        public string Tanφ { get; set; }


    }
}