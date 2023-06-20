using Prism.Mvvm;
using SIROffline.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIROffline.Models
{
    public class FileModel : BindableBase, IFileSystemElement
    {
        public string Path { get; set; }
        public string Name => System.IO.Path.GetFileName(this.Path);
        public string Extension => System.IO.Path.GetExtension(this.Path);
        public FileType Type { get;  set; }

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }

        public bool IsSelectable => true;
    }
}
