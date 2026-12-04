using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class MyWorklogsQueryHandler
        : IRequestHandler<MyWorklogsQuery, OperationResult<List<WorkLogDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyWorklogsQueryHandler(
            ApplicationDbContext dbContext,
            IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<List<WorkLogDto>>> Handle(
            MyWorklogsQuery request,
            CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            if (userId == null)
            {
                return new OperationResult<List<WorkLogDto>>()
                    .AddError("User is not authenticated.");
            }

            var worklogs = await _dbContext.WorkLogs
                .AsNoTracking()
                .Where(w => w.Task.ProjektId != null &&
                            w.Task.Projekt.CustomerId == userId.Value)
                .Select(w => new WorkLogDto
                {
                    Id = w.Id,
                    Date = w.Date,
                    Hours = w.Hours,
                    Worker = w.Worker,
                    Description = w.Description
                })
                .ToListAsync(cancellationToken);

            return new OperationResult<List<WorkLogDto>>(worklogs);
        }
    }
}