using BZKManage.Infrastructure;
using BZKManage.Models;
using BZKManage.Services;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BZKManage.ViewModels
{
    public class AddEditEmployeeScheduleViewModel : BaseViewModel
    {
        private EmployeeSchedule _currentEmployeeSchedule;
        public EmployeeSchedule CurrentEmployeeSchedule
        {
            get => _currentEmployeeSchedule;
            set => SetProperty(ref _currentEmployeeSchedule, value);
        }

        private ObservableCollection<EmployeeDisplay> _allEmployees;
        public ObservableCollection<EmployeeDisplay> AllEmployees
        {
            get => _allEmployees;
            set => SetProperty(ref _allEmployees, value);
        }

        private ObservableCollection<Schedule> _allSchedules;
        public ObservableCollection<Schedule> AllSchedules
        {
            get => _allSchedules;
            set => SetProperty(ref _allSchedules, value);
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

        private readonly EmployeeScheduleRepository _repository;
        private readonly EmployeeRepository _employeeRepository;
        private readonly ScheduleRepository _scheduleRepository;
        private readonly IDialogService _dialogService;
        private readonly bool _isNew;

        public AddEditEmployeeScheduleViewModel(EmployeeSchedule? employeeSchedule)
        {
            _repository = new EmployeeScheduleRepository();
            _employeeRepository = new EmployeeRepository();
            _scheduleRepository = new ScheduleRepository();
            _dialogService = new DialogService();

            _allEmployees = new ObservableCollection<EmployeeDisplay>();
            _allSchedules = new ObservableCollection<Schedule>();

            _isNew = employeeSchedule == null;

            if (_isNew)
            {
                CurrentEmployeeSchedule = new EmployeeSchedule { EffectiveDate = DateTime.Today };
                Title = "Назначить график";
            }
            else
            {
                CurrentEmployeeSchedule = new EmployeeSchedule
                {
                    Id = employeeSchedule!.Id,
                    EmployeeId = employeeSchedule.EmployeeId,
                    ScheduleId = employeeSchedule.ScheduleId,
                    EffectiveDate = employeeSchedule.EffectiveDate
                };
                Title = "Редактировать назначение";
            }

            SaveCommand = new RelayCommand(SaveChanges);
            CancelCommand = new RelayCommand(CloseWindow);

            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                var employees = await Task.Run(() => _employeeRepository.GetFilteredEmployeesDisplay(null, null));
                AllEmployees.Clear();
                foreach (var emp in employees)
                {
                    // Показываем только активных сотрудников для назначения, 
                    // но при редактировании нужно быть аккуратнее (вдруг сотрудник уже уволен, но запись правим).
                    // Для простоты загружаем всех.
                    AllEmployees.Add(emp);
                }

                var schedules = await Task.Run(() => _scheduleRepository.GetAllSchedules());
                AllSchedules.Clear();
                foreach (var sch in schedules)
                {
                    AllSchedules.Add(sch);
                }

                // Если это редактирование, убеждаемся что UI обновил выбранные значения
                if (!_isNew)
                {
                    OnPropertyChanged(nameof(CurrentEmployeeSchedule));
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка загрузки данных: {ex.Message}", "Ошибка");
            }
        }

        private void SaveChanges(object? parameter)
        {
            if (CurrentEmployeeSchedule.EmployeeId == 0)
            {
                _dialogService.ShowError("Необходимо выбрать сотрудника.", "Ошибка валидации");
                return;
            }
            if (CurrentEmployeeSchedule.ScheduleId == 0)
            {
                _dialogService.ShowError("Необходимо выбрать график.", "Ошибка валидации");
                return;
            }

            try
            {
                if (_isNew)
                {
                    _repository.AddEmployeeSchedule(CurrentEmployeeSchedule);
                }
                else
                {
                    _repository.UpdateEmployeeSchedule(CurrentEmployeeSchedule);
                }
                CloseWindowAction?.Invoke();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка сохранения: {ex.Message}", "Ошибка");
            }
        }

        private void CloseWindow(object? parameter)
        {
            CloseWindowAction?.Invoke();
        }
    }
}