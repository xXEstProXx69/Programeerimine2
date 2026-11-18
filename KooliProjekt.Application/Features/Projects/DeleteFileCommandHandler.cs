using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Projects
{
    public class DeleteFileCommandHandler
        : IRequestHandler<DeleteFileCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IFileClient _fileClient;

        public DeleteFileCommandHandler(
            ApplicationDbContext dbContext,
            IFileClient fileClient)
        {
            _dbContext = dbContext;
            _fileClient = fileClient;
        }

        public async Task<OperationResult> Handle(
            DeleteFileCommand request,
            CancellationToken cancellationToken)
        {
            var projectExists = await _dbContext.Projekts
                .AnyAsync(p => p.Id == request.Id, cancellationToken);

            if (!projectExists)
            {
                return new OperationResult().AddError("Project not found.");
            }

            var fileStore = $"{FileStore.Projects}/{request.Id}";

            await _fileClient.Delete(request.FileName, fileStore);

            return new OperationResult();
        }
    }
}