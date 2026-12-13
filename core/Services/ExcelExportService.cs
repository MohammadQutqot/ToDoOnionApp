
using ClosedXML.Excel;
using core.Entities;
using core.Interfaces;

namespace core.Services
{
    public class ExcelExportService : IExcelExportService
    {
        public byte[] ExportTasks(IReadOnlyList<TaskItem> tasks)
        {
            using var workbook = new XLWorkbook();

            var worksheet = workbook.Worksheets.Add("Tasks");

            worksheet.Cell(1, 1).Value = "Title";
            worksheet.Cell(1, 2).Value = "Status";
            worksheet.Cell(1, 3).Value = "Category";
            worksheet.Cell(1, 4).Value = "Tags";
            worksheet.Cell(1, 5).Value = "Created Date";

            var header = worksheet.Range(1, 1, 1, 5);
            header.Style.Font.Bold = true;
            header.Style.Fill.BackgroundColor = XLColor.LightBlue;

            for (var i = 0; i < tasks.Count; i++)
            {
                var task = tasks[i];
                var row = i + 2;

                worksheet.Cell(row, 1).Value = task.Title;
                worksheet.Cell(row, 2).Value =
                    task.IsCompleted ? "Completed" : "Pending";
                worksheet.Cell(row, 3).Value =
                    task.Category?.Name ?? string.Empty;
                worksheet.Cell(row, 4).Value = string.Join(
                    ", ",
                    task.TaskTags
                        .Where(tt => tt.Tag != null)
                        .Select(tt => tt.Tag.Name));

                worksheet.Cell(row, 5).Value = task.CreatedAt;
                worksheet.Cell(row, 5).Style.DateFormat.Format =
                    "yyyy-MM-dd HH:mm";
            }

            worksheet.Columns().AdjustToContents();
            worksheet.SheetView.FreezeRows(1);
            worksheet.RangeUsed()?.SetAutoFilter();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            return stream.ToArray();
        }
    }
}
