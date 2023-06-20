using Prism.Mvvm;
using SIROffline.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIROffline.Models
{
    public class BreadcrumbItemModel : BindableBase
    {
        private IFileSystemElement _element;
        public IFileSystemElement Element
        {
            get => _element;
            set => SetProperty(ref _element, value);
        }

        private string _displayNameOverride;
        public string DisplayNameOverride
        {
            get => _displayNameOverride;
            set => SetProperty(ref _displayNameOverride, value);
        }

        public string DisplayName => DisplayNameOverride ?? Element?.Name;

        public BreadcrumbModel Parent { get; set; }
    }
}
