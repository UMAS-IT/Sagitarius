namespace UmasBrowser.UI.Interfaces
{
    public interface IViewModelFactoryService
    {
        T CreateViewModel<T>() where T : class;

    }
}
