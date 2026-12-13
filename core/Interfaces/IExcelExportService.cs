
using core.Entities;

namespace core.Interfaces
{
    public interface IExcelExportService
    {
        byte[] ExportTasks(IReadOnlyList<TaskItem> tasks);
    }
}
