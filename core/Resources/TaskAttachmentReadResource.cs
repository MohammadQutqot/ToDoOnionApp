
namespace core.Resources
{
    public class TaskAttachmentReadResource
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public int TaskItemId { get; set; }
    }
}
