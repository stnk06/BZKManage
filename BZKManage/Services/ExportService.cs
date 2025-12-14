using BZKManage.Models;
using ClosedXML.Excel;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BZKManage.Services
{
    public class ExportService
    {
        public ExportService()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        // --- Методы для статического отчета ---

        public void ExportToExcel(IEnumerable<EmployeeWorkSummary> summary, string filePath)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Сводный отчет");

                var headers = new string[]
                {
                    "ID Сотрудника",
                    "ФИО",
                    "Отдел",
                    "Должность",
                    "Дней отработано",
                    "Часов отработано"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cell(1, i + 1).Value = headers[i];
                    var style = worksheet.Cell(1, i + 1).Style;
                    style.Font.Bold = true;
                    style.Fill.BackgroundColor = XLColor.LightGray;
                    style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                }

                int row = 2;
                foreach (var item in summary)
                {
                    worksheet.Cell(row, 1).Value = item.EmployeeId;
                    worksheet.Cell(row, 2).Value = item.EmployeeFullName;
                    worksheet.Cell(row, 3).Value = item.DepartmentName;
                    worksheet.Cell(row, 4).Value = item.PositionName;
                    worksheet.Cell(row, 5).Value = item.TotalDaysWorked;
                    worksheet.Cell(row, 6).Value = item.TotalHoursWorked;
                    worksheet.Cell(row, 6).Style.NumberFormat.Format = "0.00";

                    for (int i = 1; i <= 6; i++)
                    {
                        worksheet.Cell(row, i).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    }
                    row++;
                }

                worksheet.Columns().AdjustToContents();
                workbook.SaveAs(filePath);
            }
        }

        public void ExportToPdf(IEnumerable<EmployeeWorkSummary> summary, string filePath)
        {
            using (var document = new PdfDocument())
            {
                var page = document.AddPage();
                var gfx = XGraphics.FromPdfPage(page);

                // ИСПРАВЛЕНИЕ: Убрали XFontStyle, используем конструктор по умолчанию.
                // Шрифт Arial, размер 10.
                var font = new XFont("Arial", 10);
                // Для заголовков пока используем тот же шрифт, чтобы избежать ошибок компиляции
                var boldFont = new XFont("Arial", 10);

                double y = 40;
                double x = 40;
                double pageMargin = 40;
                double cellHeight = 20;

                double[] columnWidths = { 40, 150, 100, 100, 40, 40 };

                var headers = new string[]
                {
                    "ID", "ФИО", "Отдел", "Должность", "Дни", "Часы"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    gfx.DrawRectangle(XPens.Black, x, y, columnWidths[i], cellHeight);
                    gfx.DrawString(headers[i], boldFont, XBrushes.Black,
                                   new XRect(x + 5, y, columnWidths[i] - 10, cellHeight),
                                   XStringFormats.CenterLeft);
                    x += columnWidths[i];
                }
                y += cellHeight;

                foreach (var item in summary)
                {
                    if (y + cellHeight > page.Height - pageMargin)
                    {
                        page = document.AddPage();
                        gfx = XGraphics.FromPdfPage(page);
                        y = pageMargin;
                    }

                    x = pageMargin;
                    var values = new string[]
                    {
                        item.EmployeeId.ToString(),
                        item.EmployeeFullName,
                        item.DepartmentName,
                        item.PositionName,
                        item.TotalDaysWorked.ToString(),
                        item.TotalHoursWorked.ToString("0.00")
                    };

                    for (int i = 0; i < values.Length; i++)
                    {
                        gfx.DrawRectangle(XPens.Black, x, y, columnWidths[i], cellHeight);
                        gfx.DrawString(values[i], font, XBrushes.Black,
                                       new XRect(x + 5, y, columnWidths[i] - 10, cellHeight),
                                       XStringFormats.CenterLeft);
                        x += columnWidths[i];
                    }
                    y += cellHeight;
                }

                document.Save(filePath);
            }
        }

        // --- МЕТОДЫ ДЛЯ КОНСТРУКТОРА ОТЧЕТОВ (DataTable) ---

        public void ExportDataTableToExcel(DataTable data, string filePath)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Пользовательский отчет");

                var table = worksheet.Cell(1, 1).InsertTable(data);

                table.Theme = XLTableTheme.TableStyleMedium9;
                worksheet.Columns().AdjustToContents();

                workbook.SaveAs(filePath);
            }
        }

        public void ExportDataTableToPdf(DataTable data, string filePath)
        {
            using (var document = new PdfDocument())
            {
                var page = document.AddPage();
                page.Orientation = PdfSharp.PageOrientation.Landscape;

                var gfx = XGraphics.FromPdfPage(page);

                // ИСПРАВЛЕНИЕ: Аналогично убрали XFontStyle
                var font = new XFont("Arial", 9);
                var boldFont = new XFont("Arial", 9);

                double pageMargin = 30;
                double y = pageMargin;
                double x = pageMargin;
                double cellHeight = 20;

                int colCount = data.Columns.Count;
                double availableWidth = page.Width - (pageMargin * 2);
                double colWidth = availableWidth / colCount;

                // Заголовки
                for (int i = 0; i < colCount; i++)
                {
                    gfx.DrawRectangle(XPens.Black, x, y, colWidth, cellHeight);
                    gfx.DrawString(data.Columns[i].ColumnName, boldFont, XBrushes.Black,
                                   new XRect(x + 2, y, colWidth - 4, cellHeight),
                                   XStringFormats.CenterLeft);
                    x += colWidth;
                }
                y += cellHeight;

                // Данные
                foreach (DataRow row in data.Rows)
                {
                    if (y + cellHeight > page.Height - pageMargin)
                    {
                        page = document.AddPage();
                        page.Orientation = PdfSharp.PageOrientation.Landscape;
                        gfx = XGraphics.FromPdfPage(page);
                        y = pageMargin;
                    }

                    x = pageMargin;
                    for (int i = 0; i < colCount; i++)
                    {
                        gfx.DrawRectangle(XPens.Black, x, y, colWidth, cellHeight);
                        string cellValue = row[i]?.ToString() ?? "";

                        if (cellValue.Length > 20) cellValue = cellValue.Substring(0, 17) + "...";

                        gfx.DrawString(cellValue, font, XBrushes.Black,
                                       new XRect(x + 2, y, colWidth - 4, cellHeight),
                                       XStringFormats.CenterLeft);
                        x += colWidth;
                    }
                    y += cellHeight;
                }

                document.Save(filePath);
            }
        }
    }
}