using BZKManage.ViewModels;
using System.Windows;

namespace BZKManage.Views
{
    public partial class AddEditTimeLogView : Window
    {
        public AddEditTimeLogView(AddEditTimeLogViewModel viewModel)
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