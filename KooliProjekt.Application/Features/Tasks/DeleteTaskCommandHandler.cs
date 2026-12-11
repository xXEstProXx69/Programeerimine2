using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Tasks
{
    public class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand, OperationResult>
    {
        private readonly ITaskRepository _repository;

        public DeleteTaskCommandHandler(ITaskRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
        {
            await _repository.DeleteAsync(request.Id);
            return new OperationResult();
        }
    }
}