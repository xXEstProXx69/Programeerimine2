using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Tasks
{
    public class DeleteFileCommandHandler : IRequestHandler<DeleteFileCommand, OperationResult>
    {
        private readonly ITaskRepository _repository;
        private readonly IFileClient _fileClient;

        public DeleteFileCommandHandler(ITaskRepository repository, IFileClient fileClient)
        {
            _repository = repository;
            _fileClient = fileClient;
        }

        public async Task<OperationResult> Handle(DeleteFileCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id);

            if (entity == null)
                return new OperationResult().AddError("Task not found.");

            var fileStore = $"{FileStore.Tasks}/{request.Id}";
            await _fileClient.Delete(request.FileName, fileStore);

            return new OperationResult();
        }
    }
}