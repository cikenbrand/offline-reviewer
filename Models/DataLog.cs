using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIROffline.Models
{
    public class DataLog
    {
        public DateTime DateTime { get; set; }
        public TimeSpan Duration { get; set; }
        public string File_Name { get; set; }
        public TimeSpan File_Duration { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan Time { get; set; }
        public string Easting { get; set; }
        public string Northing { get; set; }
        public string Depth { get; set; }
    }
}
