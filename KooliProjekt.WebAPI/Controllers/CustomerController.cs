using System.IO;
using System.Threading.Tasks;
using KooliProjekt.Application.Features.Customers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : AdminApiBaseController
    {
        private readonly IMediator _mediator;

        public CustomerController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetCustomers(
            [FromQuery] ListCustomerQuery query)
        {
            var result = await _mediator.Send(query);
            return Result(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCustomer(int id)
        {
            var result = await _mediator.Send(
                new CustomerQuery { Id = id });

            return Result(result);
        }

        [HttpPost("save")]
        public async Task<IActionResult> SaveCustomer(SaveCustomerCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var result = await _mediator.Send(
                new DeleteCustomerCommand { Id = id });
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
