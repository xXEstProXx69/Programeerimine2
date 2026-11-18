using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Worklog.FileHandling
{
    public class ListFilesQueryHandler : IRequestHandler<ListFilesQuery, OperationResult<List<string>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IFileClient _fileClient;

        public ListFilesQueryHandler(ApplicationDbContext dbContext, IFileClient fileClient)
        {
            _dbContext = dbContext;
            _fileClient = fileClient;
        }

        public async Task<OperationResult<List<string>>> Handle(ListFilesQuery request, CancellationToken cancellationToken)
        {
            var exists = await _dbContext.WorkLogs.AnyAsync(
                e => e.Id == request.Id, cancellationToken);

            if (!exists)
                return new OperationResult<List<string>>().AddError("Work log not found.");

            var fileStore = $"{FileStore.WorkLogs}/{request.Id}";

            var files = await _fileClient.List(fileStore);

            return new OperationResult<List<string>>(new List<string>(files));
        }
    }
}
