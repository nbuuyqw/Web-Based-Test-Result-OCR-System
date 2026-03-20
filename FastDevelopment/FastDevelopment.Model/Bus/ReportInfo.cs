using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastDevelopment.Model.Bus
{
    [Serializable]
    [SugarTable("reportinfo")]
    public class ReportInfo
    {
        /// <summary>
        /// auto_increment
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public int ReportID { get; set; }

        /// <summary>
        /// DeviceID
        /// </summary>
        public int DeviceID { get; set; }

        /// <summary>
        /// DeviceName
        /// </summary>
        public string DeviceName { get; set; }

        /// <summary>
        /// Manufactor
        /// </summary>
        public string Manufactor { get; set; }

        /// <summary>
        /// ProductionPlace
        /// </summary>
        public string ProductionPlace { get; set; }

        /// <summary>
        /// TestDate
        /// </summary>
        public DateTime TestDate { get; set; }

        /// <summary>
        /// TestID
        /// </summary>
        public int TestID { get; set; }

        /// <summary>
        /// ProjectType
        /// </summary>
        public string ProjectType { get; set; }

        /// <summary>
        /// GearPosition
        /// </summary>
        public string GearPosition { get; set; }

        /// <summary>
        /// Percentage
        /// </summary>
        public string Percentage { get; set; }

        /// <summary>
        /// DataMax
        /// </summary>
        public string DataMax { get; set; }

        /// <summary>
        /// DataMin
        /// </summary>
        public string DataMin { get; set; }

        /// <summary>
        /// Temprature
        /// </summary>
        public string Temprature { get; set; }

        /// <summary>
        /// TestResult
        /// </summary>
        public string TestResult { get; set; }

        /// <summary>
        /// SecondaryVoltage
        /// </summary>
        public string SecondaryVoltage { get; set; }

        /// <summary>
        /// Humidity
        /// </summary>
        public string Humidity { get; set; }

        /// <summary>
        /// Tanφ
        /// </summary>
        public string Tanφ { get; set; }


    }
}