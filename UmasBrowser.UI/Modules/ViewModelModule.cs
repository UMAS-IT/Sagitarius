using System;
using System.Collections.Generic;
using System.Text;
using Autofac;
using UmasBrowser.UI.ViewModels;

namespace UmasBrowser.UI.Modules
{
    public class ViewModelModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<MainWindowViewModel>();
            builder.RegisterType<CompanyAppListViewModel>();
        }
    }
}
