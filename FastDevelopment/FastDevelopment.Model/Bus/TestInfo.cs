using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastDevelopment.Model.Bus
{
    [Serializable]
    [SugarTable("testinfo")]
    public class TestInfo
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
        /// TestState 检测状态，【测试准备、测试中、测试完成】
        /// </summary>
        public string TestState { get; set; }

        /// <summary>
        /// DeviceName
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string DeviceName { get; set; }

        /// <summary>
        /// Manufactor
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string Manufactor { get; set; }

        /// <summary>
        /// ProductionPlace
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string ProductionPlace { get; set; }

        /// <summary>
        /// ProduceDate
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public DateTime ProduceDate { get; set; }

        /// <summary>
        /// TestDate
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public DateTime TestDate { get; set; }

        /// <summary>
        /// Temprature
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string Temprature { get; set; }

        /// <summary>
        /// Humidity
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string Humidity { get; set; }

        /// <summary>
        /// SecondaryVoltage
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string SecondaryVoltage { get; set; }

        /// <summary>
        /// TestResult
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string TestResult { get; set; }

        /// <summary>
        /// Tanφ
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string Tanφ { get; set; }
    }
}