using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using TaskEntity = KooliProjekt.Application.Data.Task;

namespace KooliProjekt.Application.Features.Tasks
{
    public class TaskQueryHandler
        : IRequestHandler<TaskQuery, OperationResult<TaskDto>>
    {
        private readonly ITaskRepository _taskRepository;

        public TaskQueryHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<OperationResult<TaskDto>> Handle(
            TaskQuery request,
            CancellationToken cancellationToken)
        {
            var task = await _taskRepository.GetByIdAsync(request.Id);

            if (task == null)
            {
                return new OperationResult<TaskDto>()
                    .AddError("Task not found.");
            }

            var dto = new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Start = task.Start,
                EstimatedHours = task.EstimatedHours,
                Worker = task.Worker,
                Description = task.Description,
                IsCompleted = task.IsCompleted,
                FixedPrice = task.FixedPrice,
                ProjektId = task.ProjektId
            };

            return new OperationResult<TaskDto>(dto);
        }
    }
}