using System.IO;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using KooliProjekt.Application.Features.Tasks;
using KooliProjekt.Application.Features.Projects;
using ProjectAddFileCommand =
    KooliProjekt.Application.Features.Projects.AddFileCommand;

using ProjectDeleteFileCommand =
    KooliProjekt.Application.Features.Projects.DeleteFileCommand;

using ProjectGetFileQuery =
    KooliProjekt.Application.Features.Projects.GetFileQuery;

using ProjectListFilesQuery =
    KooliProjekt.Application.Features.Projects.ListFilesQuery;


namespace KooliProjekt.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectController : AdminApiBaseController
    {
        private readonly IMediator _mediator;

        public ProjectController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetProjects(
            [FromQuery] ListProjektQuery query)
        {
            var result = await _mediator.Send(query);
            return Result(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProject(int id)
        {
            var query = new ProjektQuery { Id = id };
            var result = await _mediator.Send(query);
            return Result(result);
        }

        [HttpPost("save")]
        public async Task<IActionResult> SaveProject(
            SaveProjektCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProject(int id)
        {
            var result = await _mediator.Send(
                new DeleteProjektCommand { Id = id });

            return Result(result);
        }

        [HttpPost("{id}/files")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddFile(
            int id,
            [FromForm] UploadFileRequest request)
        {
            if (request?.File == null || request.File.Length == 0)
            {
                return BadRequest("No file was selected.");
            }

            using var stream = request.File.OpenReadStream();

            var command = new ProjectAddFileCommand
            {
                Id = id,
                FileName = Path.GetFileName(request.File.FileName),
                InputStream = stream
            };

            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpDelete("{id}/files/{fileName}")]
        public async Task<IActionResult> DeleteFile(
            int id,
            string fileName)
        {
            var command = new ProjectDeleteFileCommand
            {
                Id = id,
                FileName = fileName
            };

            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpGet("{id}/files/{fileName}")]
        public async Task<IActionResult> GetFile(
            int id,
            string fileName)
        {
            var query = new ProjectGetFileQuery
            {
                Id = id,
                FileName = fileName
            };

            var result = await _mediator.Send(query);

            if (result.HasErrors)
            {
                return Result(result);
            }

            if (result.Value == null)
            {
                return NotFound();
            }

            return File(
                result.Value.Content,
                "application/octet-stream",
                result.Value.FileName);
        }

        [HttpGet("{id}/files")]
        public async Task<IActionResult> ListFiles(int id)
        {
            var query = new ProjectListFilesQuery { Id = id };
            var result = await _mediator.Send(query);
            return Result(result);
        }
    }
}