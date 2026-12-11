using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class DeleteWorkLogCommandHandler : IRequestHandler<DeleteWorkLogCommand, OperationResult>
    {
        private readonly IWorkLogRepository _repository;
        private readonly IUserProvider _userProvider;

        public DeleteWorkLogCommandHandler(IWorkLogRepository repository, IUserProvider userProvider)
        {
            _repository = repository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(DeleteWorkLogCommand request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            if (userId == null)
                return new OperationResult().AddError("User is not authenticated.");

            var page = await _repository.ListAsync(1, int.MaxValue);

            var log = page.Results.FirstOrDefault(w =>
                w.Id == request.Id &&
                w.Task != null &&
                w.Task.Projekt != null &&
                w.Task.Projekt.CustomerId == userId.Value);

            if (log == null)
                return new OperationResult().AddError("Work log not found or you do not have access to it.");

            await _repository.DeleteAsync(log.Id);

            return new OperationResult();
        }
    }
}