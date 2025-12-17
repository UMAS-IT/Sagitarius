using Autofac;
using Autofac.Extras.CommonServiceLocator;
using CommonServiceLocator;
using Microsoft.Extensions.Configuration;
using System.IO;
using System.Windows;
using UmasBrowser.UI.Modules;
using UmasBrowser.UI.Views;

namespace UmasBrowser.UI
{
    public partial class App : Application
    {
        private IContainer _container;
        private IConfiguration _configuration;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            ConfigureDependencyInjection();

            StartApplication();
        }

        private void ConfigureDependencyInjection()
        {
            _configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var builder = new ContainerBuilder();

            builder.RegisterModule(new InfrastructureModule(_configuration));
            builder.RegisterModule<ViewModelModule>();
            builder.RegisterModule<ServiceModule>();

            _container = builder.Build();

            var csl = new AutofacServiceLocator(_container);
            ServiceLocator.SetLocatorProvider(() => csl);
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            _container?.Dispose();
            base.OnExit(e);
        }

        private void StartApplication()
        {
            // Start the application with MainWindowViewModel
            var mainWindow = new MainWindow
            {
                DataContext = _container.Resolve<ViewModels.MainWindowViewModel>()
            };
            mainWindow.Show();
        }
    }
}
