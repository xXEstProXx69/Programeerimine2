using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Customers
{
    public class DeleteFileCommandHandler : IRequestHandler<DeleteFileCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IFileClient _fileClient;

        public DeleteFileCommandHandler(ApplicationDbContext dbContext, IFileClient fileClient)
        {
            _dbContext = dbContext;
            _fileClient = fileClient;
        }

        public async Task<OperationResult> Handle(DeleteFileCommand request, CancellationToken cancellationToken)
        {
            var exists = await _dbContext.Customers.AnyAsync(
                e => e.Id == request.Id, cancellationToken);

            if (!exists)
                return new OperationResult().AddError("Customer not found.");

            var fileStore = $"{FileStore.Customers}/{request.Id}";

            await _fileClient.Delete(request.FileName, fileStore);

            return new OperationResult();
        }
    }
}
