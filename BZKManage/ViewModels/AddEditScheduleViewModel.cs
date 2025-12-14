using BZKManage.Infrastructure;
using BZKManage.Models;
using BZKManage.Services;
using System;
using System.Collections.Generic;
using System.Windows.Input;

namespace BZKManage.ViewModels
{
    public class ScheduleTypeItem
    {
        public int Value { get; set; }
        public string Display { get; set; } = string.Empty;
    }

    public class AddEditScheduleViewModel : BaseViewModel
    {
        private Schedule _currentSchedule;
        public Schedule CurrentSchedule
        {
            get => _currentSchedule;
            set => SetProperty(ref _currentSchedule, value);
        }

        private string _checkInString;
        public string CheckInString
        {
            get => _checkInString;
            set => SetProperty(ref _checkInString, value);
        }

        private string _checkOutString;
        public string CheckOutString
        {
            get => _checkOutString;
            set => SetProperty(ref _checkOutString, value);
        }

        public List<ScheduleTypeItem> ScheduleTypes { get; set; }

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

        private readonly ScheduleRepository _repository;
        private readonly bool _isNew;

        public AddEditScheduleViewModel(Schedule? schedule)
        {
            _repository = new ScheduleRepository();
            _isNew = schedule == null;

            ScheduleTypes = new List<ScheduleTypeItem>
            {
                new ScheduleTypeItem { Value = 0, Display = "0 - Стандарт" },
                new ScheduleTypeItem { Value = 1, Display = "1 - Сменный/Гибкий" }
            };

            if (_isNew)
            {
                CurrentSchedule = new Schedule();
                Title = "Добавить график";
                _checkInString = string.Empty;
                _checkOutString = string.Empty;
            }
            else
            {
                CurrentSchedule = new Schedule
                {
                    Id = schedule!.Id,
                    Name = schedule.Name,
                    ExpectedCheckIn = schedule.ExpectedCheckIn,
                    ExpectedCheckOut = schedule.ExpectedCheckOut,
                    Type = schedule.Type
                };
                Title = "Редактировать график";
                _checkInString = CurrentSchedule.ExpectedCheckIn?.ToString(@"hh\:mm") ?? string.Empty;
                _checkOutString = CurrentSchedule.ExpectedCheckOut?.ToString(@"hh\:mm") ?? string.Empty;
            }

            SaveCommand = new RelayCommand(SaveChanges);
            CancelCommand = new RelayCommand(CloseWindow);
        }

        private void SaveChanges(object? parameter)
        {
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(CurrentSchedule.Name))
            {
                ErrorMessage = "Название графика не может быть пустым.";
                return;
            }

            TimeSpan? checkIn = null;
            if (!string.IsNullOrWhiteSpace(CheckInString))
            {
                if (TimeSpan.TryParse(CheckInString, out var tsIn))
                {
                    checkIn = tsIn;
                }
                else
                {
                    ErrorMessage = "Неверный формат времени прихода. Используйте ЧЧ:ММ.";
                    return;
                }
            }

            TimeSpan? checkOut = null;
            if (!string.IsNullOrWhiteSpace(CheckOutString))
            {
                if (TimeSpan.TryParse(CheckOutString, out var tsOut))
                {
                    checkOut = tsOut;
                }
                else
                {
                    ErrorMessage = "Неверный формат времени ухода. Используйте ЧЧ:ММ.";
                    return;
                }
            }

            CurrentSchedule.ExpectedCheckIn = checkIn;
            CurrentSchedule.ExpectedCheckOut = checkOut;

            try
            {
                if (_isNew)
                {
                    _repository.AddSchedule(CurrentSchedule);
                }
                else
                {
                    _repository.UpdateSchedule(CurrentSchedule);
                }

                CloseWindowAction?.Invoke();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка при сохранении: {ex.Message}";
            }
        }

        private void CloseWindow(object? parameter)
        {
            CloseWindowAction?.Invoke();
        }
    }
}