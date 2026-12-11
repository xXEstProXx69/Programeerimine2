using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Worklog
{
    public class WorklogQueryHandler
        : IRequestHandler<WorklogQuery, OperationResult<WorkLogDto>>
    {
        private readonly IWorkLogRepository _workLogRepository;

        public WorklogQueryHandler(IWorkLogRepository workLogRepository)
        {
            _workLogRepository = workLogRepository;
        }

        public async Task<OperationResult<WorkLogDto>> Handle(
            WorklogQuery request,
            CancellationToken cancellationToken)
        {
            var workLog = await _workLogRepository.GetByIdAsync(request.Id);

            if (workLog == null)
            {
                return new OperationResult<WorkLogDto>()
                    .AddError("Work log not found.");
            }

            var dto = new WorkLogDto
            {
                Id = workLog.Id,
                Date = workLog.Date,
                Hours = workLog.Hours,
                Worker = workLog.Worker,
                Description = workLog.Description
            };

            return new OperationResult<WorkLogDto>(dto);
        }
    }
}