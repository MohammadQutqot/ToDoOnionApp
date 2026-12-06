
using core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/tasks/{taskId:int}/attachments")]
    [Authorize]
    public class TaskAttachmentsController : ControllerBase
    {
        private readonly ITaskAttachmentService _attachmentService;
        private readonly IWebHostEnvironment _environment;

        public TaskAttachmentsController(
            ITaskAttachmentService attachmentService,
            IWebHostEnvironment environment)
        {
            _attachmentService = attachmentService;
            _environment = environment;
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload(
            int taskId,
            IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Please select a file.");

            try
            {
                await using var stream = file.OpenReadStream();

                var attachment = await _attachmentService.UploadAsync(
                    taskId,
                    file.FileName,
                    file.ContentType,
                    file.Length,
                    stream);

                if (attachment == null)
                    return NotFound("Task not found.");

                return Ok(attachment);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetByTaskId(int taskId)
        {
            var attachments =
                await _attachmentService.GetByTaskIdAsync(taskId);

            return Ok(attachments);
        }

        [HttpGet("{attachmentId:int}/download")]
        public async Task<IActionResult> Download(
            int taskId,
            int attachmentId)
        {
            var attachment =
                await _attachmentService.GetByIdAsync(attachmentId);

            if (attachment == null || attachment.TaskItemId != taskId)
                return NotFound();

            var webRoot = _environment.WebRootPath
                ?? Path.Combine(_environment.ContentRootPath, "wwwroot");

            var filePath = Path.Combine(
                webRoot,
                attachment.FilePath.Replace(
                    '/', Path.DirectorySeparatorChar));

            if (!System.IO.File.Exists(filePath))
                return NotFound("File not found.");

            var stream = new FileStream(
                filePath, FileMode.Open, FileAccess.Read);

            return File(
                stream,
                attachment.ContentType,
                attachment.FileName);
        }

        [HttpDelete("{attachmentId:int}")]
        public async Task<IActionResult> Delete(
            int taskId,
            int attachmentId)
        {
            var attachment =
                await _attachmentService.GetByIdAsync(attachmentId);

            if (attachment == null || attachment.TaskItemId != taskId)
                return NotFound();

            var deleted =
                await _attachmentService.DeleteAsync(attachmentId);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
