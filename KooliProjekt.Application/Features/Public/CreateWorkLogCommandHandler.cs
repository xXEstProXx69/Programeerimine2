using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class CreateWorkLogCommandHandler
        : IRequestHandler<CreateWorkLogCommand, OperationResult<WorkLogDto>>
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IWorkLogRepository _workLogRepository;
        private readonly IUserProvider _userProvider;

        public CreateWorkLogCommandHandler(
            ITaskRepository taskRepository,
            IWorkLogRepository workLogRepository,
            IUserProvider userProvider)
        {
            _taskRepository = taskRepository;
            _workLogRepository = workLogRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<WorkLogDto>> Handle(
            CreateWorkLogCommand request,
            CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            if (userId == null)
                return new OperationResult<WorkLogDto>()
                    .AddError("User is not authenticated.");

            if (request.TaskId <= 0 || request.Hours <= 0 ||
                string.IsNullOrWhiteSpace(request.Worker))
            {
                return new OperationResult<WorkLogDto>()
                    .AddError("TaskId, Hours and Worker are required. Hours must be greater than zero.");
            }

            var tasks = await _taskRepository.ListAsync(1, int.MaxValue);

            var task = tasks.Results.FirstOrDefault(t =>
                t.Id == request.TaskId &&
                t.Projekt != null &&
                t.Projekt.CustomerId == userId.Value);

            if (task == null)
                return new OperationResult<WorkLogDto>()
                    .AddError("Task not found or you do not have access to it.");

            var workLog = new WorkLog
            {
                TaskId = task.Id,
                Date = request.Date,
                Hours = request.Hours,
                Worker = request.Worker,
                Description = request.Description
            };

            await _workLogRepository.AddAsync(workLog);

            var dto = new WorkLogDto
            {
                Id = workLog.Id,
                Date = workLog.Date,
                Hours = workLog.Hours,
                Worker = workLog.Worker,
                Description = workLog.Description
            };

            return new OperationResult<WorkLogDto>(dto);
        }
    }
}