using BZKManage.Infrastructure;
using BZKManage.Models;
using BZKManage.Services;
using System;
using System.Windows.Input;

namespace BZKManage.ViewModels
{
    public class AddEditDepartmentViewModel : BaseViewModel
    {
        private Department _currentDepartment;
        public Department CurrentDepartment
        {
            get => _currentDepartment;
            set => SetProperty(ref _currentDepartment, value);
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

        private readonly DepartmentRepository _repository;
        private readonly bool _isNew;

        public AddEditDepartmentViewModel(Department? department)
        {
            _repository = new DepartmentRepository();
            _isNew = department == null;

            if (_isNew)
            {
                CurrentDepartment = new Department();
                Title = "Добавить отдел";
            }
            else
            {
                CurrentDepartment = new Department
                {
                    Id = department!.Id,
                    Name = department.Name
                };
                Title = "Редактировать отдел";
            }

            SaveCommand = new RelayCommand(SaveChanges);
            CancelCommand = new RelayCommand(CloseWindow);
        }

        private void SaveChanges(object? parameter)
        {
            if (string.IsNullOrWhiteSpace(CurrentDepartment.Name))
            {
                ErrorMessage = "Название отдела не может быть пустым.";
                return;
            }

            try
            {
                if (_isNew)
                {
                    _repository.AddDepartment(CurrentDepartment);
                }
                else
                {
                    _repository.UpdateDepartment(CurrentDepartment);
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