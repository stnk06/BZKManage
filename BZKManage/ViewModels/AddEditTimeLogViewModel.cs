using BZKManage.Infrastructure;
using BZKManage.Models;
using BZKManage.Services;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BZKManage.ViewModels
{
    public class AddEditTimeLogViewModel : BaseViewModel
    {
        private TimeLog _currentTimeLog;
        public TimeLog CurrentTimeLog
        {
            get => _currentTimeLog;
            set => SetProperty(ref _currentTimeLog, value);
        }

        private ObservableCollection<EmployeeDisplay> _allEmployees;
        public ObservableCollection<EmployeeDisplay> AllEmployees
        {
            get => _allEmployees;
            set => SetProperty(ref _allEmployees, value);
        }

        private string _checkInTimeString = string.Empty;
        public string CheckInTimeString
        {
            get => _checkInTimeString;
            set => SetProperty(ref _checkInTimeString, value);
        }

        private string _checkOutTimeString = string.Empty;
        public string CheckOutTimeString
        {
            get => _checkOutTimeString;
            set => SetProperty(ref _checkOutTimeString, value);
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

        private readonly TimeLogRepository _timeLogRepository;
        private readonly EmployeeRepository _employeeRepository;
        private readonly bool _isNew;

        public AddEditTimeLogViewModel(TimeLog? timeLog)
        {
            _timeLogRepository = new TimeLogRepository();
            _employeeRepository = new EmployeeRepository();
            _allEmployees = new ObservableCollection<EmployeeDisplay>();
            _isNew = timeLog == null;

            if (_isNew)
            {
                CurrentTimeLog = new TimeLog { LogDate = DateTime.Today };
                Title = "Добавить запись табеля";
            }
            else
            {
                CurrentTimeLog = new TimeLog
                {
                    Id = timeLog!.Id,
                    EmployeeId = timeLog.EmployeeId,
                    LogDate = timeLog.LogDate,
                    CheckInTime = timeLog.CheckInTime,
                    CheckOutTime = timeLog.CheckOutTime
                };
                Title = "Редактировать запись табеля";
                CheckInTimeString = CurrentTimeLog.CheckInTime.ToString("HH:mm");
                CheckOutTimeString = CurrentTimeLog.CheckOutTime?.ToString("HH:mm") ?? string.Empty;
            }

            SaveCommand = new RelayCommand(SaveChanges);
            CancelCommand = new RelayCommand(CloseWindow);

            LoadEmployees();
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

                if (!_isNew)
                {
                    CurrentTimeLog.EmployeeId = CurrentTimeLog.EmployeeId;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка загрузки сотрудников: {ex.Message}";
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
                    _timeLogRepository.AddTimeLog(CurrentTimeLog);
                }
                else
                {
                    _timeLogRepository.UpdateTimeLog(CurrentTimeLog);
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

            if (CurrentTimeLog.EmployeeId == 0)
            {
                ErrorMessage = "Необходимо выбрать сотрудника.";
                return false;
            }

            if (!TimeSpan.TryParse(CheckInTimeString, out var checkInTs))
            {
                ErrorMessage = "Неверный формат времени прихода (ЧЧ:ММ).";
                return false;
            }

            CurrentTimeLog.LogDate = CurrentTimeLog.LogDate.Date;
            CurrentTimeLog.CheckInTime = CurrentTimeLog.LogDate.Add(checkInTs);

            CurrentTimeLog.CheckOutTime = null;
            if (!string.IsNullOrWhiteSpace(CheckOutTimeString))
            {
                if (TimeSpan.TryParse(CheckOutTimeString, out var checkOutTs))
                {
                    CurrentTimeLog.CheckOutTime = CurrentTimeLog.LogDate.Add(checkOutTs);

                    if (CurrentTimeLog.CheckOutTime <= CurrentTimeLog.CheckInTime)
                    {
                        ErrorMessage = "Время ухода должно быть позже времени прихода.";
                        return false;
                    }
                }
                else
                {
                    ErrorMessage = "Неверный формат времени ухода (ЧЧ:ММ).";
                    return false;
                }
            }

            return true;
        }

        private void CloseWindow(object? parameter)
        {
            CloseWindowAction?.Invoke();
        }
    }
}