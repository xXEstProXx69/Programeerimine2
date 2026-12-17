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
    public class MyTasksQueryHandler : IRequestHandler<MyTasksQuery, OperationResult<List<TaskDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyTasksQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<List<TaskDto>>> Handle(MyTasksQuery request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            if (userId == null)
                return new OperationResult<List<TaskDto>>().AddError("User is not authenticated.");

            var query = _dbContext.Tasks.AsNoTracking()
                .Where(t => t.ProjektId != null && t.Projekt.CustomerId == userId.Value);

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

            if (request.StartFrom.HasValue)
                query = query.Where(t => t.Start >= request.StartFrom.Value);

            if (request.StartTo.HasValue)
                query = query.Where(t => t.Start < request.StartTo.Value.AddDays(1));

            if (request.IsCompleted.HasValue)
                query = query.Where(t => t.IsCompleted == request.IsCompleted.Value);

            var tasks = await query.OrderByDescending(t => t.Id)
                .Select(t => new TaskDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Start = t.Start,
                    EstimatedHours = t.EstimatedHours,
                    Worker = t.Worker,
                    Description = t.Description,
                    IsCompleted = t.IsCompleted,
                    FixedPrice = t.FixedPrice,
                    ProjektId = t.ProjektId
                })
                .ToListAsync(cancellationToken);

            return new OperationResult<List<TaskDto>>(tasks);
        }
    }
}