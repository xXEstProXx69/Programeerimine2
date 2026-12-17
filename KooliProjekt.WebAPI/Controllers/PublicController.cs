using KooliProjekt.Application.Features.Public;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace KooliProjekt.WebAPI.Controllers
{
    [Authorize]
    public class PublicController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public PublicController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("my-projects")]
        public async Task<IActionResult> MyProjects([FromQuery] MyProjectsQuery query)
        {
            var result = await _mediator.Send(query);
            return Result(result);
        }

        [HttpGet("my-tasks")]
        public async Task<IActionResult> MyTasks([FromQuery] MyTasksQuery query)
        {
            var result = await _mediator.Send(query);
            return Result(result);
        }

        [HttpPut("my-tasks/{id}/complete")]
        public async Task<IActionResult> CompleteTask(int id)
        {
            var result = await _mediator.Send(
                new CompleteTaskCommand { Id = id });

            return Result(result);
        }

        [HttpGet("my-worklogs")]
        public async Task<IActionResult> MyWorklogs([FromQuery] MyWorklogsQuery query)
        {
            var result = await _mediator.Send(query);
            return Result(result);
        }

        [HttpPost("my-worklogs")]
        public async Task<IActionResult> CreateWorkLog(
            [FromBody] CreateWorkLogCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpPut("my-worklogs/{id}")]
        public async Task<IActionResult> UpdateWorkLog(
            int id,
            [FromBody] UpdateWorkLogCommand command)
        {
            command.Id = id;

            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpDelete("my-worklogs/{id}")]
        public async Task<IActionResult> DeleteWorkLog(int id)
        {
            var result = await _mediator.Send(
                new DeleteWorkLogCommand { Id = id });

            return Result(result);
        }
    }
}