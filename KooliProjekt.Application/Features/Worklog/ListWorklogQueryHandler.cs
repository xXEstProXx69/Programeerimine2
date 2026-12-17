using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Worklog
{
    public class ListWorklogQueryHandler
        : IRequestHandler<ListWorklogQuery, OperationResult<PagedResult<WorkLogListDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListWorklogQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<WorkLogListDto>>> Handle(
            ListWorklogQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<WorkLogListDto>>();
            result.Value = PagedResult<WorkLogListDto>.Empty(request.PageSize);

            if (request.Page <= 0 || request.PageSize <= 0 ||
                (request.DateFrom.HasValue && request.DateTo.HasValue && request.DateFrom > request.DateTo) ||
                (request.HoursFrom.HasValue && request.HoursTo.HasValue && request.HoursFrom > request.HoursTo) ||
                request.TaskId <= 0)
                return result;

            var query = _dbContext.WorkLogs.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Worker))
            {
                var worker = request.Worker.Trim();
                query = query.Where(w => w.Worker.Contains(worker));
            }

            if (request.TaskId.HasValue)
                query = query.Where(w => w.TaskId == request.TaskId.Value);

            if (request.DateFrom.HasValue)
                query = query.Where(w => w.Date >= request.DateFrom.Value);

            if (request.DateTo.HasValue)
                query = query.Where(w => w.Date < request.DateTo.Value.AddDays(1));

            if (request.HoursFrom.HasValue)
                query = query.Where(w => w.Hours >= request.HoursFrom.Value);

            if (request.HoursTo.HasValue)
                query = query.Where(w => w.Hours <= request.HoursTo.Value);

            if (request.IsDescriptionEmpty.HasValue)
            {
                if (request.IsDescriptionEmpty.Value)
                    query = query.Where(w => w.Description == null || w.Description == "");
                else
                    query = query.Where(w => w.Description != null && w.Description != "");
            }

            result.Value = await query.OrderByDescending(w => w.Date)
                .Select(w => new WorkLogListDto
                {
                    Id = w.Id,
                    Date = w.Date,
                    Hours = w.Hours,
                    Worker = w.Worker
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}