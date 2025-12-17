using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations.Schema;
using CommunityToolkit.Mvvm.ComponentModel;
using UmasBrowser.UI.Enums;

namespace UmasBrowser.UI.Entities
{
    public partial class CompanyApp : ObservableObject
    {
        [ObservableProperty] Guid _id;

        [ObservableProperty] string _name = string.Empty;

        [ObservableProperty] string _path = string.Empty;

        [ObservableProperty] string _iconName = string.Empty;

        private SupportedImageExtensions _iconExtension;
        [NotMapped]
        public SupportedImageExtensions IconExtension
        {
            get => _iconExtension;
            set => SetProperty(ref _iconExtension, value);
        }

        private string _iconPath;
        [NotMapped]
        public string IconPath
        {
            get => _iconPath;
            set => SetProperty(ref _iconPath, value);
        }
    }
}
