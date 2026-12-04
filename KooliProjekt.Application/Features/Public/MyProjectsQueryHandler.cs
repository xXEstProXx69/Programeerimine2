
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
    public class MyProjectsQueryHandler
        : IRequestHandler<MyProjectsQuery, OperationResult<List<ProjektDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyProjectsQueryHandler(
            ApplicationDbContext dbContext,
            IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<List<ProjektDto>>> Handle(
            MyProjectsQuery request,
            CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            if (userId == null)
            {
                return new OperationResult<List<ProjektDto>>()
                    .AddError("User is not authenticated.");
            }

            var projects = await _dbContext.Projekts
                .AsNoTracking()
                .Where(p => p.CustomerId == userId.Value)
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
