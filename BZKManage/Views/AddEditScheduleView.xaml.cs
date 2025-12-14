using BZKManage.ViewModels;
using System.Windows;

namespace BZKManage.Views
{
    public partial class AddEditScheduleView : Window
    {
        public AddEditScheduleView(AddEditScheduleViewModel viewModel)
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