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
    public class SchedulesViewModel : BaseViewModel
    {
        private readonly ScheduleRepository _repository;
        private readonly IDialogService _dialogService;
        private ObservableCollection<Schedule> _schedules;
        public ObservableCollection<Schedule> Schedules
        {
            get => _schedules;
            set => SetProperty(ref _schedules, value);
        }

        private Schedule? _selectedSchedule;
        public Schedule? SelectedSchedule
        {
            get => _selectedSchedule;
            set => SetProperty(ref _selectedSchedule, value);
        }

        public bool CanEdit => UserContext.CanEditDictionaries;

        public ICommand LoadSchedulesCommand { get; }
        public ICommand OpenAddWindowCommand { get; }
        public ICommand OpenEditWindowCommand { get; }
        public ICommand DeleteScheduleCommand { get; }

        public SchedulesViewModel()
        {
            _schedules = new ObservableCollection<Schedule>();

            if (IsInDesignMode)
                return;

            _repository = new ScheduleRepository();
            _dialogService = new DialogService();

            LoadSchedulesCommand = new RelayCommand(async _ => await LoadSchedules());

            OpenAddWindowCommand = new RelayCommand(OpenAddWindow, _ => UserContext.CanEditDictionaries);
            OpenEditWindowCommand = new RelayCommand(OpenEditWindow, p => CanExecuteEditOrDelete(p) && UserContext.CanEditDictionaries);
            DeleteScheduleCommand = new RelayCommand(DeleteSchedule, p => CanExecuteEditOrDelete(p) && UserContext.CanEditDictionaries);

            LoadSchedulesCommand.Execute(null);
        }

        private async Task LoadSchedules()
        {
            try
            {
                var schedulesList = await Task.Run(() => _repository.GetAllSchedules());
                Schedules.Clear();
                foreach (var sch in schedulesList)
                {
                    Schedules.Add(sch);
                }
            }
            catch (System.Exception ex)
            {
                _dialogService.ShowError($"Ошибка загрузки графиков: {ex.Message}", "Ошибка");
            }
        }

        private bool CanExecuteEditOrDelete(object? parameter)
        {
            return SelectedSchedule != null;
        }

        private void OpenAddWindow(object? parameter)
        {
            var viewModel = new AddEditScheduleViewModel(null);
            var window = new AddEditScheduleView(viewModel);

            window.ShowDialog();

            LoadSchedulesCommand.Execute(null);
        }

        private void OpenEditWindow(object? parameter)
        {
            if (SelectedSchedule == null) return;

            var viewModel = new AddEditScheduleViewModel(SelectedSchedule);
            var window = new AddEditScheduleView(viewModel);

            window.ShowDialog();

            LoadSchedulesCommand.Execute(null);
        }

        private void DeleteSchedule(object? parameter)
        {
            if (SelectedSchedule == null) return;

            bool result = _dialogService.ShowConfirmation($"Вы уверены, что хотите удалить '{SelectedSchedule.Name}'?",
                                                         "Подтверждение удаления");

            if (result)
            {
                try
                {
                    _repository.DeleteSchedule(SelectedSchedule.Id);
                    LoadSchedulesCommand.Execute(null);
                }
                catch (System.Exception ex)
                {
                    _dialogService.ShowError($"Ошибка удаления: {ex.Message}", "Ошибка");
                }
            }
        }
    }
}