using BZKManage.Infrastructure;
using BZKManage.Models;
using BZKManage.Services;
using System;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BZKManage.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly AuthenticationService _authService;
        private readonly IDialogService _dialogService;

        private string _login;
        public string Login
        {
            get => _login;
            set => SetProperty(ref _login, value);
        }

        public string Password { get; set; }

        private bool _isLoggingIn;
        public bool IsLoggingIn
        {
            get => _isLoggingIn;
            set => SetProperty(ref _isLoggingIn, value);
        }

        public ICommand LoginCommand { get; }
        public ICommand CancelCommand { get; }

        public Action<SystemUser>? LoginSuccessAction { get; set; }
        public Action? CloseWindowAction { get; set; }

        public LoginViewModel()
        {
            _login = string.Empty;
            Password = string.Empty;

            if (IsInDesignMode)
                return;

            _authService = new AuthenticationService();
            _dialogService = new DialogService();

            LoginCommand = new RelayCommand(async _ => await ExecuteLogin(), _ => !IsLoggingIn);
            CancelCommand = new RelayCommand(ExecuteCancel, _ => !IsLoggingIn);
        }

        private async Task ExecuteLogin()
        {
            IsLoggingIn = true;

            if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
            {
                _dialogService.ShowError("Логин и пароль не могут быть пустыми.", "Ошибка входа");
                IsLoggingIn = false;
                return;
            }

            try
            {
                SystemUser? user = await Task.Run(() => _authService.Login(Login, Password));

                if (user != null)
                {
                    UserContext.CurrentUser = user;

                    LoginSuccessAction?.Invoke(user);
                    CloseWindowAction?.Invoke();
                }
                else
                {
                    _dialogService.ShowError("Неверный логин или пароль.", "Ошибка входа");
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка входа: {ex.Message}", "Ошибка входа");
            }
            finally
            {
                IsLoggingIn = false;
            }
        }

        private void ExecuteCancel(object? parameter)
        {
            System.Windows.Application.Current.Shutdown();
        }
    }
}