using System.Windows;
using MahApps.Metro.Controls.Dialogs;
using UmasBrowser.UI.ViewModels.Dialogs;

namespace UmasBrowser.UI.Views.Dialogs
{
    /// <summary>
    /// Interaction logic for CustomLoginDialog.xaml
    /// </summary>
    public partial class CustomLoginDialog : CustomDialog
    {
        private CustomLoginDialogViewModel _viewModel;
        public CustomLoginDialog(CustomLoginDialogViewModel viewModel)
        {
            InitializeComponent();
            this.DataContext = viewModel;
            _viewModel = viewModel;
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            // Actualiza la propiedad Password en el ViewModel antes de ejecutar el comando OK
            // Esto es necesario porque no podemos hacer un binding directo con PasswordBox
            _viewModel.Password = txtPassword.Password;
        }
    }
}
