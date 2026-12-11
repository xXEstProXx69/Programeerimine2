using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class CompleteTaskCommandHandler : IRequestHandler<CompleteTaskCommand, OperationResult<TaskDto>>
    {
        private readonly ITaskRepository _repository;
        private readonly IUserProvider _userProvider;

        public CompleteTaskCommandHandler(ITaskRepository repository, IUserProvider userProvider)
        {
            _repository = repository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<TaskDto>> Handle(CompleteTaskCommand request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            if (userId == null)
                return new OperationResult<TaskDto>().AddError("User is not authenticated.");

            var page = await _repository.ListAsync(1, int.MaxValue);

            var task = page.Results.FirstOrDefault(t =>
                t.Id == request.Id &&
                t.ProjektId != null &&
                t.Projekt != null &&
                t.Projekt.CustomerId == userId.Value);

            if (task == null)
                return new OperationResult<TaskDto>().AddError("Task not found or you do not have access to it.");

            task.IsCompleted = true;
            await _repository.UpdateAsync(task);

            return new OperationResult<TaskDto>(new TaskDto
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
            });
        }
    }
}