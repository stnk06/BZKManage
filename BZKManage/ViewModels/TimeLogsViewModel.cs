using BZKManage.Infrastructure;
using BZKManage.Models;
using BZKManage.Services;
using BZKManage.Views;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BZKManage.ViewModels
{
    public class TimeLogsViewModel : BaseViewModel
    {
        private readonly TimeLogRepository _timeLogRepository;
        private readonly DepartmentRepository _departmentRepository;
        private readonly EmployeeRepository _employeeRepository;
        private readonly IDialogService _dialogService;

        private ObservableCollection<TimeLogDisplay> _timeLogs;
        public ObservableCollection<TimeLogDisplay> TimeLogs
        {
            get => _timeLogs;
            set => SetProperty(ref _timeLogs, value);
        }

        private TimeLogDisplay? _selectedTimeLog;
        public TimeLogDisplay? SelectedTimeLog
        {
            get => _selectedTimeLog;
            set => SetProperty(ref _selectedTimeLog, value);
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

        private ObservableCollection<EmployeeDisplay> _filterEmployees;
        public ObservableCollection<EmployeeDisplay> FilterEmployees
        {
            get => _filterEmployees;
            set => SetProperty(ref _filterEmployees, value);
        }

        private EmployeeDisplay? _selectedEmployeeFilter;
        public EmployeeDisplay? SelectedEmployeeFilter
        {
            get => _selectedEmployeeFilter;
            set => SetProperty(ref _selectedEmployeeFilter, value);
        }

        private DateTime? _startDateFilter;
        public DateTime? StartDateFilter
        {
            get => _startDateFilter;
            set => SetProperty(ref _startDateFilter, value);
        }

        private DateTime? _endDateFilter;
        public DateTime? EndDateFilter
        {
            get => _endDateFilter;
            set => SetProperty(ref _endDateFilter, value);
        }

        public bool CanEdit => UserContext.CanEditTimeLogs;

        public ICommand LoadDataCommand { get; }
        public ICommand OpenAddWindowCommand { get; }
        public ICommand OpenEditWindowCommand { get; }
        public ICommand DeleteTimeLogCommand { get; }
        public ICommand FilterCommand { get; }
        public ICommand ResetFilterCommand { get; }

        public TimeLogsViewModel()
        {
            _timeLogs = new ObservableCollection<TimeLogDisplay>();
            _filterDepartments = new ObservableCollection<Department>();
            _filterEmployees = new ObservableCollection<EmployeeDisplay>();

            if (IsInDesignMode)
                return;

            _timeLogRepository = new TimeLogRepository();
            _departmentRepository = new DepartmentRepository();
            _employeeRepository = new EmployeeRepository();
            _dialogService = new DialogService();

            LoadDataCommand = new RelayCommand(async _ => await LoadInitialData());

            OpenAddWindowCommand = new RelayCommand(OpenAddWindow, _ => UserContext.CanEditTimeLogs);
            OpenEditWindowCommand = new RelayCommand(OpenEditWindow, p => CanExecuteEditOrDelete(p) && UserContext.CanEditTimeLogs);
            DeleteTimeLogCommand = new RelayCommand(DeleteTimeLog, p => CanExecuteEditOrDelete(p) && UserContext.CanEditTimeLogs);

            FilterCommand = new RelayCommand(async _ => await LoadTimeLogs());
            ResetFilterCommand = new RelayCommand(ResetFilters);

            LoadDataCommand.Execute(null);
        }

        private async Task LoadInitialData()
        {
            await LoadFilters();
            await LoadTimeLogs();
        }

        private async Task LoadFilters()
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

                var employeesList = await Task.Run(() => _employeeRepository.GetFilteredEmployeesDisplay(null, null));
                FilterEmployees.Clear();
                FilterEmployees.Add(new EmployeeDisplay { Id = 0, LastName = "[Все сотрудники]" });
                foreach (var emp in employeesList)
                {
                    emp.LastName = $"{emp.LastName} {emp.FirstName}";
                    FilterEmployees.Add(emp);
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка загрузки фильтров: {ex.Message}", "Ошибка");
            }
        }

        private async Task LoadTimeLogs()
        {
            try
            {
                int? departmentId = (SelectedDepartmentFilter != null && SelectedDepartmentFilter.Id > 0) ? SelectedDepartmentFilter.Id : (int?)null;
                int? employeeId = (SelectedEmployeeFilter != null && SelectedEmployeeFilter.Id > 0) ? SelectedEmployeeFilter.Id : (int?)null;

                var timeLogList = await Task.Run(() => _timeLogRepository.GetFilteredTimeLogsDisplay(StartDateFilter, EndDateFilter, employeeId, departmentId));
                TimeLogs.Clear();
                foreach (var log in timeLogList)
                {
                    TimeLogs.Add(log);
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка загрузки табеля: {ex.Message}", "Ошибка");
            }
        }

        private void ResetFilters(object? parameter)
        {
            SelectedDepartmentFilter = null;
            SelectedEmployeeFilter = null;
            StartDateFilter = null;
            EndDateFilter = null;
            FilterCommand.Execute(null);
        }

        private bool CanExecuteEditOrDelete(object? parameter)
        {
            return SelectedTimeLog != null;
        }

        private void OpenAddWindow(object? parameter)
        {
            var viewModel = new AddEditTimeLogViewModel(null);
            var window = new AddEditTimeLogView(viewModel);

            window.ShowDialog();

            FilterCommand.Execute(null);
        }

        private void OpenEditWindow(object? parameter)
        {
            if (SelectedTimeLog == null) return;

            try
            {
                var timeLogToEdit = _timeLogRepository.GetTimeLogById(SelectedTimeLog.Id);
                if (timeLogToEdit == null)
                {
                    _dialogService.ShowError("Не удалось найти запись. Возможно, она была удалена.", "Ошибка");
                    return;
                }

                var viewModel = new AddEditTimeLogViewModel(timeLogToEdit);
                var window = new AddEditTimeLogView(viewModel);

                window.ShowDialog();

                FilterCommand.Execute(null);
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка при открытии окна редактирования: {ex.Message}", "Ошибка");
            }
        }

        private void DeleteTimeLog(object? parameter)
        {
            if (SelectedTimeLog == null) return;

            bool result = _dialogService.ShowConfirmation($"Вы уверены, что хотите удалить запись (ID: {SelectedTimeLog.Id})?",
                                                         "Подтверждение удаления");

            if (result)
            {
                try
                {
                    _timeLogRepository.DeleteTimeLog(SelectedTimeLog.Id);
                    FilterCommand.Execute(null);
                }
                catch (Exception ex)
                {
                    _dialogService.ShowError($"Ошибка удаления: {ex.Message}", "Ошибка");
                }
            }
        }
    }
}