using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Tasks
{
    public class ListTaskQueryHandler
        : IRequestHandler<ListTaskQuery, OperationResult<PagedResult<TaskListDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListTaskQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<TaskListDto>>> Handle(
            ListTaskQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<TaskListDto>>();
            result.Value = PagedResult<TaskListDto>.Empty(request.PageSize);

            if (request.Page <= 0 || request.PageSize <= 0 ||
                (request.StartFrom.HasValue && request.StartTo.HasValue && request.StartFrom > request.StartTo) ||
                (request.EstimatedHoursFrom.HasValue && request.EstimatedHoursTo.HasValue && request.EstimatedHoursFrom > request.EstimatedHoursTo) ||
                request.ProjektId <= 0)
                return result;

            var query = _dbContext.Tasks.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Title))
            {
                var title = request.Title.Trim();
                query = query.Where(t => t.Title.Contains(title));
            }

            if (!string.IsNullOrWhiteSpace(request.Worker))
            {
                var worker = request.Worker.Trim();
                query = query.Where(t => t.Worker.Contains(worker));
            }

            if (request.ProjektId.HasValue)
                query = query.Where(t => t.ProjektId == request.ProjektId.Value);

            if (request.StartFrom.HasValue)
                query = query.Where(t => t.Start >= request.StartFrom.Value);

            if (request.StartTo.HasValue)
                query = query.Where(t => t.Start < request.StartTo.Value.AddDays(1));

            if (request.EstimatedHoursFrom.HasValue)
                query = query.Where(t => t.EstimatedHours >= request.EstimatedHoursFrom.Value);

            if (request.EstimatedHoursTo.HasValue)
                query = query.Where(t => t.EstimatedHours <= request.EstimatedHoursTo.Value);

            if (request.IsCompleted.HasValue)
                query = query.Where(t => t.IsCompleted == request.IsCompleted.Value);

            if (request.IsWithoutProject == true)
                query = query.Where(t => t.ProjektId == null);
            else if (request.IsWithoutProject == false)
                query = query.Where(t => t.ProjektId != null);

            result.Value = await query.OrderByDescending(t => t.Id)
                .Select(t => new TaskListDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Start = t.Start,
                    Worker = t.Worker,
                    IsCompleted = t.IsCompleted
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}