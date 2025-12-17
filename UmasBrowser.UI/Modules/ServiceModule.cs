using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using MahApps.Metro.Controls.Dialogs;
using UmasBrowser.UI.Interfaces;
using UmasBrowser.UI.Services;

namespace UmasBrowser.UI.Modules
{
    public class ServiceModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterInstance(DialogCoordinator.Instance).As<IDialogCoordinator>();
            builder.RegisterType<DialogService>().As<IDialogService>().InstancePerDependency();
            builder.RegisterInstance(WeakReferenceMessenger.Default).As<IMessenger>().SingleInstance();
            builder.RegisterType<ViewModelFactoryService>().As<IViewModelFactoryService>().SingleInstance();
            builder.RegisterType<CompanyAppService>().As<ICompanyAppService>().InstancePerLifetimeScope();
        }
    }
}
