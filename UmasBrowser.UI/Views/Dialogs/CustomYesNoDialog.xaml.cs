using MahApps.Metro.Controls.Dialogs;
using UmasBrowser.UI.ViewModels.Dialogs;

namespace UmasBrowser.UI.Views.Dialogs
{
    /// <summary>
    /// Interaction logic for CustomYesNoDialog.xaml
    /// </summary>
    public partial class CustomYesNoDialog : CustomDialog
    {
        public CustomYesNoDialog(CustomYesNoDialogViewModel viewModel)
        {
            InitializeComponent();
            this.DataContext = viewModel;
        }
    }
}
