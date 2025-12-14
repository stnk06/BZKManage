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
    public class SystemUsersViewModel : BaseViewModel
    {
        private readonly SystemUserRepository _repository;
        private readonly IDialogService _dialogService;

        // Используем SystemUserDisplay для отображения имен
        private ObservableCollection<SystemUserDisplay> _users;
        public ObservableCollection<SystemUserDisplay> Users
        {
            get => _users;
            set => SetProperty(ref _users, value);
        }

        private SystemUserDisplay? _selectedUser;
        public SystemUserDisplay? SelectedUser
        {
            get => _selectedUser;
            set => SetProperty(ref _selectedUser, value);
        }

        public ICommand LoadDataCommand { get; }
        public ICommand OpenAddWindowCommand { get; }
        public ICommand OpenEditWindowCommand { get; }
        public ICommand DeleteCommand { get; }

        public SystemUsersViewModel()
        {
            _users = new ObservableCollection<SystemUserDisplay>();

            if (IsInDesignMode)
                return;

            _repository = new SystemUserRepository();
            _dialogService = new DialogService();

            LoadDataCommand = new RelayCommand(async _ => await LoadData());
            OpenAddWindowCommand = new RelayCommand(OpenAddWindow);
            OpenEditWindowCommand = new RelayCommand(OpenEditWindow, CanExecuteEditOrDelete);
            DeleteCommand = new RelayCommand(Delete, CanExecuteEditOrDelete);

            LoadDataCommand.Execute(null);
        }

        private async Task LoadData()
        {
            try
            {
                // Вызываем новый метод GetAllUsersDisplay
                var list = await Task.Run(() => _repository.GetAllUsersDisplay());
                Users.Clear();
                foreach (var item in list)
                {
                    Users.Add(item);
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка");
            }
        }

        private bool CanExecuteEditOrDelete(object? parameter)
        {
            return SelectedUser != null;
        }

        private void OpenAddWindow(object? parameter)
        {
            var viewModel = new AddEditSystemUserViewModel(null);
            var window = new AddEditSystemUserView(viewModel);

            window.ShowDialog();

            LoadDataCommand.Execute(null);
        }

        private void OpenEditWindow(object? parameter)
        {
            if (SelectedUser == null) return;

            // Передаем выбранного пользователя (SystemUserDisplay является SystemUser, так что это работает)
            var viewModel = new AddEditSystemUserViewModel(SelectedUser);
            var window = new AddEditSystemUserView(viewModel);

            window.ShowDialog();

            LoadDataCommand.Execute(null);
        }

        private void Delete(object? parameter)
        {
            if (SelectedUser == null) return;

            bool result = _dialogService.ShowConfirmation(
                $"Вы уверены, что хотите удалить пользователя '{SelectedUser.Login}'?",
                "Подтверждение удаления");

            if (result)
            {
                try
                {
                    _repository.DeleteUser(SelectedUser.Id);
                    LoadDataCommand.Execute(null);
                }
                catch (Exception ex)
                {
                    _dialogService.ShowError($"Ошибка удаления: {ex.Message}", "Ошибка");
                }
            }
        }
    }
}