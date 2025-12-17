using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace UmasBrowser.UI.ViewModels.Dialogs
{
    public partial class CustomLoginDialogViewModel : ObservableObject
    {
        #region Observable Properties

        [ObservableProperty]
        private string _title = "";

        [ObservableProperty]
        private string _message = "";

        [ObservableProperty]
        private string? _username;

        [ObservableProperty]
        private string? _password;

        [ObservableProperty]
        private bool _isUsernameVisible = true;

        #endregion

        #region Commands

        [RelayCommand]
        private void Ok()
        {
            var result = new CustomLoginResult
            {
                Username = Username,
                Password = Password,
                Result = true
            };
            RequestClose?.Invoke(result);
        }

        [RelayCommand]
        private void Cancel()
        {
            var result = new CustomLoginResult
            {
                Username = "",
                Password = "",
                Result = false
            };
            RequestClose?.Invoke(result);
        }

        #endregion

        #region Event Handlers

        // Evento que se dispara con los datos de resultado
        public event Action<CustomLoginResult>? RequestClose;

        #endregion
    }

    public class CustomLoginResult
    {
        public string? Username { get; set; }
        public string? Password { get; set; }
        public bool Result { get; set; }
    }
}
