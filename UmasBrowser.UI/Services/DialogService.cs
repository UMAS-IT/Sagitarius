using MahApps.Metro.Controls.Dialogs;
using UmasBrowser.UI.Interfaces;
using UmasBrowser.UI.ViewModels.Dialogs;
using UmasBrowser.UI.Views.Dialogs;

namespace UmasBrowser.UI.Services
{


    public class DialogService : IDialogService
    {
        private IDialogCoordinator _dialogCoordinator;
        private object _dataContext;

        // Referencia para el CustomLoadingDialog
        private CustomLoadingDialog _loadingDialog;
        private CustomOkDialog _okDialog;
        private CustomYesNoDialog _yesNoDialog;
        private CustomLoginDialog _loginDialog;

        public DialogService(IDialogCoordinator dialogCoordinator)
        {
            this._dialogCoordinator = dialogCoordinator;
        }

        public void SetDataContext(object dataContext)
        {
            this._dataContext = dataContext;
        }

        public async Task StartMessage(string title, string message = "")
        {
            // 1. Crear el ViewModel
            var loadingVm = new CustomLoadingDialogViewModel
            {
                Title = title,
                Message = message
            };

            // 2. Instanciar el diálogo
            _loadingDialog = new CustomLoadingDialog(loadingVm);

            // 3. Mostrarlo
            await _dialogCoordinator.ShowMetroDialogAsync(_dataContext, _loadingDialog);


            // Aquí el delay (ajusta a la duración que desees)
            await Task.Delay(300);
        }

        public async Task EndMessage(string title, string message = "")
        {
            if (_loadingDialog != null)
            {
                // (Opcional) Si quisieras actualizar el VM antes de cerrar
                var vm = (CustomLoadingDialogViewModel)_loadingDialog.DataContext;
                vm.Title = title;
                vm.Message = message;

                // Aquí el delay (ajusta a la duración que desees)
                await Task.Delay(300);

                // Cierra de inmediato, sin Task.Delay()
                await _dialogCoordinator.HideMetroDialogAsync(_dataContext, _loadingDialog);
                _loadingDialog = null;
            }
        }

        public async Task ExceptionMessage(Exception ex, bool messageWinOpen = true)
        {
            // Si hay un LoadingDialog abierto y se indicó, se cierra antes
            if (_loadingDialog != null && messageWinOpen)
            {
                await _dialogCoordinator.HideMetroDialogAsync(_dataContext, _loadingDialog);
                _loadingDialog = null;
            }

            // Crear VM de error
            var errorVm = new CustomOkDialogViewModel
            {
                Title = "Error",
                Message = ex.Message
            };

            // Configurar callback para cerrar el diálogo cuando den OK
            errorVm.RequestClose += async () =>
            {
                if (_okDialog != null)
                {
                    await _dialogCoordinator.HideMetroDialogAsync(_dataContext, _okDialog);
                    _okDialog = null;
                }
            };

            // Instanciar y mostrar el CustomErrorDialog
            _okDialog = new CustomOkDialog(errorVm);
            await _dialogCoordinator.ShowMetroDialogAsync(_dataContext, _okDialog);
        }

        public async Task<bool> YesNoMessage(string title, string message)
        {
            // Por si deseas cerrar el loading dialog antes (opcional)
            if (_loadingDialog != null)
            {
                await _dialogCoordinator.HideMetroDialogAsync(_dataContext, _loadingDialog);
                _loadingDialog = null;
            }

            // 1. Creamos un TCS para esperar la respuesta del usuario
            var tcs = new TaskCompletionSource<bool>();

            // 2. Crear el VM
            var yesNoVm = new CustomYesNoDialogViewModel
            {
                Title = title,
                Message = message
            };

            // 3. Escuchamos RequestClose, que trae un bool
            yesNoVm.RequestClose += async (answer) =>
            {
                try
                {
                    // Cerrar el CustomYesNoDialog
                    if (_yesNoDialog != null)
                    {
                        await _dialogCoordinator.HideMetroDialogAsync(_dataContext, _yesNoDialog);
                        _yesNoDialog = null;
                    }
                }
                finally
                {
                    // Devolvemos la respuesta al TCS
                    tcs.TrySetResult(answer);
                }
            };

            // 4. Mostramos el diálogo
            _yesNoDialog = new CustomYesNoDialog(yesNoVm);
            await _dialogCoordinator.ShowMetroDialogAsync(_dataContext, _yesNoDialog);

            // 5. Esperamos la elección del usuario
            return await tcs.Task;
        }

        public async Task OkMessage(string title, string message)
        {
            // Cerrar el loading dialog, si deseas (opcional, según tu lógica)
            if (_loadingDialog != null)
            {
                await _dialogCoordinator.HideMetroDialogAsync(_dataContext, _loadingDialog);
                _loadingDialog = null;
            }

            // Crear VM
            var okVm = new CustomOkDialogViewModel
            {
                Title = title,
                Message = message
            };

            // Cuando el VM pida "Cerrar" (se pulsó OK), ocultamos el diálogo
            okVm.RequestClose += async () =>
            {
                if (_okDialog != null)
                {
                    await _dialogCoordinator.HideMetroDialogAsync(_dataContext, _okDialog);
                    _okDialog = null;
                }
            };

            // Instanciar el CustomOkDialog
            _okDialog = new CustomOkDialog(okVm);
            await _dialogCoordinator.ShowMetroDialogAsync(_dataContext, _okDialog);
        }

        public async Task<CustomLoginResult> ShowLoginAsync(string title, string message)
        {
            // Cerrar el loading dialog si está abierto
            if (_loadingDialog != null)
            {
                await _dialogCoordinator.HideMetroDialogAsync(_dataContext, _loadingDialog);
                _loadingDialog = null;
            }

            // Crear TaskCompletionSource para esperar el resultado
            var tcs = new TaskCompletionSource<CustomLoginResult>();

            // Crear ViewModel para el diálogo
            var loginVm = new CustomLoginDialogViewModel
            {
                Title = title,
                Message = message,
            };

            // Manejar evento de cierre
            loginVm.RequestClose += async (result) =>
            {
                try
                {
                    // Cerrar el diálogo
                    if (_loginDialog != null)
                    {
                        await _dialogCoordinator.HideMetroDialogAsync(_dataContext, _loginDialog);
                        _loginDialog = null;
                    }
                }
                finally
                {
                    // Devolver el resultado
                    tcs.TrySetResult(result);
                }
            };

            // Crear y mostrar el diálogo
            _loginDialog = new CustomLoginDialog(loginVm);
            await _dialogCoordinator.ShowMetroDialogAsync(_dataContext, _loginDialog);

            // Esperar a que el usuario interactúe y devolver el resultado
            return await tcs.Task;
        }
    }
}
