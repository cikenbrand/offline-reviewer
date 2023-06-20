using Prism.Mvvm;
using SIROffline.Interfaces;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace SIROffline.Models
{
    public class FolderModel : BindableBase, IFileSystemElement
    {
        public string Path { get; set; }
        public string Name => System.IO.Path.GetFileName(this.Path);
        public List<FolderModel> SubFolders { get; set; }
        public List<FileModel> Files { get; set; }
        public FileType Type { get; set; }
        public bool IsSelectable => false;

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }
        public FolderModel()
        {
            SubFolders = new List<FolderModel>();
            Files = new List<FileModel>();
        }
    }
}
