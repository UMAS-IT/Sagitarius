using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace UmasBrowser.UI.ViewModels.Dialogs
{
    public partial class CustomYesNoDialogViewModel : ObservableObject
    {
        #region Observable Properties

        [ObservableProperty]
        private string _title = "";

        [ObservableProperty]
        private string _message = "";

        #endregion

        #region Commands

        [RelayCommand]
        private void Yes()
        {
            // true = usuario eligió Yes
            RequestClose?.Invoke(true);
        }

        [RelayCommand]
        private void No()
        {
            // false = usuario eligió No
            RequestClose?.Invoke(false);
        }

        #endregion

        #region Event Handlers

        // Evento que se dispara al pulsar Yes o No, enviando el resultado
        public event Action<bool>? RequestClose;

        #endregion
    }
}
