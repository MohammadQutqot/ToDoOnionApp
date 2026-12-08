
using AutoMapper;
using core.Interfaces;
using core.Resources;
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
        private readonly IFileStorageService _fileStorageService;
        private readonly IMapper _mapper;

        public TaskAttachmentsController(
            ITaskAttachmentService attachmentService,
            IFileStorageService fileStorageService,
            IMapper mapper)
        {
            _attachmentService = attachmentService;
            _fileStorageService = fileStorageService;
            _mapper = mapper;
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload(
            int taskId,
            [FromForm] IFormFile file)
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

                var resource =
                    _mapper.Map<TaskAttachmentReadResource>(attachment);

                return Ok(resource);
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

            var resources =
                _mapper.Map<List<TaskAttachmentReadResource>>(attachments);

            return Ok(resources);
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

            var stream = await _fileStorageService.GetFileAsync(
                attachment.FilePath);

            if (stream == null)
                return NotFound("File not found.");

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
