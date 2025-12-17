using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace UmasBrowser.UI.ViewModels.Dialogs
{
    public partial class CustomOkDialogViewModel : ObservableObject
    {
        #region Observable Properties

        [ObservableProperty]
        private string _title = "";

        [ObservableProperty]
        private string _message = "";

        #endregion

        #region Commands

        [RelayCommand]
        private void Ok()
        {
            RequestClose?.Invoke();
        }

        #endregion

        #region Event Handlers

        // Evento o callback para que el ViewModel avise que hay que cerrar
        public event Action? RequestClose;

        #endregion
    }
}
