
namespace core.Entities
{
    public class TaskAttachment : BaseEntity
    {
        public int Id { get; set; }

        public string FileName { get; set; } = string.Empty;

        public string StoredFileName { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;

        public long FileSize { get; set; }

        public string FilePath { get; set; } = string.Empty;

        public int TaskItemId { get; set; }

        public TaskItem TaskItem { get; set; } = null!;
    }
}
