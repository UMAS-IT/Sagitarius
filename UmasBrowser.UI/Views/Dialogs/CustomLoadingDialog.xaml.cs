using MahApps.Metro.Controls.Dialogs;
using UmasBrowser.UI.ViewModels.Dialogs;

namespace UmasBrowser.UI.Views.Dialogs
{
    /// <summary>
    /// Interaction logic for CustomLoadingDialog.xaml
    /// </summary>
    public partial class CustomLoadingDialog : CustomDialog
    {
        public CustomLoadingDialog(CustomLoadingDialogViewModel viewModel)
        {
            InitializeComponent();
            this.DataContext = viewModel;
        }
    }
}
