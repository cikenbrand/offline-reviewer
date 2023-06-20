using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIROffline.Interfaces
{
    public enum FileType
    {
        Folder,
        Video,
        Csv
    }

    public enum CsvType
    {
        DataLog,
        EventLog
    }

    public interface IFileSystemElement
    {
        string Name { get; }
        string Path { get; }
        FileType Type { get; set; }
        bool IsSelected { get; set; }
        bool IsSelectable { get; }
    }

}
