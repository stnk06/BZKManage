using BZKManage.Infrastructure;
using BZKManage.Models;
using BZKManage.Services;
using System;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BZKManage.ViewModels
{
    public class AddEditEmployeeViewModel : BaseViewModel
    {
        private Employee _currentEmployee;
        public Employee CurrentEmployee
        {
            get => _currentEmployee;
            set => SetProperty(ref _currentEmployee, value);
        }

        private ObservableCollection<Department> _allDepartments;
        public ObservableCollection<Department> AllDepartments
        {
            get => _allDepartments;
            set => SetProperty(ref _allDepartments, value);
        }

        private ObservableCollection<Position> _allPositions;
        public ObservableCollection<Position> AllPositions
        {
            get => _allPositions;
            set => SetProperty(ref _allPositions, value);
        }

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

        private readonly EmployeeRepository _employeeRepository;
        private readonly DepartmentRepository _departmentRepository;
        private readonly PositionRepository _positionRepository;
        private readonly bool _isNew;

        public AddEditEmployeeViewModel(Employee? employee)
        {
            _employeeRepository = new EmployeeRepository();
            _departmentRepository = new DepartmentRepository();
            _positionRepository = new PositionRepository();

            _isNew = employee == null;

            _allDepartments = new ObservableCollection<Department>();
            _allPositions = new ObservableCollection<Position>();

            if (_isNew)
            {
                CurrentEmployee = new Employee { IsActive = true };
                Title = "Добавить сотрудника";
            }
            else
            {
                CurrentEmployee = new Employee
                {
                    Id = employee!.Id,
                    FirstName = employee.FirstName,
                    LastName = employee.LastName,
                    Patronymic = employee.Patronymic,
                    EmployeeNumber = employee.EmployeeNumber,
                    DepartmentId = employee.DepartmentId,
                    PositionId = employee.PositionId,
                    IsActive = employee.IsActive,
                    Email = employee.Email,
                    PhoneNumber = employee.PhoneNumber
                };
                Title = "Редактировать сотрудника";
            }

            SaveCommand = new RelayCommand(SaveChanges);
            CancelCommand = new RelayCommand(CloseWindow);

            LoadComboBoxes();
        }

        private async void LoadComboBoxes()
        {
            try
            {
                var departments = await Task.Run(() => _departmentRepository.GetAllDepartments());
                AllDepartments.Clear();
                foreach (var dept in departments)
                {
                    AllDepartments.Add(dept);
                }

                var positions = await Task.Run(() => _positionRepository.GetAllPositions());
                AllPositions.Clear();
                foreach (var pos in positions)
                {
                    AllPositions.Add(pos);
                }

                if (!_isNew)
                {
                    CurrentEmployee.DepartmentId = CurrentEmployee.DepartmentId;
                    CurrentEmployee.PositionId = CurrentEmployee.PositionId;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка загрузки справочников: {ex.Message}";
            }
        }

        private void SaveChanges(object? parameter)
        {
            if (!Validate())
            {
                return;
            }

            try
            {
                if (_isNew)
                {
                    _employeeRepository.AddEmployee(CurrentEmployee);
                }
                else
                {
                    _employeeRepository.UpdateEmployee(CurrentEmployee);
                }

                CloseWindowAction?.Invoke();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка при сохранении: {ex.Message}";
            }
        }

        private bool Validate()
        {
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(CurrentEmployee.LastName))
            {
                ErrorMessage = "Фамилия обязательна.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(CurrentEmployee.FirstName))
            {
                ErrorMessage = "Имя обязательно.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(CurrentEmployee.EmployeeNumber))
            {
                ErrorMessage = "Табельный номер обязателен.";
                return false;
            }
            if (CurrentEmployee.DepartmentId == 0)
            {
                ErrorMessage = "Необходимо выбрать отдел.";
                return false;
            }
            if (CurrentEmployee.PositionId == 0)
            {
                ErrorMessage = "Необходимо выбрать должность.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(CurrentEmployee.Email) &&
                !Regex.IsMatch(CurrentEmployee.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                ErrorMessage = "Неверный формат Email.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(CurrentEmployee.PhoneNumber) &&
                !Regex.IsMatch(CurrentEmployee.PhoneNumber, @"^\+7\s?\(\d{3}\)\s?\d{3}-\d{2}-\d{2}$"))
            {
                ErrorMessage = "Неверный формат телефона. Ожидается: +7 (XXX) XXX-XX-XX";
                return false;
            }

            return true;
        }

        private void CloseWindow(object? parameter)
        {
            CloseWindowAction?.Invoke();
        }
    }
}