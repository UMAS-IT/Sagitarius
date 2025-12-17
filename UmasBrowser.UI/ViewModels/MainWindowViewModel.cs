using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UmasBrowser.UI.Enums;
using UmasBrowser.UI.Helpers;
using UmasBrowser.UI.Interfaces;

namespace UmasBrowser.UI.ViewModels
{
     public partial class MainWindowViewModel(IViewModelFactoryService viewModelFactoryService, DatabaseEnvironment databaseEnvironment) : ObservableObject
    {
        [ObservableProperty] string _title = "Appify";

        [ObservableProperty] private ObservableObject _currentViewModel;

        [RelayCommand]
        private void LoadData()
        {
            Title = Title + $" - {databaseEnvironment.ToConfigString()}";

            CurrentViewModel = viewModelFactoryService.CreateViewModel<CompanyAppListViewModel>();
        }
    }
}
