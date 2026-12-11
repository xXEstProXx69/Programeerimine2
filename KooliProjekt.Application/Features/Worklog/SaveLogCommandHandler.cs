using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Worklog
{
    public class SaveLogCommandHandler : IRequestHandler<SaveLogCommand, OperationResult>
    {
        private readonly IWorkLogRepository _repository;

        public SaveLogCommandHandler(IWorkLogRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult> Handle(SaveLogCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            WorkLog log;

            if (request.Id == 0)
            {
                log = new WorkLog();
            }
            else
            {
                log = await _repository.GetByIdAsync(request.Id);

                if (log == null)
                    return result.AddPropertyError("Id", "Cannot find work log with ID " + request.Id);
            }

            log.Description = request.Description;

            if (request.Id == 0)
                await _repository.AddAsync(log);
            else
                await _repository.UpdateAsync(log);

            return result;
        }
    }
}