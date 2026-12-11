
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Tasks
{
    public class ListTaskQueryHandler
        : IRequestHandler<ListTaskQuery, OperationResult<PagedResult<TaskListDto>>>
    {
        private readonly ITaskRepository _taskRepository;

        public ListTaskQueryHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<OperationResult<PagedResult<TaskListDto>>> Handle(
            ListTaskQuery request,
            CancellationToken cancellationToken)
        {
            var value = await _taskRepository.ListAsync(
                request.Page,
                request.PageSize);

            var result = new PagedResult<TaskListDto>
            {
                CurrentPage = value.CurrentPage,
                PageSize = value.PageSize,
                PageCount = value.PageCount,
                RowCount = value.RowCount,
                Results = value.Results.Select(t => new TaskListDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Start = t.Start,
                    Worker = t.Worker,
                    IsCompleted = t.IsCompleted
                }).ToList()
            };

            return new OperationResult<PagedResult<TaskListDto>>(result);
        }
    }
}
