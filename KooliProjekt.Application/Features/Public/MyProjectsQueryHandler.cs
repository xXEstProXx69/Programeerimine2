using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class MyProjectsQueryHandler : IRequestHandler<MyProjectsQuery, OperationResult<List<ProjektDto>>>
    {
        private readonly IProjektRepository _repository;
        private readonly IUserProvider _userProvider;

        public MyProjectsQueryHandler(IProjektRepository repository, IUserProvider userProvider)
        {
            _repository = repository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<List<ProjektDto>>> Handle(MyProjectsQuery request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            if (userId == null)
                return new OperationResult<List<ProjektDto>>().AddError("User is not authenticated.");

            var page = await _repository.ListAsync(1, int.MaxValue);

            var projects = page.Results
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
                .ToList();

            return new OperationResult<List<ProjektDto>>(projects);
        }
    }
}