using UmasBrowser.UI.ViewModels.Dialogs;

namespace UmasBrowser.UI.Interfaces
{
    public interface IDialogService
    {
        public void SetDataContext(object dataContext);
        Task<bool> YesNoMessage(string title, string message);
        Task EndMessage(string title, string message = "");
        Task ExceptionMessage(Exception ex, bool messageWinOpen = true);
        Task OkMessage(string title, string message);
        Task StartMessage(string title, string message = "");
        Task<CustomLoginResult> ShowLoginAsync(string title, string message);
    }
}
