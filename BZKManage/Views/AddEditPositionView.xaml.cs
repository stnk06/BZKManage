using BZKManage.ViewModels;
using System.Windows;

namespace BZKManage.Views
{
    public partial class AddEditPositionView : Window
    {
        public AddEditPositionView(AddEditPositionViewModel viewModel)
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