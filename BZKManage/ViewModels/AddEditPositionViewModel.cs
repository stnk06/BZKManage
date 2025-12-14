using BZKManage.Infrastructure;
using BZKManage.Models;
using BZKManage.Services;
using System;
using System.Windows.Input;

namespace BZKManage.ViewModels
{
    public class AddEditPositionViewModel : BaseViewModel
    {
        private Position _currentPosition;
        public Position CurrentPosition
        {
            get => _currentPosition;
            set => SetProperty(ref _currentPosition, value);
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

        private readonly PositionRepository _repository;
        private readonly bool _isNew;

        public AddEditPositionViewModel(Position? position)
        {
            _repository = new PositionRepository();
            _isNew = position == null;

            if (_isNew)
            {
                CurrentPosition = new Position();
                Title = "Добавить должность";
            }
            else
            {
                CurrentPosition = new Position
                {
                    Id = position!.Id,
                    Name = position.Name
                };
                Title = "Редактировать должность";
            }

            SaveCommand = new RelayCommand(SaveChanges);
            CancelCommand = new RelayCommand(CloseWindow);
        }

        private void SaveChanges(object? parameter)
        {
            if (string.IsNullOrWhiteSpace(CurrentPosition.Name))
            {
                ErrorMessage = "Название должности не может быть пустым.";
                return;
            }

            try
            {
                if (_isNew)
                {
                    _repository.AddPosition(CurrentPosition);
                }
                else
                {
                    _repository.UpdatePosition(CurrentPosition);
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