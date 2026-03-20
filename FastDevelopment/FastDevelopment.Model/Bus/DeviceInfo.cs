using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;

namespace FastDevelopment.Model.Bus
{
    [Serializable]
    [SugarTable("deviceinfo")]
    public class DeviceInfo
    {
        /// <summary>
        /// auto_increment
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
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
        /// ProduceDate
        /// </summary>
        public DateTime ProduceDate { get; set; }


    }
}