using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIROffline.Models
{
    public class BreadcrumbModel : BindableBase
    {
        private ObservableCollection<BreadcrumbItemModel> _items;
        public ObservableCollection<BreadcrumbItemModel> Items
        {
            get => _items;
            set => SetProperty(ref _items, value);
        }

        public BreadcrumbModel()
        {
            Items = new ObservableCollection<BreadcrumbItemModel>();
        }
    }
}
