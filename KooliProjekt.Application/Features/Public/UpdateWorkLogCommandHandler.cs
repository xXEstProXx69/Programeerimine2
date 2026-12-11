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
    public class UpdateWorkLogCommandHandler : IRequestHandler<UpdateWorkLogCommand, OperationResult<WorkLogDto>>
    {
        private readonly IWorkLogRepository _repository;
        private readonly IUserProvider _userProvider;

        public UpdateWorkLogCommandHandler(IWorkLogRepository repository, IUserProvider userProvider)
        {
            _repository = repository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<WorkLogDto>> Handle(UpdateWorkLogCommand request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            if (userId == null)
                return new OperationResult<WorkLogDto>().AddError("User is not authenticated.");

            if (request.Hours <= 0)
                return new OperationResult<WorkLogDto>().AddError("Hours must be greater than zero.");

            var page = await _repository.ListAsync(1, int.MaxValue);

            var log = page.Results.FirstOrDefault(w =>
                w.Id == request.Id &&
                w.Task != null &&
                w.Task.Projekt != null &&
                w.Task.Projekt.CustomerId == userId.Value);

            if (log == null)
                return new OperationResult<WorkLogDto>().AddError("Work log not found or you do not have access to it.");

            log.Date = request.Date;
            log.Hours = request.Hours;
            log.Worker = request.Worker;
            log.Description = request.Description;

            await _repository.UpdateAsync(log);

            return new OperationResult<WorkLogDto>(new WorkLogDto
            {
                Id = log.Id,
                Date = log.Date,
                Hours = log.Hours,
                Worker = log.Worker,
                Description = log.Description
            });
        }
    }
}