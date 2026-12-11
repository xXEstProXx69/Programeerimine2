using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using TaskEntity = KooliProjekt.Application.Data.Task;

namespace KooliProjekt.Application.Features.Tasks
{
    public class SaveTaskCommandHandler : IRequestHandler<SaveTaskCommand, OperationResult>
    {
        private readonly ITaskRepository _repository;

        public SaveTaskCommandHandler(ITaskRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult> Handle(SaveTaskCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            TaskEntity task;

            if (request.Id == 0)
            {
                task = new TaskEntity();
            }
            else
            {
                task = await _repository.GetByIdAsync(request.Id);

                if (task == null)
                    return result.AddPropertyError("Id", "Cannot find task with ID " + request.Id);
            }

            task.Title = request.Title;

            if (request.Id == 0)
                await _repository.AddAsync(task);
            else
                await _repository.UpdateAsync(task);

            return result;
        }
    }
}