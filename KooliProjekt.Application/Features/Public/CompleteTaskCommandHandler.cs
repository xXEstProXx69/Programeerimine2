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
    public class CompleteTaskCommandHandler
        : IRequestHandler<CompleteTaskCommand, OperationResult<TaskDto>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public CompleteTaskCommandHandler(
            ApplicationDbContext dbContext,
            IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<TaskDto>> Handle(
            CompleteTaskCommand request,
            CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            if (userId == null)
            {
                return new OperationResult<TaskDto>()
                    .AddError("User is not authenticated.");
            }

            var task = await _dbContext.Tasks
                .FirstOrDefaultAsync(
                    t => t.Id == request.Id &&
                         t.ProjektId != null &&
                         t.Projekt.CustomerId == userId.Value,
                    cancellationToken);

            if (task == null)
            {
                return new OperationResult<TaskDto>()
                    .AddError("Task not found or you do not have access to it.");
            }

            task.IsCompleted = true;

            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Start = task.Start,
                EstimatedHours = task.EstimatedHours,
                Worker = task.Worker,
                Description = task.Description,
                IsCompleted = task.IsCompleted,
                FixedPrice = task.FixedPrice,
                ProjektId = task.ProjektId
            };

            return new OperationResult<TaskDto>(dto);
        }
    }
}