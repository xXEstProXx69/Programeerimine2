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
    public class MyProjectsQueryHandler : IRequestHandler<MyProjectsQuery, OperationResult<List<ProjektDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyProjectsQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<List<ProjektDto>>> Handle(MyProjectsQuery request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            if (userId == null)
                return new OperationResult<List<ProjektDto>>().AddError("User is not authenticated.");

            var query = _dbContext.Projekts.AsNoTracking().Where(p => p.CustomerId == userId.Value);

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim();
                query = query.Where(p => p.Name.Contains(name));
            }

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

            var projects = await query.OrderByDescending(p => p.Id)
                .Select(p => new ProjektDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Start = p.Start,
                    Deadline = p.Deadline,
                    Budget = p.Budget,
                    HourlyRate = p.HourlyRate,
                    Team = p.Team
                })
                .ToListAsync(cancellationToken);

            return new OperationResult<List<ProjektDto>>(projects);
        }
    }
}