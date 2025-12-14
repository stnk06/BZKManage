using BZKManage.ViewModels;
using System.Windows;

namespace BZKManage
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public void SetViewModel(MainViewModel viewModel)
        {
            DataContext = viewModel;
            viewModel.OnLogoutRequested += () =>
            {
                var loginView = new Views.LoginView();
                loginView.Show();
                this.Close();
            };
        }
    }
}