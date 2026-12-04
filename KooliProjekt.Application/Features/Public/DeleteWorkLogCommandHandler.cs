
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class DeleteWorkLogCommandHandler
        : IRequestHandler<DeleteWorkLogCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public DeleteWorkLogCommandHandler(
            ApplicationDbContext dbContext,
            IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(
            DeleteWorkLogCommand request,
            CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            if (userId == null)
            {
                return new OperationResult()
                    .AddError("User is not authenticated.");
            }

            var workLog = await _dbContext.WorkLogs
                .FirstOrDefaultAsync(
                    w => w.Id == request.Id &&
                         w.Task.ProjektId != null &&
                         w.Task.Projekt.CustomerId == userId.Value,
                    cancellationToken);

            if (workLog == null)
            {
                return new OperationResult()
                    .AddError("Work log not found or you do not have access to it.");
            }

            _dbContext.WorkLogs.Remove(workLog);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return new OperationResult();
        }
    }
}
