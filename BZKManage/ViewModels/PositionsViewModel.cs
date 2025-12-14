using BZKManage.Infrastructure;
using BZKManage.Models;
using BZKManage.Services;
using BZKManage.Views;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System;
using System.Windows.Input;

namespace BZKManage.ViewModels
{
    public class PositionsViewModel : BaseViewModel
    {
        private readonly PositionRepository _repository;
        private readonly IDialogService _dialogService;
        private ObservableCollection<Position> _positions;
        public ObservableCollection<Position> Positions
        {
            get => _positions;
            set => SetProperty(ref _positions, value);
        }

        private Position? _selectedPosition;
        public Position? SelectedPosition
        {
            get => _selectedPosition;
            set => SetProperty(ref _selectedPosition, value);
        }

        public bool CanEdit => UserContext.CanEditDictionaries;

        public ICommand LoadPositionsCommand { get; }
        public ICommand OpenAddWindowCommand { get; }
        public ICommand OpenEditWindowCommand { get; }
        public ICommand DeletePositionCommand { get; }

        public PositionsViewModel()
        {
            _positions = new ObservableCollection<Position>();

            if (IsInDesignMode)
                return;

            _repository = new PositionRepository();
            _dialogService = new DialogService();

            LoadPositionsCommand = new RelayCommand(async _ => await LoadPositions());

            OpenAddWindowCommand = new RelayCommand(OpenAddWindow, _ => UserContext.CanEditDictionaries);
            OpenEditWindowCommand = new RelayCommand(OpenEditWindow, p => CanExecuteEditOrDelete(p) && UserContext.CanEditDictionaries);
            DeletePositionCommand = new RelayCommand(DeletePosition, p => CanExecuteEditOrDelete(p) && UserContext.CanEditDictionaries);

            LoadPositionsCommand.Execute(null);
        }

        private async Task LoadPositions()
        {
            try
            {
                var positionsList = await Task.Run(() => _repository.GetAllPositions());
                Positions.Clear();
                foreach (var pos in positionsList)
                {
                    Positions.Add(pos);
                }
            }
            catch (System.Exception ex)
            {
                _dialogService.ShowError($"Ошибка загрузки должностей: {ex.Message}", "Ошибка");
            }
        }

        private bool CanExecuteEditOrDelete(object? parameter)
        {
            return SelectedPosition != null;
        }

        private void OpenAddWindow(object? parameter)
        {
            var viewModel = new AddEditPositionViewModel(null);
            var window = new AddEditPositionView(viewModel);

            window.ShowDialog();

            LoadPositionsCommand.Execute(null);
        }

        private void OpenEditWindow(object? parameter)
        {
            if (SelectedPosition == null) return;

            var viewModel = new AddEditPositionViewModel(SelectedPosition);
            var window = new AddEditPositionView(viewModel);

            window.ShowDialog();

            LoadPositionsCommand.Execute(null);
        }

        private void DeletePosition(object? parameter)
        {
            if (SelectedPosition == null) return;

            bool result = _dialogService.ShowConfirmation($"Вы уверены, что хотите удалить '{SelectedPosition.Name}'?",
                                                         "Подтверждение удаления");

            if (result)
            {
                try
                {
                    _repository.DeletePosition(SelectedPosition.Id);
                    LoadPositionsCommand.Execute(null);
                }
                catch (System.Exception ex)
                {
                    _dialogService.ShowError($"Ошибка удаления: {ex.Message}", "Ошибка");
                }
            }
        }
    }
}