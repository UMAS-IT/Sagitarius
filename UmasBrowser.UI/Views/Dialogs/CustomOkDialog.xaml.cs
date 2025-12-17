using MahApps.Metro.Controls.Dialogs;
using UmasBrowser.UI.ViewModels.Dialogs;

namespace UmasBrowser.UI.Views.Dialogs
{
    /// <summary>
    /// Interaction logic for UserControl1.xaml
    /// </summary>
    public partial class CustomOkDialog : CustomDialog
    {
        public CustomOkDialog(CustomOkDialogViewModel viewModel)
        {
            InitializeComponent();
            this.DataContext = viewModel;
        }
    }
}
