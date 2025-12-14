using BZKManage.Infrastructure;
using BZKManage.Models;
using BZKManage.Services;
using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BZKManage.ViewModels
{
    public class ReportsViewModel : BaseViewModel
    {
        private readonly ReportRepository _reportRepository;
        private readonly ExportService _exportService;
        private readonly DepartmentRepository _departmentRepository;
        private readonly IDialogService _dialogService;

        private ObservableCollection<EmployeeWorkSummary> _summaryResults;
        public ObservableCollection<EmployeeWorkSummary> SummaryResults
        {
            get => _summaryResults;
            set => SetProperty(ref _summaryResults, value);
        }

        private ObservableCollection<Department> _filterDepartments;
        public ObservableCollection<Department> FilterDepartments
        {
            get => _filterDepartments;
            set => SetProperty(ref _filterDepartments, value);
        }

        private Department? _selectedDepartmentFilter;
        public Department? SelectedDepartmentFilter
        {
            get => _selectedDepartmentFilter;
            set => SetProperty(ref _selectedDepartmentFilter, value);
        }

        private DateTime? _startDateFilter;
        public DateTime? StartDateFilter
        {
            get => _startDateFilter;
            set => SetProperty(ref _startDateFilter, value);
        }

        private DateTime? _endDateFilter;
        public DateTime? EndDateFilter
        {
            get => _endDateFilter;
            set => SetProperty(ref _endDateFilter, value);
        }

        public ICommand LoadFiltersCommand { get; }
        public ICommand RunReportCommand { get; }
        public ICommand ExportExcelCommand { get; }
        public ICommand ExportPdfCommand { get; }

        public ReportsViewModel()
        {
            _summaryResults = new ObservableCollection<EmployeeWorkSummary>();
            _filterDepartments = new ObservableCollection<Department>();

            if (IsInDesignMode)
                return;

            _reportRepository = new ReportRepository();
            _exportService = new ExportService();
            _departmentRepository = new DepartmentRepository();
            _dialogService = new DialogService();

            _summaryResults = new ObservableCollection<EmployeeWorkSummary>();
            _filterDepartments = new ObservableCollection<Department>();

            LoadFiltersCommand = new RelayCommand(async _ => await LoadFilters());
            RunReportCommand = new RelayCommand(async _ => await RunReport());
            ExportExcelCommand = new RelayCommand(ExportExcel, CanExport);
            ExportPdfCommand = new RelayCommand(ExportPdf, CanExport);

            LoadFiltersCommand.Execute(null);
        }

        private async Task LoadFilters()
        {
            try
            {
                var departmentsList = await Task.Run(() => _departmentRepository.GetAllDepartments());
                FilterDepartments.Clear();
                FilterDepartments.Add(new Department { Id = 0, Name = "[Все отделы]" });
                foreach (var dept in departmentsList)
                {
                    FilterDepartments.Add(dept);
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка загрузки отделов: {ex.Message}", "Ошибка");
            }
        }

        private async Task RunReport()
        {

            try
            {
                int? departmentId = (SelectedDepartmentFilter != null && SelectedDepartmentFilter.Id > 0)
                                    ? SelectedDepartmentFilter.Id
                                    : (int?)null;

                var results = await Task.Run(() => _reportRepository.GetWorkSummaryReport(StartDateFilter, EndDateFilter, departmentId));
                SummaryResults.Clear();
                foreach (var item in results)
                {
                    SummaryResults.Add(item);
                }

                if (!SummaryResults.Any())
                {
                    _dialogService.ShowMessage("Данные по заданным фильтрам не найдены.", "Информация");
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка формирования отчета: {ex.Message}", "Ошибка");
            }
        }

        private bool CanExport(object? parameter)
        {
            return SummaryResults.Any();
        }

        private void ExportExcel(object? parameter)
        {
            try
            {
                var dialog = new SaveFileDialog
                {
                    Filter = "Excel Files (*.xlsx)|*.xlsx",
                    FileName = $"BZK_Report_{DateTime.Now:yyyyMMdd}.xlsx"
                };

                if (dialog.ShowDialog() == true)
                {
                    _exportService.ExportToExcel(SummaryResults, dialog.FileName);
                    _dialogService.ShowMessage("Отчет успешно экспортирован в Excel.", "Экспорт завершен");
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка экспорта в Excel: {ex.Message}", "Ошибка");
            }
        }

        private void ExportPdf(object? parameter)
        {
            try
            {
                var dialog = new SaveFileDialog
                {
                    Filter = "PDF Files (*.pdf)|*.pdf",
                    FileName = $"BZK_Report_{DateTime.Now:yyyyMMdd}.pdf"
                };

                if (dialog.ShowDialog() == true)
                {
                    _exportService.ExportToPdf(SummaryResults, dialog.FileName);
                    _dialogService.ShowMessage("Отчет успешно экспортирован в PDF.", "Экспорт завершен");
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка экспорта в PDF: {ex.Message}", "Ошибка");
            }
        }
    }
}