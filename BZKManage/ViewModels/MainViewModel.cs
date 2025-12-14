using BZKManage.Infrastructure;
using BZKManage.Models;
using System;
using System.Windows.Input;

namespace BZKManage.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private SystemUser _currentUser;
        public SystemUser CurrentUser
        {
            get => _currentUser;
            set
            {
                if (SetProperty(ref _currentUser, value))
                {
                    OnPropertyChanged(nameof(IsAdmin));
                    OnPropertyChanged(nameof(UserDisplayName));
                }
            }
        }

        public bool IsAdmin => CurrentUser != null && CurrentUser.Role == 0;

        private string _userDisplayName;
        public string UserDisplayName
        {
            get => _userDisplayName;
            set => SetProperty(ref _userDisplayName, value);
        }

        private BaseViewModel _currentView;
        public BaseViewModel CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        public ICommand ShowTimeLogsCommand { get; }
        public ICommand ShowEmployeesCommand { get; }
        public ICommand ShowReportsCommand { get; }
        public ICommand ShowCustomReportCommand { get; }
        public ICommand ShowDepartmentsCommand { get; }
        public ICommand ShowPositionsCommand { get; }
        public ICommand ShowSchedulesCommand { get; }
        public ICommand ShowEmployeeSchedulesCommand { get; }
        public ICommand ShowSystemUsersCommand { get; }
        public ICommand LogoutCommand { get; }

        public Action? OnLogoutRequested { get; set; }

        public MainViewModel(SystemUser user)
        {
            _currentUser = user;
            _userDisplayName = $"Вы вошли как: {user.Login}";

            ShowTimeLogsCommand = new RelayCommand(ShowTimeLogs);
            ShowEmployeesCommand = new RelayCommand(ShowEmployees);
            ShowReportsCommand = new RelayCommand(ShowReports);
            ShowCustomReportCommand = new RelayCommand(ShowCustomReport);
            ShowDepartmentsCommand = new RelayCommand(ShowDepartments);
            ShowPositionsCommand = new RelayCommand(ShowPositions);
            ShowSchedulesCommand = new RelayCommand(ShowSchedules);
            ShowEmployeeSchedulesCommand = new RelayCommand(ShowEmployeeSchedules);
            ShowSystemUsersCommand = new RelayCommand(ShowSystemUsers);
            LogoutCommand = new RelayCommand(Logout);

            ShowTimeLogs(null);
        }

        private void ShowTimeLogs(object? p) => CurrentView = new TimeLogsViewModel();
        private void ShowEmployees(object? p) => CurrentView = new EmployeesViewModel();
        private void ShowReports(object? p) => CurrentView = new ReportsViewModel();
        private void ShowCustomReport(object? p) => CurrentView = new CustomReportViewModel();
        private void ShowDepartments(object? p) => CurrentView = new DepartmentsViewModel();
        private void ShowPositions(object? p) => CurrentView = new PositionsViewModel();
        private void ShowSchedules(object? p) => CurrentView = new SchedulesViewModel();
        private void ShowEmployeeSchedules(object? p) => CurrentView = new EmployeeSchedulesViewModel();
        private void ShowSystemUsers(object? p) => CurrentView = new SystemUsersViewModel();

        private void Logout(object? p)
        {
            OnLogoutRequested?.Invoke();
        }
    }
}