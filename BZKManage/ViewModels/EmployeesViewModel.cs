using BZKManage.Infrastructure;
using BZKManage.Models;
using BZKManage.Services;
using BZKManage.Views;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using System;

namespace BZKManage.ViewModels
{
    public class EmployeesViewModel : BaseViewModel
    {
        private readonly EmployeeRepository _employeeRepository;
        private readonly DepartmentRepository _departmentRepository;
        private readonly IDialogService _dialogService;

        private ObservableCollection<EmployeeDisplay> _employees;
        public ObservableCollection<EmployeeDisplay> Employees
        {
            get => _employees;
            set => SetProperty(ref _employees, value);
        }

        private EmployeeDisplay? _selectedEmployee;
        public EmployeeDisplay? SelectedEmployee
        {
            get => _selectedEmployee;
            set => SetProperty(ref _selectedEmployee, value);
        }

        private ObservableCollection<Department> _filterDepartments;
        public ObservableCollection<Department> FilterDepartments
        {
            get => _filterDepartments;
            set => SetProperty(ref _filterDepartments, value);
        }

        private Department? _selectedDepartmentFilter;
        public Department? SelectedDepartmentFilter
        {
            get => _selectedDepartmentFilter;
            set => SetProperty(ref _selectedDepartmentFilter, value);
        }

        private string _nameSearchFilter = string.Empty;
        public string NameSearchFilter
        {
            get => _nameSearchFilter;
            set => SetProperty(ref _nameSearchFilter, value);
        }

        public bool CanEdit => UserContext.CanEditEmployees;

        public ICommand LoadDataCommand { get; }
        public ICommand OpenAddWindowCommand { get; }
        public ICommand OpenEditWindowCommand { get; }
        public ICommand FilterCommand { get; }
        public ICommand ResetFilterCommand { get; }

        public EmployeesViewModel()
        {
            _employees = new ObservableCollection<EmployeeDisplay>();
            _filterDepartments = new ObservableCollection<Department>();

            if (IsInDesignMode)
                return;

            _employeeRepository = new EmployeeRepository();
            _departmentRepository = new DepartmentRepository();
            _dialogService = new DialogService();

            LoadDataCommand = new RelayCommand(async _ => await LoadInitialData());

            OpenAddWindowCommand = new RelayCommand(OpenAddWindow, _ => UserContext.CanEditEmployees);
            OpenEditWindowCommand = new RelayCommand(OpenEditWindow, p => CanExecuteEdit(p) && UserContext.CanEditEmployees);

            FilterCommand = new RelayCommand(async _ => await LoadEmployees());
            ResetFilterCommand = new RelayCommand(ResetFilters);

            LoadDataCommand.Execute(null);
        }

        private async Task LoadInitialData()
        {
            await LoadDepartmentsFilter();
            await LoadEmployees();
        }

        private async Task LoadDepartmentsFilter()
        {
            try
            {
                var departmentsList = await Task.Run(() => _departmentRepository.GetAllDepartments());
                FilterDepartments.Clear();
                FilterDepartments.Add(new Department { Id = 0, Name = "[Все отделы]" });
                foreach (var dept in departmentsList)
                {
                    FilterDepartments.Add(dept);
                }
            }
            catch (System.Exception ex)
            {
                _dialogService.ShowError($"Ошибка загрузки отделов: {ex.Message}", "Ошибка");
            }
        }

        private async Task LoadEmployees()
        {
            try
            {
                int? departmentId = (SelectedDepartmentFilter != null && SelectedDepartmentFilter.Id > 0)
                                    ? SelectedDepartmentFilter.Id
                                    : (int?)null;

                var employeeList = await Task.Run(() => _employeeRepository.GetFilteredEmployeesDisplay(departmentId, NameSearchFilter));
                Employees.Clear();
                foreach (var emp in employeeList)
                {
                    Employees.Add(emp);
                }
            }
            catch (System.Exception ex)
            {
                _dialogService.ShowError($"Ошибка загрузки сотрудников: {ex.Message}", "Ошибка");
            }
        }

        private void ResetFilters(object? parameter)
        {
            NameSearchFilter = string.Empty;
            SelectedDepartmentFilter = null;
            FilterCommand.Execute(null);
        }

        private bool CanExecuteEdit(object? parameter)
        {
            return SelectedEmployee != null;
        }

        private void OpenAddWindow(object? parameter)
        {
            var viewModel = new AddEditEmployeeViewModel(null);
            var window = new AddEditEmployeeView(viewModel);

            window.ShowDialog();

            FilterCommand.Execute(null);
        }

        private void OpenEditWindow(object? parameter)
        {
            if (SelectedEmployee == null) return;

            try
            {
                var employeeToEdit = _employeeRepository.GetEmployeeById(SelectedEmployee.Id);
                if (employeeToEdit == null)
                {
                    _dialogService.ShowError("Не удалось найти выбранного сотрудника. Возможно, он был удален.", "Ошибка");
                    return;
                }

                var viewModel = new AddEditEmployeeViewModel(employeeToEdit);
                var window = new AddEditEmployeeView(viewModel);

                window.ShowDialog();

                FilterCommand.Execute(null);
            }
            catch (System.Exception ex)
            {
                _dialogService.ShowError($"Ошибка при открытии окна редактирования: {ex.Message}", "Ошибка");
            }
        }
    }
}