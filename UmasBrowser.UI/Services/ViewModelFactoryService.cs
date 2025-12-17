using Autofac;
using UmasBrowser.UI.Interfaces;

namespace UmasBrowser.UI.Services
{
    public class ViewModelFactoryService : IViewModelFactoryService
    {
        private readonly ILifetimeScope _container; 

        public ViewModelFactoryService(ILifetimeScope container)
        {
            _container = container;
        }

        public T CreateViewModel<T>() where T : class
        {
           return _container.Resolve<T>();
        }
    }
}
