using CsvHelper.Configuration.Attributes;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIROffline.Models
{
    public class EventLog : BindableBase
    {
        public int No { get; set; }
        public TimeSpan Duration { get; set; }
        public string File_Name { get; set; }
        public TimeSpan File_Duration { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan Time { get; set; }
        public string Easting { get; set; }
        public string Northing { get; set; }
        public string Depth { get; set; }
        public string Length { get; set; }
        public string Height { get; set; }
        public string Width { get; set; }
        public string Event1 { get; set; }
        public string Event2 { get; set; }
        public string Event3 { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string Comment { get; set; }
        public string Anomaly { get; set; }

        private bool isCurrentDuration;
        [Ignore]
        public bool IsCurrentDuration
        {
            get => isCurrentDuration;
            set => SetProperty(ref isCurrentDuration, value);
        }
    }

}
