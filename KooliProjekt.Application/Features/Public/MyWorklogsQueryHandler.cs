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
    public class MyWorklogsQueryHandler : IRequestHandler<MyWorklogsQuery, OperationResult<List<WorkLogDto>>>
    {
        private readonly IWorkLogRepository _repository;
        private readonly IUserProvider _userProvider;

        public MyWorklogsQueryHandler(IWorkLogRepository repository, IUserProvider userProvider)
        {
            _repository = repository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<List<WorkLogDto>>> Handle(MyWorklogsQuery request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            if (userId == null)
                return new OperationResult<List<WorkLogDto>>().AddError("User is not authenticated.");

            var page = await _repository.ListAsync(1, int.MaxValue);

            var logs = page.Results
                .Where(w => w.Task != null && w.Task.Projekt != null && w.Task.Projekt.CustomerId == userId.Value)
                .Select(w => new WorkLogDto
                {
                    Id = w.Id,
                    Date = w.Date,
                    Hours = w.Hours,
                    Worker = w.Worker,
                    Description = w.Description
                })
                .ToList();

            return new OperationResult<List<WorkLogDto>>(logs);
        }
    }
}