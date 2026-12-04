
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
    public class UpdateWorkLogCommandHandler
        : IRequestHandler<UpdateWorkLogCommand, OperationResult<WorkLogDto>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public UpdateWorkLogCommandHandler(
            ApplicationDbContext dbContext,
            IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<WorkLogDto>> Handle(
            UpdateWorkLogCommand request,
            CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            if (userId == null)
            {
                return new OperationResult<WorkLogDto>()
                    .AddError("User is not authenticated.");
            }

            if (request.Hours <= 0)
            {
                return new OperationResult<WorkLogDto>()
                    .AddError("Hours must be greater than zero.");
            }

            var workLog = await _dbContext.WorkLogs
                .FirstOrDefaultAsync(
                    w => w.Id == request.Id &&
                         w.Task.ProjektId != null &&
                         w.Task.Projekt.CustomerId == userId.Value,
                    cancellationToken);

            if (workLog == null)
            {
                return new OperationResult<WorkLogDto>()
                    .AddError("Work log not found or you do not have access to it.");
            }

            workLog.Date = request.Date;
            workLog.Hours = request.Hours;
            workLog.Worker = request.Worker;
            workLog.Description = request.Description;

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