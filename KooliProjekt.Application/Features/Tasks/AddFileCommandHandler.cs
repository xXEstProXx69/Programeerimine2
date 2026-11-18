using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Tasks.FileHandling
{
    public class AddFileCommandHandler : IRequestHandler<AddFileCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IFileClient _fileClient;

        public AddFileCommandHandler(ApplicationDbContext dbContext, IFileClient fileClient)
        {
            _dbContext = dbContext;
            _fileClient = fileClient;
        }

        public async Task<OperationResult> Handle(AddFileCommand request, CancellationToken cancellationToken)
        {
            var exists = await _dbContext.Tasks.AnyAsync(
                e => e.Id == request.Id, cancellationToken);

            if (!exists)
                return new OperationResult().AddError("Task not found.");

            var fileStore = $"{FileStore.Tasks}/{request.Id}";

            await _fileClient.Save(request.FileName, fileStore, request.InputStream);

            return new OperationResult();
        }
    }
}
