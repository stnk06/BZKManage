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
    public class EmployeeSchedulesViewModel : BaseViewModel
    {
        private readonly EmployeeScheduleRepository _repository;
        private readonly IDialogService _dialogService;

        private ObservableCollection<EmployeeScheduleDisplay> _employeeSchedules;
        public ObservableCollection<EmployeeScheduleDisplay> EmployeeSchedules
        {
            get => _employeeSchedules;
            set => SetProperty(ref _employeeSchedules, value);
        }

        private EmployeeScheduleDisplay? _selectedEmployeeSchedule;
        public EmployeeScheduleDisplay? SelectedEmployeeSchedule
        {
            get => _selectedEmployeeSchedule;
            set => SetProperty(ref _selectedEmployeeSchedule, value);
        }

        public ICommand LoadDataCommand { get; }
        public ICommand OpenAddWindowCommand { get; }
        public ICommand OpenEditWindowCommand { get; }
        public ICommand DeleteCommand { get; }

        public EmployeeSchedulesViewModel()
        {
            _employeeSchedules = new ObservableCollection<EmployeeScheduleDisplay>();

            if (IsInDesignMode)
                return;

            _repository = new EmployeeScheduleRepository();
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
                var list = await Task.Run(() => _repository.GetEmployeeSchedulesDisplay());
                EmployeeSchedules.Clear();
                foreach (var item in list)
                {
                    EmployeeSchedules.Add(item);
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка загрузки данных: {ex.Message}", "Ошибка");
            }
        }

        private bool CanExecuteEditOrDelete(object? parameter)
        {
            return SelectedEmployeeSchedule != null;
        }

        private void OpenAddWindow(object? parameter)
        {
            var viewModel = new AddEditEmployeeScheduleViewModel(null);
            var window = new AddEditEmployeeScheduleView(viewModel);

            window.ShowDialog();

            LoadDataCommand.Execute(null);
        }

        private void OpenEditWindow(object? parameter)
        {
            if (SelectedEmployeeSchedule == null) return;

            try
            {
                // Получаем полную сущность по ID для редактирования
                var scheduleToEdit = _repository.GetEmployeeScheduleById(SelectedEmployeeSchedule.Id);
                if (scheduleToEdit == null)
                {
                    _dialogService.ShowError("Запись не найдена. Возможно, она была удалена.", "Ошибка");
                    return;
                }

                var viewModel = new AddEditEmployeeScheduleViewModel(scheduleToEdit);
                var window = new AddEditEmployeeScheduleView(viewModel);

                window.ShowDialog();

                LoadDataCommand.Execute(null);
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка открытия окна редактирования: {ex.Message}", "Ошибка");
            }
        }

        private void Delete(object? parameter)
        {
            if (SelectedEmployeeSchedule == null) return;

            bool result = _dialogService.ShowConfirmation(
                $"Вы уверены, что хотите удалить назначение графика для сотрудника {SelectedEmployeeSchedule.EmployeeFullName}?",
                "Подтверждение удаления");

            if (result)
            {
                try
                {
                    _repository.DeleteEmployeeSchedule(SelectedEmployeeSchedule.Id);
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