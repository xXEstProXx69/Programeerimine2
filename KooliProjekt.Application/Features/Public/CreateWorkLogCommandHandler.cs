using System;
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
    public class CreateWorkLogCommandHandler
        : IRequestHandler<CreateWorkLogCommand, OperationResult<WorkLogDto>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public CreateWorkLogCommandHandler(
            ApplicationDbContext dbContext,
            IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<WorkLogDto>> Handle(
            CreateWorkLogCommand request,
            CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            if (userId == null)
            {
                return new OperationResult<WorkLogDto>()
                    .AddError("User is not authenticated.");
            }

            if (request.TaskId <= 0 || request.Hours <= 0 ||
                string.IsNullOrWhiteSpace(request.Worker))
            {
                return new OperationResult<WorkLogDto>()
                    .AddError("TaskId, Hours and Worker are required. Hours must be greater than zero.");
            }

            var task = await _dbContext.Tasks
                .FirstOrDefaultAsync(
                    t => t.Id == request.TaskId &&
                         t.ProjektId != null &&
                         t.Projekt.CustomerId == userId.Value,
                    cancellationToken);

            if (task == null)
            {
                return new OperationResult<WorkLogDto>()
                    .AddError("Task not found or you do not have access to it.");
            }

            var workLog = new WorkLog
            {
                TaskId = task.Id,
                Date = request.Date,
                Hours = request.Hours,
                Worker = request.Worker,
                Description = request.Description
            };

            _dbContext.WorkLogs.Add(workLog);

            await _dbContext.SaveChangesAsync(cancellationToken);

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