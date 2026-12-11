using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Worklog
{
    public class DeleteLogCommandHandler : IRequestHandler<DeleteLogCommand, OperationResult>
    {
        private readonly IWorkLogRepository _repository;

        public DeleteLogCommandHandler(IWorkLogRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult> Handle(DeleteLogCommand request, CancellationToken cancellationToken)
        {
            await _repository.DeleteAsync(request.Id);
            return new OperationResult();
        }
    }
}