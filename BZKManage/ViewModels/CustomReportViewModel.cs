using BZKManage.Infrastructure;
using BZKManage.Models;
using BZKManage.Services;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BZKManage.ViewModels
{
    public class CustomReportViewModel : BaseViewModel
    {
        private readonly EmployeeRepository _employeeRepository;
        private readonly TimeLogRepository _timeLogRepository;
        private readonly ExportService _exportService;
        private readonly IDialogService _dialogService;

        public ObservableCollection<string> Sources { get; } = new ObservableCollection<string> { "Сотрудники", "Табель" };

        private string _selectedSource;
        public string SelectedSource
        {
            get => _selectedSource;
            set
            {
                if (SetProperty(ref _selectedSource, value))
                {
                    LoadColumns();
                    ReportData = null; // Сброс данных при смене источника
                }
            }
        }

        private ObservableCollection<ReportColumn> _availableColumns;
        public ObservableCollection<ReportColumn> AvailableColumns
        {
            get => _availableColumns;
            set => SetProperty(ref _availableColumns, value);
        }

        private DataTable? _reportData;
        public DataTable? ReportData
        {
            get => _reportData;
            set => SetProperty(ref _reportData, value);
        }

        public ICommand GenerateCommand { get; }
        public ICommand ExportExcelCommand { get; }
        public ICommand ExportPdfCommand { get; }

        public CustomReportViewModel()
        {
            _employeeRepository = new EmployeeRepository();
            _timeLogRepository = new TimeLogRepository();
            _exportService = new ExportService();
            _dialogService = new DialogService();

            _availableColumns = new ObservableCollection<ReportColumn>();
            _selectedSource = Sources[0]; // По умолчанию "Сотрудники"

            GenerateCommand = new RelayCommand(async _ => await GenerateReport());
            ExportExcelCommand = new RelayCommand(ExportExcel, _ => ReportData != null && ReportData.Rows.Count > 0);
            ExportPdfCommand = new RelayCommand(ExportPdf, _ => ReportData != null && ReportData.Rows.Count > 0);

            if (!IsInDesignMode)
            {
                LoadColumns();
            }
        }

        private void LoadColumns()
        {
            AvailableColumns.Clear();
            Type type = SelectedSource == "Сотрудники" ? typeof(EmployeeDisplay) : typeof(TimeLogDisplay);

            // Получаем свойства, которые можно отобразить (исключаем Id и связи, если нужно)
            // Для простоты берем все публичные свойства
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var prop in properties)
            {
                // Пропускаем системные поля или ID, если хотим
                // if (prop.Name == "Id" || prop.Name.EndsWith("Id")) continue;

                AvailableColumns.Add(new ReportColumn
                {
                    Header = GetFriendlyName(prop.Name),
                    PropertyName = prop.Name,
                    IsSelected = true // По умолчанию выбраны все
                });
            }
        }

        private string GetFriendlyName(string propertyName)
        {
            // Простой маппинг имен свойств в человекочитаемые названия
            return propertyName switch
            {
                "FirstName" => "Имя",
                "LastName" => "Фамилия",
                "Patronymic" => "Отчество",
                "EmployeeNumber" => "Таб. номер",
                "DepartmentName" => "Отдел",
                "PositionName" => "Должность",
                "Email" => "Email",
                "PhoneNumber" => "Телефон",
                "IsActive" => "Активен",
                "LogDate" => "Дата",
                "EmployeeFullName" => "ФИО Сотрудника",
                "CheckInTime" => "Время прихода",
                "CheckOutTime" => "Время ухода",
                _ => propertyName
            };
        }

        private async Task GenerateReport()
        {
            var selectedColumns = AvailableColumns.Where(c => c.IsSelected).ToList();
            if (!selectedColumns.Any())
            {
                _dialogService.ShowError("Выберите хотя бы одну колонку.", "Ошибка");
                return;
            }

            try
            {
                DataTable dt = new DataTable();
                foreach (var col in selectedColumns)
                {
                    dt.Columns.Add(col.Header);
                }

                if (SelectedSource == "Сотрудники")
                {
                    var data = await Task.Run(() => _employeeRepository.GetFilteredEmployeesDisplay(null, null));
                    foreach (var item in data)
                    {
                        DataRow row = dt.NewRow();
                        foreach (var col in selectedColumns)
                        {
                            var prop = typeof(EmployeeDisplay).GetProperty(col.PropertyName);
                            row[col.Header] = prop?.GetValue(item) ?? DBNull.Value;
                        }
                        dt.Rows.Add(row);
                    }
                }
                else if (SelectedSource == "Табель")
                {
                    var data = await Task.Run(() => _timeLogRepository.GetFilteredTimeLogsDisplay(null, null, null, null));
                    foreach (var item in data)
                    {
                        DataRow row = dt.NewRow();
                        foreach (var col in selectedColumns)
                        {
                            var prop = typeof(TimeLogDisplay).GetProperty(col.PropertyName);
                            row[col.Header] = prop?.GetValue(item) ?? DBNull.Value;
                        }
                        dt.Rows.Add(row);
                    }
                }

                ReportData = dt;
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка генерации отчета: {ex.Message}", "Ошибка");
            }
        }

        private void ExportExcel(object? parameter)
        {
            if (ReportData == null) return;

            try
            {
                var dialog = new SaveFileDialog
                {
                    Filter = "Excel Files (*.xlsx)|*.xlsx",
                    FileName = $"CustomReport_{DateTime.Now:yyyyMMdd}.xlsx"
                };

                if (dialog.ShowDialog() == true)
                {
                    _exportService.ExportDataTableToExcel(ReportData, dialog.FileName);
                    _dialogService.ShowMessage("Отчет успешно экспортирован в Excel.", "Успех");
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка экспорта: {ex.Message}", "Ошибка");
            }
        }

        private void ExportPdf(object? parameter)
        {
            if (ReportData == null) return;

            try
            {
                var dialog = new SaveFileDialog
                {
                    Filter = "PDF Files (*.pdf)|*.pdf",
                    FileName = $"CustomReport_{DateTime.Now:yyyyMMdd}.pdf"
                };

                if (dialog.ShowDialog() == true)
                {
                    _exportService.ExportDataTableToPdf(ReportData, dialog.FileName);
                    _dialogService.ShowMessage("Отчет успешно экспортирован в PDF.", "Успех");
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка экспорта: {ex.Message}", "Ошибка");
            }
        }
    }
}