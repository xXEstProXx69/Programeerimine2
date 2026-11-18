using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Projects.Files
{
    public class GetFileQueryHandler
        : IRequestHandler<GetFileQuery, OperationResult<FileResult>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IFileClient _fileClient;

        public GetFileQueryHandler(
            ApplicationDbContext dbContext,
            IFileClient fileClient)
        {
            _dbContext = dbContext;
            _fileClient = fileClient;
        }

        public async Task<OperationResult<FileResult>> Handle(
            GetFileQuery request,
            CancellationToken cancellationToken)
        {
            var projectExists = await _dbContext.Projekts
                .AnyAsync(p => p.Id == request.Id, cancellationToken);

            if (!projectExists)
                return new OperationResult<FileResult>().AddError("Project not found.");

            var fileStore = $"{FileStore.Projects}/{request.Id}";

            try
            {
                var stream = await _fileClient.Get(request.FileName, fileStore);

                return new OperationResult<FileResult>(new FileResult
                {
                    FileName = request.FileName,
                    Content = stream
                });
            }
            catch (System.IO.FileNotFoundException)
            {
                return new OperationResult<FileResult>().AddError("File not found.");
            }
        }
    }
}