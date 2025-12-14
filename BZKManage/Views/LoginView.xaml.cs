using BZKManage.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace BZKManage.Views
{
    public partial class LoginView : Window
    {
        public LoginView()
        {
            InitializeComponent();

            if (DataContext is LoginViewModel viewModel)
            {
                viewModel.CloseWindowAction = () =>
                {
                    this.Close();
                };
            }
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel viewModel)
            {
                viewModel.Password = (sender as PasswordBox)!.Password;
            }
        }
    }
}