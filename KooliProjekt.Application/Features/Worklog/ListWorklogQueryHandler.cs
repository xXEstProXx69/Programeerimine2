using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Worklog
{
    public class ListWorklogQueryHandler
        : IRequestHandler<ListWorklogQuery, OperationResult<PagedResult<WorkLogListDto>>>
    {
        private readonly IWorkLogRepository _workLogRepository;

        public ListWorklogQueryHandler(IWorkLogRepository workLogRepository)
        {
            _workLogRepository = workLogRepository;
        }

        public async Task<OperationResult<PagedResult<WorkLogListDto>>> Handle(
            ListWorklogQuery request,
            CancellationToken cancellationToken)
        {
            var value = await _workLogRepository.ListAsync(
                request.Page,
                request.PageSize);

            var result = new PagedResult<WorkLogListDto>
            {
                CurrentPage = value.CurrentPage,
                PageSize = value.PageSize,
                PageCount = value.PageCount,
                RowCount = value.RowCount,
                Results = value.Results.Select(w => new WorkLogListDto
                {
                    Id = w.Id,
                    Date = w.Date,
                    Hours = w.Hours,
                    Worker = w.Worker
                }).ToList()
            };

            return new OperationResult<PagedResult<WorkLogListDto>>(result);
        }
    }
}