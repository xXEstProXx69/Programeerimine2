using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace KooliProjekt.Application.Features.Public
{
    public class MyWorklogsQueryHandler : IRequestHandler<MyWorklogsQuery, OperationResult<List<WorkLogDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyWorklogsQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<List<WorkLogDto>>> Handle(MyWorklogsQuery request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            if (userId == null)
                return new OperationResult<List<WorkLogDto>>().AddError("User is not authenticated.");

            var query = _dbContext.WorkLogs.AsNoTracking()
                .Where(w => w.Task != null && w.Task.Projekt != null && w.Task.Projekt.CustomerId == userId.Value);

            if (!string.IsNullOrWhiteSpace(request.Worker))
            {
                var worker = request.Worker.Trim();
                query = query.Where(w => w.Worker.Contains(worker));
            }

            if (request.DateFrom.HasValue)
                query = query.Where(w => w.Date >= request.DateFrom.Value);

            if (request.DateTo.HasValue)
                query = query.Where(w => w.Date < request.DateTo.Value.AddDays(1));

            if (request.HoursFrom.HasValue)
                query = query.Where(w => w.Hours >= request.HoursFrom.Value);

            if (request.HoursTo.HasValue)
                query = query.Where(w => w.Hours <= request.HoursTo.Value);

            var logs = await query.OrderByDescending(w => w.Date)
                .Select(w => new WorkLogDto
                {
                    Id = w.Id,
                    Date = w.Date,
                    Hours = w.Hours,
                    Worker = w.Worker,
                    Description = w.Description
                })
                .ToListAsync(cancellationToken);

            return new OperationResult<List<WorkLogDto>>(logs);
        }
    }
}