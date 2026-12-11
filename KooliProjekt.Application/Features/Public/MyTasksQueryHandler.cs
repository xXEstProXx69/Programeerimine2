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
    public class MyTasksQueryHandler : IRequestHandler<MyTasksQuery, OperationResult<List<TaskDto>>>
    {
        private readonly ITaskRepository _repository;
        private readonly IUserProvider _userProvider;

        public MyTasksQueryHandler(ITaskRepository repository, IUserProvider userProvider)
        {
            _repository = repository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<List<TaskDto>>> Handle(MyTasksQuery request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            if (userId == null)
                return new OperationResult<List<TaskDto>>().AddError("User is not authenticated.");

            var page = await _repository.ListAsync(1, int.MaxValue);

            var tasks = page.Results
                .Where(t => t.ProjektId != null && t.Projekt != null && t.Projekt.CustomerId == userId.Value)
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
                .ToList();

            return new OperationResult<List<TaskDto>>(tasks);
        }
    }
}