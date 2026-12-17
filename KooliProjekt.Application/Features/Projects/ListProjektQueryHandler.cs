using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Features.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Projects
{
    public class ListProjektQueryHandler
        : IRequestHandler<ListProjektQuery, OperationResult<PagedResult<ProjektListDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListProjektQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<ProjektListDto>>> Handle(
            ListProjektQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<ProjektListDto>>();
            result.Value = PagedResult<ProjektListDto>.Empty(request.PageSize);

            if (request.Page <= 0 || request.PageSize <= 0 ||
                (request.StartFrom.HasValue && request.StartTo.HasValue && request.StartFrom > request.StartTo) ||
                (request.DeadlineFrom.HasValue && request.DeadlineTo.HasValue && request.DeadlineFrom > request.DeadlineTo) ||
                (request.BudgetFrom.HasValue && request.BudgetTo.HasValue && request.BudgetFrom > request.BudgetTo) ||
                request.CustomerId <= 0)
                return result;

            var query = _dbContext.Projekts.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim();
                query = query.Where(p => p.Name.Contains(name));
            }

            if (request.CustomerId.HasValue)
                query = query.Where(p => p.CustomerId == request.CustomerId.Value);

            if (request.StartFrom.HasValue)
                query = query.Where(p => p.Start >= request.StartFrom.Value);

            if (request.StartTo.HasValue)
                query = query.Where(p => p.Start < request.StartTo.Value.AddDays(1));

            if (request.DeadlineFrom.HasValue)
                query = query.Where(p => p.Deadline >= request.DeadlineFrom.Value);

            if (request.DeadlineTo.HasValue)
                query = query.Where(p => p.Deadline < request.DeadlineTo.Value.AddDays(1));

            if (request.BudgetFrom.HasValue)
                query = query.Where(p => p.Budget >= request.BudgetFrom.Value);

            if (request.BudgetTo.HasValue)
                query = query.Where(p => p.Budget <= request.BudgetTo.Value);

            result.Value = await query.OrderByDescending(p => p.Id)
                .Select(p => new ProjektListDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Start = p.Start,
                    Deadline = p.Deadline
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}