using CommunityToolkit.Mvvm.ComponentModel;

namespace UmasBrowser.UI.ViewModels.Dialogs
{
    public partial class CustomLoadingDialogViewModel : ObservableObject
    {
        #region Observable Properties

        [ObservableProperty]
        private string _title = "";

        [ObservableProperty]
        private string _message = "Loading...";

        #endregion
    }
}
