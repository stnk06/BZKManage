using BZKManage.ViewModels;
using BZKManage.Views;
using System.Windows;

namespace BZKManage
{
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            var loginView = new LoginView();

            if (loginView.DataContext is LoginViewModel loginViewModel)
            {
                loginViewModel.LoginSuccessAction += (user) =>
                {
                    var mainViewModel = new MainViewModel(user);
                    var mainWindow = new MainWindow();
                    mainWindow.SetViewModel(mainViewModel);
                    mainWindow.Show();
                };
            }
            else
            {
                MessageBox.Show("Критическая ошибка: не удалось инициализировать LoginViewModel.", "Ошибка запуска", MessageBoxButton.OK, MessageBoxImage.Error);
                Application.Current.Shutdown();
                return;
            }

            loginView.ShowDialog();
        }
    }
}