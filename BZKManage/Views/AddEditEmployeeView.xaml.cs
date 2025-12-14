using BZKManage.ViewModels;
using System.Windows;

namespace BZKManage.Views
{
    public partial class AddEditEmployeeView : Window
    {
        public AddEditEmployeeView(AddEditEmployeeViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;

            viewModel.CloseWindowAction = () =>
            {
                this.Close();
            };
        }
    }
}