using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RpiHealthApp.Logic.Models
{
    public class Records
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string DateTime { get; set; }

        public string SerializedValues { get; set; }

        public int AverageHeartRate { get; set; }

        public int AverageSpO2 { get; set; }

    }
}
