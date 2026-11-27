using System.IO;
using KooliProjekt.Application.Features.Worklog;
using KooliProjekt.Application.Features.Worklog.FileHandling;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace KooliProjekt.WebAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class WorkLogController : AdminApiBaseController
    {
        private readonly IMediator _mediator;

        public WorkLogController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetWorkLogs(
            [FromQuery] ListWorklogQuery query)
        {
            var result = await _mediator.Send(query);
            return Result(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetWorkLog(int id)
        {
            var result = await _mediator.Send(new WorklogQuery { Id = id });
            return Result(result);
        }
        [HttpPost("save")]
        public async Task<IActionResult> SaveWorkLog(SaveLogCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorkLog(int id)
        {
            var result = await _mediator.Send(
                new DeleteLogCommand { Id = id });
            return Result(result);
        }

        [HttpPost("{id}/files")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddFile(
            int id,
            [FromForm] UploadFileRequest request)
        {
            if (request?.File == null || request.File.Length == 0)
                return BadRequest("No file was selected.");

            using var stream = request.File.OpenReadStream();

            var command = new AddFileCommand
            {
                Id = id,
                FileName = Path.GetFileName(request.File.FileName),
                InputStream = stream
            };

            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpDelete("{id}/files/{fileName}")]
        public async Task<IActionResult> DeleteFile(int id, string fileName)
        {
            var command = new DeleteFileCommand
            {
                Id = id,
                FileName = fileName
            };

            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpGet("{id}/files/{fileName}")]
        public async Task<IActionResult> GetFile(int id, string fileName)
        {
            var query = new GetFileQuery
            {
                Id = id,
                FileName = fileName
            };

            var result = await _mediator.Send(query);

            if (result.HasErrors)
                return Result(result);

            if (result.Value == null)
                return NotFound();

            return File(
                result.Value.Content,
                "application/octet-stream",
                result.Value.FileName);
        }

        [HttpGet("{id}/files")]
        public async Task<IActionResult> ListFiles(int id)
        {
            var query = new ListFilesQuery { Id = id };
            var result = await _mediator.Send(query);
            return Result(result);
        }
    }
}
