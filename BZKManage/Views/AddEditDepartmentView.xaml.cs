using BZKManage.ViewModels;
using System.Windows;

namespace BZKManage.Views
{
    public partial class AddEditDepartmentView : Window
    {
        public AddEditDepartmentView(AddEditDepartmentViewModel viewModel)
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