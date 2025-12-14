using BZKManage.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace BZKManage.Views
{
    public partial class AddEditSystemUserView : Window
    {
        public AddEditSystemUserView(AddEditSystemUserViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;

            viewModel.CloseWindowAction = () =>
            {
                this.Close();
            };
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is AddEditSystemUserViewModel viewModel)
            {
                viewModel.Password = (sender as PasswordBox)!.Password;
            }
        }
    }
}