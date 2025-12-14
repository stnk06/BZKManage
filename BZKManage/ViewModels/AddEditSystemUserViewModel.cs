using BZKManage.Infrastructure;
using BZKManage.Models;
using BZKManage.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BZKManage.ViewModels
{
    public class RoleItem
    {
        public int Value { get; set; }
        public string Display { get; set; } = string.Empty;
    }

    public class AddEditSystemUserViewModel : BaseViewModel
    {
        private SystemUser _currentUser;
        public SystemUser CurrentUser
        {
            get => _currentUser;
            set => SetProperty(ref _currentUser, value);
        }
        public string Password { get; set; } = string.Empty;

        private ObservableCollection<EmployeeDisplay> _allEmployees;
        public ObservableCollection<EmployeeDisplay> AllEmployees
        {
            get => _allEmployees;
            set => SetProperty(ref _allEmployees, value);
        }

        public List<RoleItem> AvailableRoles { get; } = new List<RoleItem>
        {
            new RoleItem { Value = 0, Display = "Администратор (Admin)" },
            new RoleItem { Value = 1, Display = "Кадровик (HR)" },
            new RoleItem { Value = 2, Display = "Менеджер (Manager)" }
        };

        private string _errorMessage;
        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        private string _title;
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public Action? CloseWindowAction { get; set; }

        private readonly SystemUserRepository _repository;
        private readonly EmployeeRepository _employeeRepository;
        private readonly bool _isNew;

        public AddEditSystemUserViewModel(SystemUser? user)
        {
            _repository = new SystemUserRepository();
            _employeeRepository = new EmployeeRepository();
            _allEmployees = new ObservableCollection<EmployeeDisplay>();

            _isNew = user == null;

            if (_isNew)
            {
                CurrentUser = new SystemUser { Role = 1 };
                Title = "Создать пользователя";
            }
            else
            {
                CurrentUser = new SystemUser
                {
                    Id = user!.Id,
                    Login = user.Login,
                    Role = user.Role,
                    LinkedEmployeeId = user.LinkedEmployeeId,
                    PasswordHash = user.PasswordHash
                };
                Title = "Редактировать пользователя";
            }

            SaveCommand = new RelayCommand(SaveChanges);
            CancelCommand = new RelayCommand(CloseWindow);

            if (!IsInDesignMode)
            {
                LoadEmployees();
            }
        }

        private async void LoadEmployees()
        {
            try
            {
                var employees = await Task.Run(() => _employeeRepository.GetFilteredEmployeesDisplay(null, null));
                AllEmployees.Clear();
                foreach (var emp in employees)
                {
                    AllEmployees.Add(emp);
                }

                OnPropertyChanged(nameof(CurrentUser));
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка загрузки сотрудников: {ex.Message}";
            }
        }

        private void SaveChanges(object? parameter)
        {
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(CurrentUser.Login))
            {
                ErrorMessage = "Логин обязателен.";
                return;
            }

            try
            {
                if (_isNew)
                {
                    if (string.IsNullOrWhiteSpace(Password))
                    {
                        ErrorMessage = "Для нового пользователя пароль обязателен.";
                        return;
                    }
                    _repository.AddUser(CurrentUser, Password);
                }
                else
                {
                    _repository.UpdateUser(CurrentUser);

                    if (!string.IsNullOrWhiteSpace(Password))
                    {
                        _repository.UpdatePassword(CurrentUser.Id, Password);
                    }
                }

                CloseWindowAction?.Invoke();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка сохранения: {ex.Message}";
            }
        }

        private void CloseWindow(object? parameter)
        {
            CloseWindowAction?.Invoke();
        }
    }
}