using BZKManage.Infrastructure;
using BZKManage.Models;
using BZKManage.Services;
using BZKManage.Views;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Input;
using System;

namespace BZKManage.ViewModels
{
    public class DepartmentsViewModel : BaseViewModel
    {
        private readonly DepartmentRepository _repository;
        private readonly IDialogService _dialogService;
        private ObservableCollection<Department> _departments;
        public ObservableCollection<Department> Departments
        {
            get => _departments;
            set => SetProperty(ref _departments, value);
        }

        private Department? _selectedDepartment;
        public Department? SelectedDepartment
        {
            get => _selectedDepartment;
            set => SetProperty(ref _selectedDepartment, value);
        }

        /*
        private string _errorMessage;
        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }
        */

        public ICommand LoadDepartmentsCommand { get; }
        public ICommand OpenAddWindowCommand { get; }
        public ICommand OpenEditWindowCommand { get; }
        public ICommand DeleteDepartmentCommand { get; }

        public DepartmentsViewModel()
        {
            _departments = new ObservableCollection<Department>();

            if (IsInDesignMode)
                return;

            _repository = new DepartmentRepository();
            _dialogService = new DialogService();
            _departments = new ObservableCollection<Department>();

            LoadDepartmentsCommand = new RelayCommand(async _ => await LoadDepartments());
            OpenAddWindowCommand = new RelayCommand(OpenAddWindow);
            OpenEditWindowCommand = new RelayCommand(OpenEditWindow, CanExecuteEditOrDelete);
            DeleteDepartmentCommand = new RelayCommand(DeleteDepartment, CanExecuteEditOrDelete);

            LoadDepartmentsCommand.Execute(null);
        }

        private async Task LoadDepartments()
        {
            // ErrorMessage = string.Empty;
            try
            {
                var departmentsList = await Task.Run(() => _repository.GetAllDepartments());
                Departments.Clear();
                foreach (var dept in departmentsList)
                {
                    Departments.Add(dept);
                }
            }
            catch (System.Exception ex)
            {
                _dialogService.ShowError($"Ошибка загрузки отделов: {ex.Message}", "Ошибка");
            }
        }

        private bool CanExecuteEditOrDelete(object? parameter)
        {
            return SelectedDepartment != null;
        }

        private void OpenAddWindow(object? parameter)
        {
            var viewModel = new AddEditDepartmentViewModel(null);
            var window = new AddEditDepartmentView(viewModel);

            window.ShowDialog();

            LoadDepartmentsCommand.Execute(null);
        }

        private void OpenEditWindow(object? parameter)
        {
            if (SelectedDepartment == null) return;

            var viewModel = new AddEditDepartmentViewModel(SelectedDepartment);
            var window = new AddEditDepartmentView(viewModel);

            window.ShowDialog();

            LoadDepartmentsCommand.Execute(null);
        }

        private void DeleteDepartment(object? parameter)
        {
            if (SelectedDepartment == null) return;

            bool result = _dialogService.ShowConfirmation($"Вы уверены, что хотите удалить '{SelectedDepartment.Name}'?",
                                                          "Подтверждение удаления");

            if (result)
            {
                try
                {
                    _repository.DeleteDepartment(SelectedDepartment.Id);
                    LoadDepartmentsCommand.Execute(null);
                }
                catch (System.Exception ex)
                {
                    _dialogService.ShowError($"Ошибка удаления: {ex.Message}", "Ошибка");
                }
            }
        }
    }
}